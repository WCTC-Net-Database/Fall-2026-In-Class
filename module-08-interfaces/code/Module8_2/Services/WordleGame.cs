namespace Module8_2
{
    public class WordleGame
    {
        private readonly IWordRepository _words;
        private readonly IGameStateRepository _saves;

        public WordleGame(IWordRepository words, IGameStateRepository saves)
        {
            _words = words;
            _saves = saves;
        }

        public GameState StartNew(int maxAttempts = 6)
        {
            var state = new GameState
            {
                TargetWord = _words.PickRandom(),
                MaxAttempts = maxAttempts
            };
            _saves.Save(state);
            return state;
        }

        public GameState? LoadSaved() => _saves.Load();

        public GameState ResumeOrStart(int maxAttempts = 6)
        {
            var saved = _saves.Load();
            if (saved != null && !saved.IsComplete) return saved;
            return StartNew(maxAttempts);
        }

        public Guess SubmitGuess(GameState state, string rawGuess)
        {
            if (state.IsComplete)
                throw new InvalidOperationException("Game is already complete.");

            string guess = (rawGuess ?? "").Trim().ToUpperInvariant();

            if (guess.Length != 5)
                throw new ArgumentException("Guess must be exactly 5 letters.");
            if (!guess.All(char.IsLetter))
                throw new ArgumentException("Guess must contain only letters.");
            if (!_words.IsValidWord(guess))
                throw new ArgumentException($"'{guess}' isn't a valid word.");

            var scored = Score(guess, state.TargetWord);
            state.Guesses.Add(scored);

            if (guess == state.TargetWord)
            {
                state.IsWon = true;
                state.IsComplete = true;
            }
            else if (state.Guesses.Count >= state.MaxAttempts)
            {
                state.IsComplete = true;
            }

            _saves.Save(state);
            return scored;
        }

        // Two-pass scoring handles duplicate letters correctly.
        // Pass 1: mark greens, consume those target letters.
        // Pass 2: remaining guess letters claim yellows from leftover target letters.
        public static Guess Score(string guess, string target)
        {
            var results = new LetterResult[5];
            var available = target.ToCharArray().ToList();

            for (int i = 0; i < 5; i++)
            {
                if (guess[i] == target[i])
                {
                    results[i] = LetterResult.Correct;
                    available[i] = '_'; // consumed
                }
            }

            for (int i = 0; i < 5; i++)
            {
                if (results[i] == LetterResult.Correct) continue;

                int idx = available.IndexOf(guess[i]);
                if (idx >= 0)
                {
                    results[i] = LetterResult.Present;
                    available[idx] = '_';
                }
                else
                {
                    results[i] = LetterResult.Absent;
                }
            }

            return new Guess
            {
                Word = guess,
                Results = results.ToList()
            };
        }
    }
}
