using OrderManagement.Api.Entities;

namespace OrderManagement.Api.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order?> GetByIdAsync(int id);
        Task<List<Order>> GetAllAsync();
        Task CreateOrderAsync(Order order);
        Task UpdateOrderAsync(int id, Order order);
        Task CancelOrderAsync(int id);
    }
}
