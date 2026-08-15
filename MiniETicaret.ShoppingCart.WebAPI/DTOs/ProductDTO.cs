namespace MiniETicaret.ShoppingCart.WebAPI.DTOs
{
    public sealed record ProductDTO(
        Guid Id,
        string Name,
        decimal Price,
        int Stock
    );
}
