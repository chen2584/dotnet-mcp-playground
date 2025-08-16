using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;
using PokemonMcpServer.Tools.Dtos;

namespace PokemonMcpServer.Tools;

[McpServerToolType]
public class GetListOfPokemonGenerationOneTool
{
    private readonly IHttpClientFactory _httpClientFactory;

    public GetListOfPokemonGenerationOneTool(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [McpServerTool(Name = "GetListOfPokemonGenerationOne")]
    [Description("Gets a list of pokemon generation one. Limit is 151 by default.")]
    public async Task<IEnumerable<PokemonListDto>> GetListOfPokemonGenerationOneAsync(int limit = 151)
    {
        var httpClient = _httpClientFactory.CreateClient();
        var response = await httpClient.GetFromJsonAsync<PokeListResponse>($"https://pokeapi.co/api/v2/pokemon?limit={limit}");

        return response!.Results.Select((item, index) => new PokemonListDto
        {
            Id = index + 1,
            Name = item.Name
        }) ?? [];
    }
}
