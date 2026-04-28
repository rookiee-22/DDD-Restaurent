using Application.Dtos.Bill;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Bills;

public interface IBillApplication
{
    public Task CreateBill(CreateUpdateBillDto input);
    public Task UpdateBill(int id, CreateUpdateBillDto input);
    public Task DeleteBill(int id);
    public Task<BillDto> GetBillbyId(int id);
    public Task<List<BillDto>> GetAllBills();
}
