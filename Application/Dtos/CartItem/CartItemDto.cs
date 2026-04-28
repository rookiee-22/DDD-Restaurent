using System;
using System.Collections.Generic;
using System.Text;

namespace  Application.Dtos.CartItem;

public class CartItemDto
{
    public int Id { get; set; }
        public int ProductId { get; set; }
    public int ProductPrice { get; set; }
    public int Quantity { get; set; }
}
