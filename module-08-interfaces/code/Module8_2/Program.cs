namespace Module8_2
{
    public class Program
    {
        static void Main()
        {
            // --- Composition root ---
            // Wire concrete implementations to their interfaces here,
            // then hand everything off to the UI. Nothing else in this
            // app knows which repos it's actually using.

            IWordRepository words = new JsonWordRepository("Files/words.json");

            // SWAP: wrap the JSON repo with a Hunspell-backed one so only
            // real English words are accepted as guesses. Same interface,
            // different implementation — the composition root is the one
            // place that changes. (Package: WeCantSpell.Hunspell)
            // words = new DictionaryWordRepository(words);

            IGameStateRepository saves = new JsonGameStateRepository("Files/savegame.json");

            var game = new WordleGame(words, saves);
            var ui = new ConsoleUi(game, saves);

            ui.Run();
        }
    }
}
