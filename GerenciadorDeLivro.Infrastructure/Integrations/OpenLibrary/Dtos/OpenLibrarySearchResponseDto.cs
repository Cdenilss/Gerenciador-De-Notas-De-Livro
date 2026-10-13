using System.Text.Json.Serialization;

namespace GerenciadorDeLivro.Infrastructure.Integrations.OpenLibrary.Dtos;

public class OpenLibrarySearchResponseDto
{
    [JsonPropertyName("numFound")]
    public int NumFound { get; set; }
    [JsonPropertyName("docs")]
    public List<OpenLibraryBookDto> Docs { get; set; } = [];
}