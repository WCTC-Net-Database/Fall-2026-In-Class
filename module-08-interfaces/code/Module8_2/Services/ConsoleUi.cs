namespace Module8_2
{
    public class ConsoleUi
    {
        private static readonly string[] KeyboardRows =
        {
            "QWERTYUIOP",
            "ASDFGHJKL",
            "ZXCVBNM"
        };

        private readonly WordleGame _game;
        private readonly IGameStateRepository _saves;

        public ConsoleUi(WordleGame game, IGameStateRepository saves)
        {
            _game = game;
            _saves = saves;
        }

        public void Run()
        {
            bool playAgain = true;
            while (playAgain)
            {
                GameState state = ResumeOrStartPrompt();
                RunGameLoop(state);
                playAgain = AskPlayAgain();
                if (playAgain) _saves.Clear();
            }

            Console.WriteLine();
            Console.WriteLine("Thanks for playing!");
        }

        // --- Game flow ---

        private GameState ResumeOrStartPrompt()
        {
            var saved = _game.LoadSaved();
            if (saved != null && !saved.IsComplete)
            {
                Console.WriteLine();
                Console.WriteLine($"Found a saved game ({saved.Guesses.Count}/{saved.MaxAttempts} guesses used).");
                Console.Write("Resume it? (Y/n): ");
                string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (answer != "n") return saved;
            }
            return _game.StartNew();
        }

        private void RunGameLoop(GameState state)
        {
            while (!state.IsComplete)
            {
                DrawScreen(state);
                Console.WriteLine();
                Console.Write($"Attempt {state.Guesses.Count + 1}/{state.MaxAttempts} — enter 5-letter word: ");
                string input = Console.ReadLine() ?? "";

                try
                {
                    _game.SubmitGuess(state, input);
                }
                catch (ArgumentException ex)
                {
                    WriteColorLine($"  {ex.Message}", ConsoleColor.Red);
                    Console.WriteLine("  (press Enter to continue)");
                    Console.ReadLine();
                }
            }

            DrawScreen(state);
            Console.WriteLine();
            if (state.IsWon)
                WriteColorLine($"  You got it in {state.Guesses.Count}! The word was {state.TargetWord}.", ConsoleColor.Green);
            else
                WriteColorLine($"  Out of guesses. The word was {state.TargetWord}.", ConsoleColor.Red);
        }

        private bool AskPlayAgain()
        {
            Console.WriteLine();
            Console.Write("Play again? (y/N): ");
            string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
            return answer == "y";
        }

        // --- Rendering ---

        private void DrawScreen(GameState state)
        {
            Console.Clear();
            WriteColorLine("  === WORDLE ===", ConsoleColor.Cyan);
            Console.WriteLine();
            RenderLegend();
            Console.WriteLine();

            for (int i = 0; i < state.MaxAttempts; i++)
            {
                Console.Write("  ");
                if (i < state.Guesses.Count)
                    RenderGuess(state.Guesses[i]);
                else
                    RenderEmptyRow();
                Console.WriteLine();
            }

            Console.WriteLine();
            RenderKeyboard(state);
        }

        private void RenderLegend()
        {
            Console.Write("  ");
            RenderTile('A', LetterResult.Correct);
            Console.Write(" right spot   ");
            RenderTile('A', LetterResult.Present);
            Console.Write(" wrong spot   ");
            RenderTile('A', LetterResult.Absent);
            Console.Write(" not in word");
            Console.WriteLine();
        }

        private void RenderGuess(Guess guess)
        {
            for (int i = 0; i < guess.Word.Length; i++)
            {
                RenderTile(guess.Word[i], guess.Results[i]);
                Console.Write(' ');
            }
        }

        private void RenderEmptyRow()
        {
            for (int i = 0; i < 5; i++)
            {
                WithColor(ConsoleColor.Black, ConsoleColor.DarkGray, () => Console.Write(" _ "));
                Console.Write(' ');
            }
        }

        private void RenderTile(char letter, LetterResult result)
        {
            (ConsoleColor fg, ConsoleColor bg) = result switch
            {
                LetterResult.Correct => (ConsoleColor.Black, ConsoleColor.Green),
                LetterResult.Present => (ConsoleColor.Black, ConsoleColor.DarkYellow),
                _                    => (ConsoleColor.White, ConsoleColor.DarkGray)
            };
            WithColor(fg, bg, () => Console.Write($" {letter} "));
        }

        private void RenderKeyboard(GameState state)
        {
            var status = new Dictionary<char, LetterResult>();
            foreach (var g in state.Guesses)
            {
                for (int i = 0; i < g.Word.Length; i++)
                {
                    char c = g.Word[i];
                    var r = g.Results[i];
                    if (!status.TryGetValue(c, out var existing) || r > existing)
                        status[c] = r;
                }
            }

            int maxLen = KeyboardRows.Max(r => r.Length);
            foreach (var row in KeyboardRows)
            {
                int pad = (maxLen - row.Length);
                Console.Write(new string(' ', 2 + pad));
                foreach (char c in row)
                {
                    if (status.TryGetValue(c, out var r))
                        RenderTile(c, r);
                    else
                        WithColor(ConsoleColor.White, ConsoleColor.Black, () => Console.Write($" {c} "));
                    Console.Write(' ');
                }
                Console.WriteLine();
            }
        }

        // --- Color helpers ---

        private static void WithColor(ConsoleColor fg, ConsoleColor bg, Action write)
        {
            var oldFg = Console.ForegroundColor;
            var oldBg = Console.BackgroundColor;
            Console.ForegroundColor = fg;
            Console.BackgroundColor = bg;
            try { write(); }
            finally
            {
                Console.ForegroundColor = oldFg;
                Console.BackgroundColor = oldBg;
            }
        }

        private static void WriteColorLine(string text, ConsoleColor fg)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = fg;
            Console.WriteLine(text);
            Console.ForegroundColor = old;
        }
    }
}
