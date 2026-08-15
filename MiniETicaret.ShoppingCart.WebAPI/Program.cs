using Microsoft.EntityFrameworkCore;
using MiniETicaret.ShoppingCart.WebAPI.Context;
using MiniETicaret.ShoppingCart.WebAPI.DTOs;
using MiniETicaret.ShoppingCart.WebAPI.Models;
using TS.Result;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQL")));



app.MapGet("/", () => "Hello World!");

app.MapGet("/shoppingcartGetAll", async (ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
{
    List<ShoppingCart> shoppingCarts = await dbContext.Set<ShoppingCart>().ToListAsync(cancellationToken);
    HttpClient httpClient = new HttpClient();
    var messsage = await httpClient.GetAsync("http://localhost:5000/productGetAll");
    Result<List<ProductDTO>>? products = new(new List<ProductDTO>());
    if (messsage.IsSuccessStatusCode)
    {
        products = await messsage.Content.ReadFromJsonAsync<Result<List<ProductDTO>>>();

    }
    List<ShoppingCartDto> response = shoppingCarts.Select(sc => new ShoppingCartDto
    {
        Id = sc.Id,
        ProductId = sc.ProductId,
        Stock = sc.Stock,
        ProductName = products!.Data!.First(w => w.Id == sc.ProductId).Name,
        ProductPrice = products.Data!.First(w => w.Id == sc.ProductId).Price
    }).ToList();
});

app.MapPost("/create", async (ApplicationDbContext dbContext, CreateShoppingCartDto dto, CancellationToken cancellationToken) =>
{
    ShoppingCart shoppingCart = new()
    {
        ProductId = dto.ProductId,
        Stock = dto.Stock,
    };
    await dbContext.AddAsync(shoppingCart, cancellationToken);
    await dbContext.SaveChangesAsync(cancellationToken);
    var messeage = "Oluþturulan Deðer:" + shoppingCart.Id + " Ürün Id: " + shoppingCart.ProductId + " Stok: " + shoppingCart.Stock;
    return Results.Ok(messeage);
});

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}
app.Run();
