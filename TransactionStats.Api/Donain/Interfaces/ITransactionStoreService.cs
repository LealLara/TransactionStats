using TransacoesApi.Donain.Entities;

namespace TransacoesApi.Donain.Interfaces
{
    public interface ITransactionStoreService
    {
        void Adicionar(TransactionModel transacao);
        StatsModel ObterTransacoes();
    }
}