using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Cart;

public class CreateUpdateCartDto
{
    public int TableId { get; set; }
    public List<CartItem.CartItemDto> CartItems { get; set; }
     public string Note { get; set; } = null;
    public int TotalAmount { get; set; }
}
