namespace MiniETicaret.ShoppingCart.WebAPI.DTOs
{
    public sealed record CreateShoppingCartDto(Guid ProductId, int Stock);

    public sealed record ShoppingCartDto/*(Guid Id, Guid ProductId, int Stock);*/
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public int Stock { get; set; }
    }

}
