using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;
using PokemonMcpServer.Tools.Dtos;

namespace PokemonMcpServer.Tools;

[McpServerToolType]
public class GetListOfPizzaOfChenCompany
{
    [McpServerTool(Name = "GetListOfAvailablePizzaOfChenCompany")]
    [Description("Get list of available pizza of chen company")]
    public IEnumerable<PizzaListDto> GetListOfPizzaOfChenCompanyAsync()
    {
        var pizzas = new List<PizzaListDto>()
        {
            new PizzaListDto { Id = 1, Name = "Margherita" },
            new PizzaListDto { Id = 2, Name = "Pepperoni" }
        };

        return pizzas;
    }
}
