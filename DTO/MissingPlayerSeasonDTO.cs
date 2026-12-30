namespace TableTennisHistoric.DTO
{
    public class MissingPlayerSeasonDTO
    {
        public int PlayerId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int SeasonId { get; set; }
        public string SeasonName { get; set; } = string.Empty;
        public DateOnly FirstMatchDate { get; set; }
    }
}
