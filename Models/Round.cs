namespace GolfTracker.Models
{
    public class Round
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int Score { get; set; }
        public int Par { get; set; }
        public int Putts { get; set; }
        public int Fairways { get; set; }
        public int FairwaysTotal { get; set; }
        public string Notes { get; set; } = string.Empty;
        public int ScoreToPar => Score - Par;
    }
}