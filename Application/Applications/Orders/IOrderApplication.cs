using Application.Dtos.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Orders;

public interface IOrderApplication
{
    public Task CreateOrder(CreateUpdateOrderDto input);
    public Task UpdateOrder(int id, CreateUpdateOrderDto input);
    public Task DeleteOrder(int id);
    public Task<OrderDto> GetOrderbyId(int id);
    public Task<List<OrderDto>> GetAllOrders();
}
