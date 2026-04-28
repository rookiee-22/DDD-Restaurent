using Application.Applications.Carts;
using Application.Dtos.Cart;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartApplication _cartApplication;
        public CartController(ICartApplication cartApplication)
        {
            _cartApplication = cartApplication;
        }
        [HttpPost]
        public async Task<ActionResult> AddCart(CreateUpdateCartDto input)
        {
            try
            {
                await _cartApplication.CreateCart(input);
                return Ok("CartAdded");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpGet]
        public async Task<List<CartDto>> GetCarts()
        {
            return await _cartApplication.GetAllCarts();
        }

        [HttpGet("{id}")]
        public async Task<CartDto> Get(int id)
        {
            return await _cartApplication.GetCartbyId(id);

        }
        [HttpPut("{id}")]
        public async Task UpdateCart(int id, CreateUpdateCartDto input)
        {
            var cart = await _cartApplication.GetCartbyId(id);
            if (cart == null)
            {
                throw new Exception("Cart Not Found");
            }
            await _cartApplication.UpdateCart(id, input);
        }
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await _cartApplication.DeleteCart(id);
        }



    }
}
