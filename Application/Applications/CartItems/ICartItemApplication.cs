using Application.Dtos.CartItem;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.CartItems;

public interface ICartItemApplication
{
    public Task CreateCartItem(CreateUpdateCartItemDto input);
    public Task UpdateCartItem(int id, CreateUpdateCartItemDto input);
    public Task DeleteCartItem(int id);
    public Task<CartItemDto> GetCartItembyId(int id);
    public Task<List<CartItemDto>> GetAllCartItems();
}
