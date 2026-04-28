using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Bills;

public interface IBillRepository
{
    public Task CreateBill(Bill bill);
    public Task UpdateBill(Bill bill);
    public Task DeleteBill(Bill bill);
    public Task<Bill> GetBillById(int id);
    public Task<List<Bill>> GetBills();
}
