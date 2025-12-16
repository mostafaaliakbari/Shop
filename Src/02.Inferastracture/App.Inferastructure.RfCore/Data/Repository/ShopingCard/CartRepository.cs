

using Microsoft.EntityFrameworkCore;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<CartItem> AddToCartAsync(CartItem cartItem)
    {
        var existingItem = await GetCartItemAsync(cartItem.UserId, cartItem.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += cartItem.Quantity;
            await UpdateCartItemAsync(existingItem);
            return existingItem;
        }
        else
        {
            _context.CartItems.Add(cartItem);
            await _context.SaveChangesAsync();
            return cartItem;
        }
    }

    public async Task<bool> CartItemExistsAsync(int userId, int productId)
    {
        return await _context.CartItems
                       .AnyAsync(ci => ci.UserId == userId && ci.ProductId == productId);
    }

    public async Task ClearCartAsync(int userId)
    {
        var cartItems = await GetUserCartAsync(userId);
        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync();
    }

    public async Task<CartItem> GetCartItemAsync(int userId, int productId)
    {
        return await _context.CartItems
                       .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);
    }

    public async Task<int> GetCartItemCountAsync(int userId)
    {
        return await _context.CartItems
                       .Where(ci => ci.UserId == userId)
                       .SumAsync(ci => ci.Quantity);
    }

    public async Task<IEnumerable<CartItem>> GetUserCartAsync(int userId)
    {
        return await _context.CartItems
                       .Where(ci => ci.UserId == userId)
                       .Include(ci => ci.Product)
                       .ThenInclude(p => p.Category)
                       .ToListAsync();
    }

    public async Task RemoveFromCartAsync(int userId, int productId)
    {
        var cartItem = await GetCartItemAsync(userId, productId);
        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateCartItemAsync(CartItem cartItem)
    {
        _context.CartItems.Update(cartItem);
        await _context.SaveChangesAsync();
    }
}

