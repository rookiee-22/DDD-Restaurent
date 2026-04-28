using Application.Dtos.CartItem;
using AutoMapper;
using Domain;
using Infrastructure.Repositories.CartItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.CartItems;

public class CartItemApplication : ICartItemApplication
{
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IMapper _mapper;
    public CartItemApplication(ICartItemRepository cartItemRepository,IMapper mapper)
    {
        _mapper = mapper;
        _cartItemRepository = cartItemRepository;
    }
    public async Task CreateCartItem(CreateUpdateCartItemDto input)
    {
        var cartItem = _mapper.Map<CartItem>(input);
        await _cartItemRepository.CreateCartItem(cartItem);
    }

    public async Task DeleteCartItem(int id)
    {
        var cartItem = await _cartItemRepository.GetCartItemById(id);
        if (cartItem == null)
        {
            throw new Exception("CartItem not found");
        } 
        await _cartItemRepository.DeleteCartItem(cartItem);
    }

    public async Task<List<CartItemDto>> GetAllCartItems()
    {
        var cartItems = await _cartItemRepository.GetCartItems();
        return _mapper.Map<List<CartItemDto>>(cartItems);

    }

    public async Task<CartItemDto> GetCartItembyId(int id)
    {
        var cartItem = await  _cartItemRepository.GetCartItemById(id);
        return _mapper.Map<CartItemDto>(cartItem);
    }

    public async Task UpdateCartItem(int id, CreateUpdateCartItemDto input)
    {
        var cartItem = await _cartItemRepository.GetCartItemById(id);
        if (cartItem == null)
        {
            throw new Exception("CartItem not found");
        }
        _mapper.Map(input, cartItem);
        await _cartItemRepository.UpdateCartItem(cartItem);
    }
}
