using Application.Applications.Bills;
using Application.Dtos.Bill;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
        private readonly IBillApplication _billApplication;
        public BillController(IBillApplication billApplication)
        {
            _billApplication = billApplication;
        }
        [HttpPost]
        public async Task<ActionResult> AddBill(CreateUpdateBillDto input)
        {
            try
            {
                await _billApplication.CreateBill(input);
                return Ok("Bill Created");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult<List<BillDto>>> GetBills()
        {
            try
            {
                var bills = await _billApplication.GetAllBills();
                return Ok(bills);
            }
            catch
            {
                return NotFound("No BIll Found");
            }
            
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<BillDto>> GetBillById(int id)
        {
            try
            {
                var bill = await _billApplication.GetBillbyId(id);
                return Ok(bill);
            }
            catch
            {
                return NotFound();
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateBill(int id, CreateUpdateBillDto input)
        {
            try
            {
                var bill = await _billApplication.GetBillbyId(id);
                if (bill == null)
                {
                    throw new Exception("Bill not found");
                }
                await _billApplication.UpdateBill(id, input);
                return Ok("Bill Updated.");
            }
            catch
            {
                return BadRequest();
            }
          }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBill(int id)
        {
            try
            {
                await _billApplication.DeleteBill(id);
                return Ok("Bill Deleted");
            }
            catch
            {
                return BadRequest();
            }
        }
    }
}
