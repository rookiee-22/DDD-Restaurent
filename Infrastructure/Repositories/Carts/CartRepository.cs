using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Carts;

public class CartRepository : ICartRepository
{
    private readonly DataContext _context;
    public CartRepository(DataContext context)
    {
        _context = context;
    }
    public async Task CreateCart(Cart cart)
    {
       await _context.Carts.AddAsync(cart);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCart(Cart cart)
    {
       _context.Carts.Remove(cart);
        await _context.SaveChangesAsync();
    }

    public async Task<Cart> GetCartById(int id)
    {
       return await _context.Carts.FindAsync(id);
    }

    public async Task<List<Cart>> GetCarts()
    {
       return await _context.Carts.ToListAsync();
    }

    public Task UpdateCart(Cart cart)
    {
       _context.Carts.Update(cart);
        return _context.SaveChangesAsync();
    }
}
