using Microsoft.EntityFrameworkCore;
using MiniETicaret.Product.WebAPI.Models;

namespace MiniETicaret.Product.WebAPI.Context
{
    public sealed class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<MiniETicaret.Product.WebAPI.Models.Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MiniETicaret.Product.WebAPI.Models.Product>().Property(p => p.Name).IsRequired();
            modelBuilder.Entity<MiniETicaret.Product.WebAPI.Models.Product>().Property(p => p.Price).HasColumnType("money").IsRequired();

        }
    }
}
