using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Carts;

public interface ICartRepository
{
    public Task CreateCart(Cart cart);
    public Task UpdateCart(Cart cart);
    public Task DeleteCart(Cart cart);
    public Task<Cart> GetCartById(int id);
    public Task<List<Cart>> GetCarts();
}
