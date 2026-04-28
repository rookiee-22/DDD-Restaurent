using Application.Dtos.Admin;
using AutoMapper;
using Domain;
using Infrastructure.Repositories.Admins;

namespace Application.Applications.Admins;

public class AdminApplication : IAdminApplication
{
    private readonly IAdminRepository _adminRepository;
    private readonly IMapper _mapper;
    public AdminApplication(IAdminRepository adminRepository, IMapper mapper)
    {
        _mapper = mapper;
        _adminRepository = adminRepository;
    }
    public async Task CreateAdmin(CreateUpdateAdminDto input)
    {
        var admin = _mapper.Map<Admin>(input);
        await _adminRepository.CreateAdmin(admin);
    }

    public async Task DeleteAdmin(int id)
    {
        var admin = await _adminRepository.GetAdminById(id);
        if (admin == null)
            throw new Exception("ADmin Not Found");
        await _adminRepository.DeleteAdmin(admin);
    }

    public async Task<AdminDto> GetAdminById(int id)
    {
        var admin = await _adminRepository.GetAdminById(id);
        if (admin == null)
            throw new Exception("Admin Not Found.");
        return _mapper.Map<AdminDto>(admin);
    }

    public async Task<List<AdminDto>> GetAdmins()
    {
      var admins=  await _adminRepository.GetAdmins();
        return _mapper.Map<List<AdminDto>>(admins);
    }

    public async Task UpdateAdmin(int id, CreateUpdateAdminDto input)
    {
        var admin = await _adminRepository.GetAdminById(id);
        if (admin == null)
            throw new Exception("Admin Not FOund");
        await _adminRepository.UpdateAdmin(admin);
    }
}
