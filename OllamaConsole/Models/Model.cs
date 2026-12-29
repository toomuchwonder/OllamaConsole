namespace OllamaConsole.Models
{
    public class OllamaModel
    {
        public required string Model { get; set; }
        public required string Name { get; set; }
        public required DateTimeOffset ModifiedDate { get; set; }
        public long Size { get; set; }
        public required string ParameterSize { get; set; }
        public required string QuantizationLevel { get; set; }
    }
}
