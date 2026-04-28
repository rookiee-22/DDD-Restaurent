using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain;

public class Product: BaseEntity
{
    [Key]
    public int Id { get; set; }
public string Name { get; set; }
   public string Description { get; set; }
    public int Price { get; set; }
    public string ImagePath { get; set; }
    [ForeignKey("Category")]
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}
