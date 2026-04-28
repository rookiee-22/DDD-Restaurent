using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Order;

public class OrderDto
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public int TotalAmount { get; set; }
     public string Note { get; set; } = null;
}
