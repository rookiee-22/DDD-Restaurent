using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain;

public class Cart : BaseEntity
{
    public int Id { get; set; }
    [ForeignKey("Table")]
    public int TableId { get; set; }
    public Table Table { get; set; }
    public List<CartItem> Items { get; set; }= new List<CartItem>();
    public int TotalAmount { get; set; }
    public string Note { get; set; } = null;
}
