using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Orders;

public interface IOrderRepository
{
    public Task CreateOrder(Order order);
    public Task UpdateOrder(Order order);
    public Task DeleteOrder(Order order);
    public Task<Order> GetOrderById(int id);
    public Task<List<Order>> GetOrders();
}
