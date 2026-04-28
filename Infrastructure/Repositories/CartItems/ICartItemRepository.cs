using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.CartItems;

public interface ICartItemRepository
{
    public Task CreateCartItem(CartItem cartItem);
    public Task UpdateCartItem(CartItem cartItem);
    public Task DeleteCartItem(CartItem cartItem);
    public Task<CartItem> GetCartItemById(int id);
    public Task<List<CartItem>> GetCartItems();
}
