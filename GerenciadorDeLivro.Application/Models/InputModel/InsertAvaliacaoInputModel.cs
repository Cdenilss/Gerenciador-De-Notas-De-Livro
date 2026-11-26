using System.Text.Json.Serialization;
using GerenciadorDeLivro.Application.Models.InputModel.Converters;

namespace GerenciadorDeLivro.Application.Models.InputModel;

public class InsertAvaliacaoInputModel
{
    public decimal Nota { get; set; }
    public string? Descricao { get; set; }
    [JsonConverter(typeof(FlexibleDateTimeConverter))]
    public DateTime DataInicioLeitura { get; set; }
    [JsonConverter(typeof(FlexibleDateTimeConverter))]
    public DateTime DataFimLeitura { get; set; }
}
