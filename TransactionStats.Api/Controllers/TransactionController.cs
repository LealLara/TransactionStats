using Microsoft.AspNetCore.Mvc; 
using TransacoesApi.Donain.Interfaces;
using TransactionStats.Api.Dto;

namespace TransactionStats.Api.Controllers
{
    [ApiController]
    [Route("transacao")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionStoreService _service;

        public TransactionController(ITransactionStoreService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Post([FromBody] TransactionDTO transacao)
        {
            if (!ModelState.IsValid)
                return BadRequest("Modelo inválido!");

            _service.Adicionar(transacao.ToModel());

            return Created("", null);
        }
    }
}