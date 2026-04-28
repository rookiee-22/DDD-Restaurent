using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Bills;

public class BillRepository : IBillRepository
{
    private readonly DataContext _context;
    public BillRepository(DataContext context)
    {
        _context=context; 
    }
    public async Task CreateBill(Bill bill)
    {
        await _context.Bills.AddAsync(bill);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBill(Bill bill)
    {
      _context.Bills.Remove(bill);
        await _context.SaveChangesAsync();
    }

    public async Task<Bill> GetBillById(int id)
    {
       return await _context.Bills.FindAsync(id);
    }

    public async Task<List<Bill>> GetBills()
    {
        return await _context.Bills.ToListAsync();
    }

    public Task UpdateBill(Bill bill)
    {
       _context.Bills.Update(bill);
        return _context.SaveChangesAsync();
    }
}
