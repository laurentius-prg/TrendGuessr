namespace TrendGuessr.Shared.Models
{
    public sealed class Guess
    {
        public int Id { get; set; }
        public int TrendId { get; set; }
        public int UserGuessYear { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

