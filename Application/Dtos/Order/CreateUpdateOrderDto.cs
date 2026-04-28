using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Order;

public class CreateUpdateOrderDto
{
    public int TableId { get; set; }
    public int TotalAmount { get; set; }
}
