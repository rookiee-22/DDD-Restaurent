using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain;

public class Order: BaseEntity
{
    [Key]
    public int Id { get; set; }
    [ForeignKey("Table")]
    public int TableNumber { get; set; }
    public Table Table { get; set; }
    public List<Cart> CartItems { get; set; } = new List<Cart>();

}
