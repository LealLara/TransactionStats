using TransacoesApi.Donain.Entities;

namespace TransacoesApi.Donain.Interfaces
{
    public interface ITransactionRepository
    {
        void Adicionar(TransactionModel transacao);
        StatsModel ObterTransacoes();
    }
}