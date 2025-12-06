
public interface ICartRepository
{
    Task<CartItem> GetCartItemAsync(int userId, int productId);
    Task<IEnumerable<CartItem>> GetUserCartAsync(int userId);
    Task<CartItem> AddToCartAsync(CartItem cartItem);
    Task UpdateCartItemAsync(CartItem cartItem);
    Task RemoveFromCartAsync(int userId, int productId);
    Task ClearCartAsync(int userId);
    Task<bool> CartItemExistsAsync(int userId, int productId);
    Task<int> GetCartItemCountAsync(int userId);
}

