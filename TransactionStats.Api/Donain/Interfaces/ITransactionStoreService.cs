using TransacoesApi.Donain.Entities;

namespace TransacoesApi.Donain.Interfaces
{
    public interface ITransactionStoreService
    {
        /// <summary>
        /// Adiciona uma nova transação à fila de processamento.
        /// </summary>
        void Adicionar(TransactionModel transacao);
        /// <summary>
        /// Obtém estatísticas das transações realizadas nos últimos 60 segundos,
        /// incluindo total de transações, saldo, média, valor mínimo e máximo.
        /// </summary>
        StatsModel ObterTransacoes();
        /// <summary>
        /// Remove todas as transações armazenadas na fila.
        /// </summary>
        void Limpar();
    }
}