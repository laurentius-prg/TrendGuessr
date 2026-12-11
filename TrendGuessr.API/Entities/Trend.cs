namespace TrendGuessr.API
{
    public sealed class Trend
    {
        public int Id { get; set; }
        public string Keyword { get; set; } = "";
        public int PeakYear { get; set; }
        public string ImageURL { get; set; } = "";
    }
}
