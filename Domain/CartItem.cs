using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain;

public class CartItem: BaseEntity
{
    public  int Id { get; set; }

    [ForeignKey("Product")]
    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int ProductPrice { get; set; }
    public int Quantity { get; set; }
    
}
