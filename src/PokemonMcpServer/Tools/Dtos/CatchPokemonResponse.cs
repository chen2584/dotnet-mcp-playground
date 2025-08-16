namespace PokemonMcpServer.Tools.Dtos
{
    public class CatchPokemonResponse
    {
        public bool IsCatchSuccess { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
    }
}