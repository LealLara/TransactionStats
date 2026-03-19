using Microsoft.AspNetCore.Mvc;
using TransacoesApi.Donain.Entities;
using TransacoesApi.Donain.Interfaces;

namespace TransactionStats.Api.Controllers
{
    [ApiController]
    [Route("estatistica")]
    public class StatsController : ControllerBase
    {
        private readonly ITransactionStoreService _service;

        public StatsController(ITransactionStoreService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtém estatísticas das transações realizadas nos últimos 60 segundos,
        /// incluindo total de transações, saldo, média, valor mínimo e máximo.
        /// </summary> 
        [HttpGet]
        public IActionResult Get()
        {
            StatsModel estatistica = _service.ObterTransacoes();
            return Ok(estatistica);
        }
    }
}
