using System.Text.Json.Serialization;

namespace MCP.Server.Api.Dtos
{
    public class DocumentoDto
    {
        [JsonPropertyName("content")]
        public string Content { get; set; }

        [JsonPropertyName("metadata_storage_path")]
        public string StoragePath { get; set; }

        [JsonPropertyName("@search.score")]
        public float Score { get; set; }
    }
}
