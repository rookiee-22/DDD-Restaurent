using Application.Dtos.Admin;
using Application.Dtos.Bill;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Admins;

public interface IAdminApplication
{
    public Task CreateAdmin(CreateUpdateAdminDto input);
    public Task UpdateAdmin(int id, CreateUpdateAdminDto input);
    public Task DeleteAdmin(int id);
    public Task<AdminDto> GetAdminById( int id);
    public Task<List<AdminDto>> GetAdmins();
}
