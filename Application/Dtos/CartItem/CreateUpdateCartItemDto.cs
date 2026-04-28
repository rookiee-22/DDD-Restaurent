using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.CartItem;

public class CreateUpdateCartItemDto
{
   
    public int ProductId { get; set; }
    
    public int Quantity { get; set; }
}
