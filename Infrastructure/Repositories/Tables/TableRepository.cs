using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Tables;

public class TableRepository : ITableRepository
{
    private readonly DataContext _context;
    public TableRepository(DataContext context)
    {
        _context = context;
    }
    public async Task CreateTable(Table table)
    {
       await _context.Tables.AddAsync(table);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTable(Table table)
    {
        _context.Tables.Remove(table);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Table>> GetTables()
    {
        return await _context.Tables.ToListAsync();
    }

    public async Task<Table> GetTableById(int id)
    {
        return await _context.Tables.FindAsync(id);
    }

    public Task UpdateTable(Table table)
    {
        _context.Tables.Update(table);
        return _context.SaveChangesAsync();
    }
}
