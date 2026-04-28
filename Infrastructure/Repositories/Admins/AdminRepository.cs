using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Admins;

public class AdminRepository : IAdminRepository
{
    private readonly DataContext _context;
    public AdminRepository(DataContext context)
    {
        _context = context;
    }
    public async Task CreateAdmin(Admin admin)
    {
        await _context.Admins.AddAsync(admin);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAdmin(Admin admin)
    {
        _context.Admins.Remove(admin);
        await _context.SaveChangesAsync();
    }

    public async Task<Admin> GetAdminById(int id)
    {
        return await _context.Admins.FindAsync(id);
    }

    public async Task<List<Admin>> GetAdmins()
    {
        return await _context.Admins.ToListAsync();
    }

    public async Task UpdateAdmin(Admin admin)
    {
        _context.Admins.Update(admin);
        await _context.SaveChangesAsync();
    }
}
