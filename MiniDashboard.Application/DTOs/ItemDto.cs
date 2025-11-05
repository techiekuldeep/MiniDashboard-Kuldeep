namespace MiniDashboard.Application.DTOs
{
    // Used for requests (commands) and responses (queries)
    public record ItemDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
    }
}
