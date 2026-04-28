

using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Bill:BaseEntity
{
    
    public int Id { get; set; }

    public string BillNumber { get; set; } = string.Empty;
    public string? Name { get; set; }
    public long? MobileNumber { get; set; }
    public string? PaymentMethod { get; set; }

    public int TableId { get; set; }
    public Table Table { get; set; } = null!;

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;



    public int TotalAmount { get; set; }
}