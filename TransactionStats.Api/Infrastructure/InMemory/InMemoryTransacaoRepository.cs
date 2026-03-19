using System.Collections.Concurrent;
using TransacoesApi.Donain.Entities;
using TransacoesApi.Donain.Interfaces;
using TransactionStats.Api.Extensions;

namespace TransacoesApi.Infrastructure.InMemory
{
    public class InMemoryTransacaoRepository : ITransactionRepository
    {
        private readonly ConcurrentQueue<TransactionModel> _transacoes = new();

        public void Adicionar(TransactionModel transacao)
            => _transacoes.Enqueue(transacao);

        public StatsModel ObterTransacoes()
        {
            DateTimeOffset agora = DateTimeOffset.UtcNow;
            DateTimeOffset limite = agora.AddSeconds(-60);

            List<TransactionModel> ultimas = _transacoes
                .Where(t => t.DataHora >= limite)
                .ToList();

            if (!ultimas.Any())
                return new();
             
            return new()
            {
                TotalTransacoes = ultimas.Count,
                Saldo = ultimas.Sum(t => t.Valor).RoundMoney(),
                AporteMedio = ultimas.Average(t => t.Valor).RoundMoney(),
                AporteMinimo = ultimas.Min(t => t.Valor).RoundMoney(),
                AporteMaximo = ultimas.Max(t => t.Valor).RoundMoney()
            };
        }
    }
}