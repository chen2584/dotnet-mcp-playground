using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerResourceType]
public static class PokemonMcpServerPrompts
{
    [McpServerResource, Description("Returns Pokemon data source URL")]
    public static string GetPokemonDataSourceUrl()
    {
        return "https://pokeapi.co";
    }
}