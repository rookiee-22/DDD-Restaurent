
namespace Application.Dtos.Bill;

public class CreateUpdateBillDto
{
    public string Name { get; set; } 
    public long MobileNumber { get; set; }
    public string PaymentMethod { get; set; }
    public int TableId { get; set; }
    public int OrderId { get; set; }
        public int TotalAmount { get; set; }
        public string Note { get; set; } = null;
}
