using System.Collections.Concurrent;
using TransacoesApi.Donain.Entities;
using TransacoesApi.Donain.Interfaces;

namespace TransacoesApi.Infrastructure.InMemory
{
    public class InMemoryTransacaoRepository : ITransactionRepository
    {
        private readonly ConcurrentQueue<TransactionModel> _transacoes = new();

        public void Adicionar(TransactionModel transacao)
            => _transacoes.Enqueue(transacao);
    }
}