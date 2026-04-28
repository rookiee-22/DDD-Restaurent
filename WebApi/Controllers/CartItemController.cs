using Application.Applications.CartItems;
using Application.Dtos.CartItem;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemApplication _cartItemApplication;
        public CartItemController(ICartItemApplication cartItemApplication)
        {
            _cartItemApplication = cartItemApplication;
        }
        [HttpPost]
        public async Task<ActionResult> AddCartItem(CreateUpdateCartItemDto input)
        {
            try
            {
                await _cartItemApplication.CreateCartItem(input);
                return Ok("Cart Item Added.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<List<CartItemDto>> GetCartItems()
        {
            return await _cartItemApplication.GetAllCartItems();
        }
        [HttpGet("{id}")]
        public async Task<CartItemDto> GetCartItemById(int id)
        {
            return await _cartItemApplication.GetCartItembyId(id);

        }
        [HttpPut("{id}")]
        public async Task UpdateCartItem(int id, CreateUpdateCartItemDto input)
        {
            var cartItem = await _cartItemApplication.GetCartItembyId(id);
            if(cartItem==null)
            {
                throw new Exception("Cart Item Not Found");
            }
            _cartItemApplication.UpdateCartItem(id, input);
        }
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await _cartItemApplication.DeleteCartItem(id);
        }


    }
}
