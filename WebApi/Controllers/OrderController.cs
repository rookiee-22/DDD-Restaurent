using Application.Applications.Orders;
using Application.Dtos.Order;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderApplication _orderApplication;
        public OrderController(IOrderApplication orderApplication)
        {
            _orderApplication = orderApplication;
        }
        [HttpPost]
        public async Task<ActionResult> CreateOrder(CreateUpdateOrderDto input)
        {
            try
            {
                await _orderApplication.CreateOrder(input);
                return Ok("Order ADded");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<List<OrderDto>> GetOrders()
        {
            return await _orderApplication.GetAllOrders();
        }
        [HttpGet("{id}")]
        public async Task<OrderDto> GetOrderById(int id)
        {
            return await _orderApplication.GetOrderbyId(id);
        }
        [HttpPut("{id}")]
        public async Task UpdaeOrder(int id,CreateUpdateOrderDto input)
        {
            var order = await _orderApplication.GetOrderbyId(id);
            if (order == null)
                throw new Exception("Order Not FOund");
            await _orderApplication.UpdateOrder(id, input);
        }
        [HttpDelete("{id}")]
        public async Task DeleteOrder(int id)
        {
            await _orderApplication.DeleteOrder(id);
        }

    }
}
