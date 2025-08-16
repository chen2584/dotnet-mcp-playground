using System.Text.Json.Serialization;

namespace PokemonMcpServer.Tools.Dtos
{
    public class PokeListResponse : PokeApiResponseBase<IEnumerable<PokeListDetail>>
    {

    }

    public class PokeListDetail
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;
        [JsonPropertyName("url")]
        public string Url { get; set; } = null!;
    }
}