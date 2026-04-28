using Application.Dtos.Bill;
using AutoMapper;
using Infrastructure.Repositories.Bills;
using Domain;   
namespace Application.Applications.Bills;

public class BillApplication : IBillApplication
{
    private readonly IBillRepository _billRepository;
    private readonly IMapper _mapper;
    public BillApplication(IBillRepository billRepository, IMapper mapper)
    {
        _billRepository = billRepository;
        _mapper = mapper;
    }
    public async Task CreateBill(CreateUpdateBillDto input)
    {
        var bill = _mapper.Map<Bill>(input);
            await _billRepository.CreateBill(bill);
    }

    public async Task DeleteBill(int id)
    {
        var bill = await _billRepository.GetBillById(id);
        if(bill == null)
            throw new Exception("Bill not found");
        await _billRepository.DeleteBill(bill);
    }

    public async Task<List<BillDto>> GetAllBills()
    {
        var bills= await _billRepository.GetBills();
        return _mapper.Map<List<BillDto>>(bills);
    }

    public async Task<BillDto> GetBillbyId(int id)
    {
        var bill = await _billRepository.GetBillById(id);
        if(bill == null)
            throw new Exception("Bill not found");
        return _mapper.Map<BillDto>(bill);
    }

    public async Task UpdateBill(int id, CreateUpdateBillDto input)
    {
        var bill =  _billRepository.GetBillById(id).Result;
        if(bill == null)
            throw new Exception("Bill not found");
        _mapper.Map(input, bill);
        await _billRepository.UpdateBill(bill);

    }
}
