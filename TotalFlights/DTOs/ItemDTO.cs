namespace TotalFlights.DTOs
{
    public sealed record ItemDTO
    {
        public string SourceCode { get; set; }
        public string DestinationCode { get; set; }
    }
}
