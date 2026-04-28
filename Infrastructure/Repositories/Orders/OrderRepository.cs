using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Orders;

public class OrderRepository : IOrderRepository
{
    private readonly DataContext _context;
    public OrderRepository(DataContext context)
    {
        _context=context;
    }
    public async Task CreateOrder(Order order)
    {
       await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteOrder(Order order)
    {
       _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
    }

    public async Task<Order> GetOrderById(int id)
    {
        return await _context.Orders.FindAsync(id);
    }

    public async Task<List<Order>> GetOrders()
    {
        return await _context.Orders.ToListAsync();
    }

    public  Task UpdateOrder(Order order)
    {
        _context.Orders.Update(order);
        return _context.SaveChangesAsync();
    }
}
