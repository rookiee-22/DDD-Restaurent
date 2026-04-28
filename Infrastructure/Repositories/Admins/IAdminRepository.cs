using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Admins;

public interface IAdminRepository
{
    public Task CreateAdmin(Admin admin);
    public Task UpdateAdmin(Admin admin);
    public Task DeleteAdmin(Admin admin);
    public Task<Admin> GetAdminById(int id);
    public Task<List<Admin>> GetAdmins();
}
