using System.Transactions;
using Microsoft.AspNetCore.Mvc;
using TransacoesApi.Donain.Entities;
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
        /// <summary>
        /// Adiciona uma nova transação à fila de processamento.
        /// </summary>
        [HttpPost]
        public IActionResult Post([FromBody] TransactionDTO valor)
        {
            TransactionModel valorReal = valor.ToModel();

            if (valorReal == null)
                return BadRequest();

            if (valorReal.Valor < 0)
                return UnprocessableEntity();

            if (valorReal.DataHora > DateTimeOffset.UtcNow)
                return UnprocessableEntity();
             
            _service.Adicionar(valorReal);

            return Created("", null);
        }

        /// <summary>
        /// Remove todas as transações armazenadas na fila.
        /// </summary>
        [HttpDelete]
        public IActionResult Delete()
        {
            _service.Limpar();
            return Ok();
        }
    }
}