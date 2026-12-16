namespace games_api.Models
{
    public class Games
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Console { get; set; } = string.Empty;
        public int TimesPlayed { get; set; }
        public bool PlayedToday { get; set; }
    }
}