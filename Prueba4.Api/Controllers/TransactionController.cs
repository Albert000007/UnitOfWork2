using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Prueba4.Core.DTOs;
using Prueba4.Core.Services;

namespace Prueba4.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly TransactionServices _service;
        public TransactionController(TransactionServices service)
        {
            _service = service;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransactionByIdAsync(int id)
        {
            var transaction = await _service.GetTransactionByIdAsync(id);
            if(transaction == null) return NotFound();

           return Ok(transaction);
        }
        [HttpPost]
        public async Task<IActionResult> CreateTransactionAsync([FromBody] CreateTransactionDto dto)
        {
            await _service.CreateTransactionAsync(dto);
            return Ok(new { message="OK" });
        }
    }
}
