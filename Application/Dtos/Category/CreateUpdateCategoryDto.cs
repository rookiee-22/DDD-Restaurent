using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Category;

public class CreateUpdateCategoryDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string ImagePath { get; set; }
}
