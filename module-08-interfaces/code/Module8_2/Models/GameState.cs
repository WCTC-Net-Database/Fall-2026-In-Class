namespace Module8_2
{
    public class GameState
    {
        public string TargetWord { get; set; } = "";
        public List<Guess> Guesses { get; set; } = new();
        public int MaxAttempts { get; set; } = 6;
        public bool IsComplete { get; set; }
        public bool IsWon { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;

        public int AttemptsRemaining => MaxAttempts - Guesses.Count;
    }
}
