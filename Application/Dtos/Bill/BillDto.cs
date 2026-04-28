
namespace Application.Dtos.Bill;

public class BillDto
{
    public int Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public long? MobileNumber { get; set; }
    public string? PaymentMethod { get; set; }
    public int OrderId { get; set; }
    public string Name { get; set; }
    public int TableId { get; set; }
    public int TotalAmount { get; set; }
     public string Note { get; set; } = null;
}
