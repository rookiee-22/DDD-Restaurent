using Application.Applications.Tables;
using Application.Dtos.Table;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        private readonly ITableApplication _tableApplication;
        public TableController(ITableApplication tableApplication)
        {
            _tableApplication = tableApplication;   
        }
        [HttpPost]
        public async  Task<ActionResult> AddTable(CreateUpdateTableDto input)
        {
            try {
            await _tableApplication.CreateTable(input);
                return Ok("Table Created");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<List<TableDto>> GetTables()
        {
            return await _tableApplication.GetAllTables();
        }
        [HttpGet("{id}")]
        public async Task<TableDto> GetTableById(int id)
        {
            return await _tableApplication.GetTableById(id);
        }
       
        [HttpPut("{id}")]
        public async Task  UpdateTable(int id,CreateUpdateTableDto input)
        {
           var table = await _tableApplication.GetTableById(id);
            if (table == null)
            {
                throw new Exception("Table not found");
            }
            await _tableApplication.UpdateTable(id,input);
        }
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
           await _tableApplication.DeleteTable(id);
        }
        }
}
