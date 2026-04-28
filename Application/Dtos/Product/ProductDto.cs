using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Product;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string CategoryId { get; set; }
    public int Price { get; set; }
    public string ImagePath { get; set; }
}
