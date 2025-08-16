using System.Text.Json.Serialization;

namespace PokemonMcpServer.Tools.Dtos
{
    public class PokeApiResponseBase<T>
    {
        [JsonPropertyName("results")]
        public T Results { get; set; } = default!;
    }
}