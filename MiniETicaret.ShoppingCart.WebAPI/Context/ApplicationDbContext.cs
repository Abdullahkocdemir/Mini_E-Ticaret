using Microsoft.EntityFrameworkCore;

namespace MiniETicaret.ShoppingCart.WebAPI.Context
{
    public sealed class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Models.ShoppingCart> ShoppingCarts { get; set; }
    }
}
