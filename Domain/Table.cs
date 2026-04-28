using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain;

public class Table: BaseEntity
{
    [Key]

    public int Id { get; set; }

    public string TableName { get; set; }
}
