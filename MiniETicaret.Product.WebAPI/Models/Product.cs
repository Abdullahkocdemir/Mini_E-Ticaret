namespace MiniETicaret.Product.WebAPI.Models
{
    public class Product
    {
        // Boş bir constructor bırakıyoruz. EF Core veritabanından okurken bunu kullanır.
        public Product()
        {
        }

        // Yeni ürün oluştururken kullanmak için bu constructor'ı tanımlıyoruz.
        public Product(Guid id)
        {
            // Gelen id boş ise (Guid.Empty) yeni bir tane üret, doluysa geleni kullan.
            // "this.Id" kullanarak sınıfın kendi property'sine atama yapıyoruz.
            this.Id = id == Guid.Empty ? Guid.NewGuid() : id;
        }

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}