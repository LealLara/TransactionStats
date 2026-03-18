using TransacoesApi.Donain.Entities;

namespace TransactionStats.Api.Dto
{
    public class TransactionDTO
    {
        public decimal Valor { get; set; } = 0;

        public TransactionModel ToModel()
        {
            return new ()
            {
                Valor = this.Valor,
                DataHora = DateTimeOffset.UtcNow
            };
        }
    }
}
