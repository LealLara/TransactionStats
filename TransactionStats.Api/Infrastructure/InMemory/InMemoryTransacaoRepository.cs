using System.Collections.Concurrent;
using TransacoesApi.Donain.Entities;
using TransacoesApi.Donain.Interfaces;
using TransactionStats.Api.Extensions;

namespace TransacoesApi.Infrastructure.InMemory
{
    public class InMemoryTransacaoRepository : ITransactionRepository
    {
        private readonly ConcurrentQueue<TransactionModel> _transacoes = new();

        /// <summary>
        /// Adiciona uma nova transação à fila de processamento.
        /// </summary>
        public void Adicionar(TransactionModel transacao)
            => _transacoes.Enqueue(transacao);

        /// <summary>
        /// Obtém estatísticas das transações realizadas nos últimos 60 segundos,
        /// incluindo total de transações, saldo, média, valor mínimo e máximo.
        /// </summary>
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


        /// <summary>
        /// Remove todas as transações armazenadas na fila.
        /// </summary>
        public void Limpar()
        {
            _transacoes.Clear();
        }
    }
}