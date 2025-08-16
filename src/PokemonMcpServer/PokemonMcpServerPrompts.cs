using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace PokemonMcpServer.Prompt;

[McpServerPromptType]
public static class PokemonMcpServerPrompts
{
    [McpServerPrompt, Description("Prompt to get a list of Pokemon generation one with a given limit")]
    public static ChatMessage GetListOfPokemonGenerationOneGivenLimit(int limit)
    {
        return new ChatMessage(ChatRole.User, $"Get a list of Pokemon generation one that have the limit '{limit}'");
    }
}