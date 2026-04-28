using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain;

public class Admin :BaseEntity
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    [EmailAddress]
    public string Email {  get; set; }
    public string Password { get; set; }
   
   
}
