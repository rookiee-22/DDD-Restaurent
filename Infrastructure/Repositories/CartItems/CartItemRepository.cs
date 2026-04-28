using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.CartItems;

public class CartItemRepository : ICartItemRepository
{
    private readonly DataContext _context;
    public CartItemRepository(DataContext context)
    {
        _context = context;
    }
    public async Task CreateCartItem(CartItem cartItem)
    {
        await _context.CartItems.AddAsync(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCartItem(CartItem cartItem)
    {
         _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task<CartItem> GetCartItemById(int id)
    {
       return await _context.CartItems.FindAsync(id);
    }

    public async Task<List<CartItem>> GetCartItems()
    {
       return await _context.CartItems.ToListAsync();
    }

    public  Task UpdateCartItem(CartItem cartItem)
    {
            _context.CartItems.Update(cartItem);
       return _context.SaveChangesAsync();
    }
}
