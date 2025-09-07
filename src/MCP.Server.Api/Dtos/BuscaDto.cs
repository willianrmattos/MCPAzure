using System.Text.Json.Serialization;

namespace MCP.Server.Api.Dtos
{
    public class BuscaDto
    {
        [JsonPropertyName("value")]
        public List<DocumentoDto> Value { get; set; } = new();
    }
}
