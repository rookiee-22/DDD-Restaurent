using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain;

public class Otp
{
    [Key]
    public int Id { get; set; }
    public int Code { get; set; }
    public DateTime CreateDate { get; set; }

    [ForeignKey("Admin")]
    public int AdminId { get; set; }
    public Admin Admin { get; set; }
}
