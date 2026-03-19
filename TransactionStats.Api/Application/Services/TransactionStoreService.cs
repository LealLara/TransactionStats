using System.Collections.Concurrent;
using TransacoesApi.Donain.Entities;
using TransacoesApi.Donain.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TransacoesApi.Application.Services
{
    public class TransactionStoreService : ITransactionStoreService
    {
        private readonly ITransactionRepository _transacoes;
        private readonly ILogger<TransactionStoreService> _logger;
        public TransactionStoreService(ILogger<TransactionStoreService> logger, ITransactionRepository transacoes)
        {
            _logger = logger;
            _transacoes = transacoes;
        }

        public void Adicionar(TransactionModel data)
        {
            if (data == null) throw new Exception("Requisição inválida!");

            if (data.Valor <= 0) throw new Exception("Requisição inválida!");

            data.DataHora = data.DataHora.ToUniversalTime();

            _transacoes.Adicionar(data);

            _logger.LogInformation($"Transação adicionada: {data.Valor}");
        }

        public StatsModel ObterTransacoes()
        {
            return _transacoes.ObterTransacoes();
        }
    }
}