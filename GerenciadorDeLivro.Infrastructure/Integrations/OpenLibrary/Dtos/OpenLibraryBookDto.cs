
using System.Text.Json.Serialization;

namespace GerenciadorDeLivro.Infrastructure.Integrations.OpenLibrary.Dtos;

public class OpenLibraryBookDto
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("author_name")]
    public List<string>? AuthorName { get; set; }
    
    [JsonPropertyName("publisher")]
    public List<string>? Publisher  { get; set; }

    [JsonPropertyName("first_publish_year")]
    public int? FirstPublishYear { get; set; }

    [JsonPropertyName("isbn")]
    public List<string>? Isbn { get; set; }

    [JsonPropertyName("cover_i")]
    public int? CoverI { get; set; }
    
    
}