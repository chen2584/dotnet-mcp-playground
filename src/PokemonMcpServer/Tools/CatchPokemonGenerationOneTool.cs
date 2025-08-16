using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;
using PokemonMcpServer.Tools.Dtos;

[McpServerToolType]
public class CatchPokemonGenerationOneTool
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CatchPokemonGenerationOneTool(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [McpServerTool(Name = "CatchPokemon")]
    [Description("Catch pokemon by id, It can be success or failure.")]
    public async Task<CatchPokemonResponse> CatchPokemonAsync(int pokemonId)
    {
        var httpClient = _httpClientFactory.CreateClient();
        var response = await httpClient.GetFromJsonAsync<PokeListResponse>("https://pokeapi.co/api/v2/pokemon?limit=151");
        var pokemons = response!.Results.Select((item, index) => new PokemonListDto
        {
            Id = index + 1,
            Name = item.Name
        }) ?? [];

        var pokemon = pokemons.FirstOrDefault(p => p.Id == pokemonId);
        if (pokemon == null)
        {
            return new CatchPokemonResponse
            {
                IsCatchSuccess = false,
                ErrorMessage = $"Pokemon with id {pokemonId} not found."
            };
        }

        // Simulate a catch success or failure
        var isCatchSuccess = new Random().Next(0, 2) == 0;

        return new CatchPokemonResponse
        {
            IsCatchSuccess = isCatchSuccess,
            Message = isCatchSuccess ? $"Successfully caught {pokemon.Name}!" : $"Failed to catch {pokemon.Name}.",
        };
    }
}
