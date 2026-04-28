using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.Admin;

public class CreateUpdateAdminDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}
