using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Product;

public class CreateUpdateProductDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int Price { get; set; }
    public string ImagePath { get; set; }
    public int CategoryId { get; set; }
}
