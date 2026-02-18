using OrderManagement.Api.Entities;
using OrderManagement.Api.Enums;
using OrderManagement.Api.Repositories.Interfaces;
using OrderManagement.Api.Services.Interfaces;

namespace OrderManagement.Api.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;    
        }

        public async Task CancelOrderAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);
            if (order is null)
            {
                throw new InvalidOperationException("Order is not found.");
            }
            if (order.Status == Status.Canceled)
            {
                throw new InvalidOperationException("Order is already canceled.");
            }
            order.Status = Status.Canceled;
            await _repository.DeleteAsync(id);
        }

        public async Task CreateOrderAsync(Order order)
        {
            if (order.TotalAmount < 0)
            {
                throw new ArgumentException("Total amount can not be negative.");
            }

            order.OrderedAt = DateTime.UtcNow;
            order.Status = Enums.Status.Pending;
            await _repository.AddAsync(order);
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task UpdateOrderAsync(int id, Order order)
        {
            var _order = await _repository.GetByIdAsync(id);
            if (_order is null)
            {
                throw new InvalidOperationException("Order is not found.");   
            }
            if (_order.Status == Status.Canceled)
            {
                throw new InvalidOperationException("Canceled order cannot be updated");
            }
            
            _order.CustomerName = order.CustomerName;
            _order.CustomerEmail = order.CustomerEmail;
            _order.Address = order.Address;
            _order.TotalAmount = order.TotalAmount;

            await _repository.UpdateAsync(_order);
        }
    }
}
