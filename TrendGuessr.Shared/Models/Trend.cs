namespace TrendGuessr.Shared.Models
{
    public class Trend
    {
        public int Id { get; set; }
        public string Keyword { get; set; } = "";
        public int PeakYear { get; set; }
        public string ImageURL { get; set; } = "";
        public Trend() { }
        public Trend(string keyword, int peakYear)
        {
            Keyword = keyword;
            PeakYear = peakYear;
            ImageURL = "";
        }
        public Trend(string keyword, int peakYear, string imageURL) : this(keyword, peakYear)
        {
            ImageURL = imageURL;
        }

        public override string ToString()
        {
            return string.Format(Keyword + " " + PeakYear);
        }
    }
}

