using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Cart;

public class CartDto
{
    public int Id { get; set; }
    public List<CartItem.CartItemDto> CartItems { get; set; }
    public int TableId { get; set; }
    public int TotalAmount { get; set; }
    public string Note { get; set; } = null;
}
