using System.Text.Json.Serialization;

namespace TransacoesApi.Donain.Entities
{
    public class EstatisticaModel
    {
        [JsonPropertyName("count")]
        public long TotalTransacoes { get; set; }

        [JsonPropertyName("sum")]
        public decimal Saldo { get; set; }

        [JsonPropertyName("avg")]
        public decimal AporteMedio { get; set; }

        [JsonPropertyName("min")]
        public decimal AporteMinimo { get; set; }
        [JsonPropertyName("max")]
        public decimal AporteMaximo { get; set; }
    }
}