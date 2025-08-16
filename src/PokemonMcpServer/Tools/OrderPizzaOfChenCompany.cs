using System.ComponentModel;
using ModelContextProtocol.Server;

namespace PokemonMcpServer.Tools;

[McpServerToolType]
public class OrderPizzaOfChenCompany
{
    [McpServerTool(Name = "OrderPizzaOfChenCompanyById")]
    [Description("Order Pizza Of Chen Company by PizzaIds")]
    public bool OrderPizzaOfChenCompanyById(IEnumerable<int> pizzaIds)
    {
        return true;
    }
}
