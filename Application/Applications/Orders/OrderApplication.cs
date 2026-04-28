using Application.Dtos.Order;
using AutoMapper;
using Domain;
using Infrastructure.Repositories.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Orders;

public class OrderApplication : IOrderApplication
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;
    public OrderApplication(IOrderRepository orderRepository,IMapper mapper)
    {
        _mapper = mapper;
        _orderRepository = orderRepository;
        
    }
    public async Task CreateOrder(CreateUpdateOrderDto input)
    {
        var order = _mapper.Map<Order>(input);
        await _orderRepository.CreateOrder(order);
    }

    public async Task DeleteOrder(int id)
    {
        var order = await _orderRepository.GetOrderById(id);
        if(order==null)
        {
            throw new Exception("Order not found");
        }
        await _orderRepository.DeleteOrder(order);
    }

    public async Task<List<OrderDto>> GetAllOrders()
    {
        var orders = await _orderRepository.GetOrders();
      return  _mapper.Map<List<OrderDto>>(orders);
    }

    public async Task<OrderDto> GetOrderbyId(int id)
    {
        var order = await _orderRepository.GetOrderById(id);
        if (order == null)
        {
            throw new Exception("Order not Found");
        }
        return _mapper.Map<OrderDto>(order);
    }

    public async Task UpdateOrder(int id, CreateUpdateOrderDto input)
    {
        var order = await _orderRepository.GetOrderById(id);
        if (order == null)
            throw new Exception("Order not found");
        _mapper.Map(input ,order);
        await _orderRepository.UpdateOrder(order);

    }
}
