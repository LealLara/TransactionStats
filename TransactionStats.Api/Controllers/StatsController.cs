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

        [HttpGet]
        public IActionResult Get()
        {
            StatsModel estatistica = _service.ObterTransacoes();
            return Ok(estatistica);
        }
    }
}
