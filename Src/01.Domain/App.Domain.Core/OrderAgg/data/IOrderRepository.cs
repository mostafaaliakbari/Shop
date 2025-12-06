
public interface IOrderRepository
{
    Task<Order> GetByIdAsync(int id);
    Task<Order> GetByIdWithItemsAsync(int id);
    Task<IEnumerable<Order>> GetUserOrdersAsync(int userId);
    Task<Order> CreateOrderAsync(Order order);
    Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
    Task<bool> ExistsAsync(int id);
}

