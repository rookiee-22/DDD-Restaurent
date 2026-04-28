using Application.Dtos.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Carts;

public interface ICartApplication
{
    public Task CreateCart(CreateUpdateCartDto input);
    public Task UpdateCart(int id, CreateUpdateCartDto input);
    public Task DeleteCart(int id);
    public Task<CartDto> GetCartbyId(int id);
    public Task<List<CartDto>> GetAllCarts();
}
