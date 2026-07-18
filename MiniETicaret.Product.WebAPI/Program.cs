using Bogus;
using Microsoft.EntityFrameworkCore;
using MiniETicaret.Product.WebAPI.Context;
using MiniETicaret.Product.WebAPI.DTOs;
using MiniETicaret.Product.WebAPI.Models;
using System.Threading;

var builder = WebApplication.CreateBuilder(args);
////
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
{
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,               // Baðlantý koparsa en fazla 5 kez tekrar dene
            maxRetryDelay: TimeSpan.FromSeconds(10), // Denemeler arasý maks bekleme süresi
            errorNumbersToAdd: null         // Ekstra SQL hata kodlarý
        )
    );
});
var app = builder.Build();

app.MapGet("/seedData", async (ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    // Faker nesnesini 1 kez dýþarýda oluþturuyoruz
    var faker = new Faker();
    var products = new List<Product>();

    for (int i = 0; i < 100; i++)
    {
        Product product = new()
        {
            Name = faker.Commerce.ProductName(),
            Price = Convert.ToDecimal(faker.Commerce.Price()),
            Stock = faker.Commerce.Random.Int(1, 100)
        };
        products.Add(product);
    }

    // 100 veriyi tek seferde toplu (bulk) olarak gönderiyoruz
    await context.Products.AddRangeAsync(products, cancellationToken);
    await context.SaveChangesAsync(cancellationToken);

    return Results.Ok("Seed Data Baþarýyla Çalýþtýrýldý.");
});


app.MapPost("/create", async (CreateProductDTO productDTO, ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    bool isNameExist = await context.Products.AnyAsync(w => w.Name == productDTO.Name, cancellationToken);
    if (isNameExist)
    {
        return Results.Ok("Bu isimde ürün vardýr.");
    }
    Product product = new(Guid.NewGuid())
    {
        Name = productDTO.Name,
        Price = productDTO.Price,
        Stock = productDTO.Stock
    };
    await context.AddAsync(product);
    await context.SaveChangesAsync();
    return Results.Ok("Ürün Baþarýlý Bir Þekilde Oluþturuldu");

});
app.MapPut("/update/{id}", async (Guid id, UpdateProductDTO updateProductDTO, ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    if (product is null)
    {
        return Results.NotFound("Güncellenmek istenen ürün bulunamadý.");
    }

    if (product.Name != updateProductDTO.Name)
    {
        bool isNameExist = await context.Products.AnyAsync(w => w.Name == updateProductDTO.Name && w.Id != id, cancellationToken);
        if (isNameExist)
        {
            return Results.BadRequest("Bu isimde baþka bir ürün zaten mevcut.");
        }
    }

    product.Name = updateProductDTO.Name;
    product.Price = updateProductDTO.Price;
    product.Stock = updateProductDTO.Stock;

    await context.SaveChangesAsync(cancellationToken);

    return Results.Ok(new
    {
        Message = "Ürün baþarýyla güncellendi",
        Data = product
    });
});
app.MapGet("/getall", async (ApplicationDbContext context, CancellationToken cancellationtoken) =>
{
    var products = await context.Products.ToListAsync(cancellationtoken);

    return Results.Ok(new
    {
        Message = "Ürün Listesi",
        Data = products
    });
});
app.MapGet("/getbyId/{id}", async (Guid id, ApplicationDbContext context, CancellationToken cancellationtoken) =>
{
    var value = await context.Products.FirstOrDefaultAsync(w => w.Id == id, cancellationtoken);

    if (value == null)
    {
        return Results.BadRequest("Bu Guid Id Degerinde veri bulunamadý.");
    }

    return Results.Ok(new
    {
        Message = "Getirilen Ürün",
        Data = value
    });
});
app.MapGet("/", () => "Hello World!");

//using (var scoped = app.Services.CreateScope())
//{
//    var srv = scoped.ServiceProvider;
//    var context = srv.GetRequiredService<ApplicationDbContext>();
//    context.Database.Migrate(); // <-- API ayaða kalkar kalkmaz hemen SQL'e vurur
//}
app.Run();
