using Application.Dtos.Admin;
using Application.Dtos.Bill;
using Application.Dtos.Cart;
using Application.Dtos.CartItem;
using Application.Dtos.Category;
using Application.Dtos.Order;
using Application.Dtos.Product;
using Application.Dtos.Table;
using AutoMapper;
using Domain;

namespace Application.Common;

public class Mapping : Profile
{
    public Mapping()
    {
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateUpdateCategoryDto, Category>();
        CreateMap<Product, ProductDto>();
        CreateMap<CreateUpdateProductDto, Product>();
        CreateMap<Bill, BillDto>();
        CreateMap<CreateUpdateBillDto, Bill>();
        CreateMap<Cart, CartDto>();
        CreateMap<CreateUpdateCartDto, Cart>();
        CreateMap<CartItem, CartItemDto>();
        CreateMap<CreateUpdateCartItemDto, CartItem>();
        CreateMap<Order, OrderDto>();
        CreateMap<CreateUpdateOrderDto, Order>();
        CreateMap<Table, TableDto>();
        CreateMap<CreateUpdateTableDto, Table>();
        CreateMap<CreateUpdateAdminDto, Admin>();
        CreateMap<Admin , AdminDto>();
    }
}
