namespace TransactionStats.Api.Extensions
{
    public static class DecimalExtensions
    {
        public static decimal RoundMoney(this decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);
    }
}