using Application.Dtos.Cart;
using AutoMapper;
using Domain;
using Infrastructure.Repositories.Carts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Carts;

public class CartApplication : ICartApplication
{
    private readonly ICartRepository _cartRepository;
    private readonly IMapper _mapper;
    public CartApplication(ICartRepository cartRepository,IMapper mapper)
    {
        _cartRepository = cartRepository;
        _mapper = mapper;
    }
    public async Task CreateCart(CreateUpdateCartDto input)
    {
        var cart = _mapper.Map<Cart>(input);
        await _cartRepository.CreateCart(cart);
    }

    public async Task DeleteCart(int id)
    {
        var cart = await _cartRepository.GetCartById(id);
        if(cart == null)
            throw new Exception("Cart not found");
        await _cartRepository.DeleteCart(cart);
    }

    public async Task<List<CartDto>> GetAllCarts()
    {
       var cart=await _cartRepository.GetCarts();
        return _mapper.Map<List<CartDto>>(cart);
    }

    public async Task<CartDto> GetCartbyId(int id)
    {
        var cart = await _cartRepository.GetCartById(id);
         if(cart == null)
            throw new Exception("Cart not found");
         return _mapper.Map<CartDto>(cart);
    }

    public async Task UpdateCart(int id, CreateUpdateCartDto input)
    {
        var cart = await _cartRepository.GetCartById(id);
        if(cart == null) throw new Exception("Cart not found");
        _mapper.Map(input, cart);
        await _cartRepository.UpdateCart(cart);
    }
}
