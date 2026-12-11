using WeCantSpell.Hunspell;

namespace Module8_2
{
    // Same IWordRepository contract as JsonWordRepository, but IsValidWord
    // is backed by a real Hunspell dictionary (the same engine LibreOffice
    // and Firefox use). Swap this in for JsonWordRepository in Program.cs
    // to show interface injection in action with a NuGet package.
    //
    // Target words are still picked from the small JSON pool so the game
    // stays winnable — a 50k-word pool would be nearly impossible.
    public class DictionaryWordRepository : IWordRepository
    {
        private readonly IWordRepository _targetPool;
        private readonly WordList _dictionary;

        public DictionaryWordRepository(
            IWordRepository targetPool,
            string affPath = "Files/en_US.aff",
            string dicPath = "Files/en_US.dic")
        {
            _targetPool = targetPool;
            _dictionary = WordList.CreateFromFiles(dicPath, affPath);
        }

        public List<string> LoadWords() => _targetPool.LoadWords();

        public string PickRandom() => _targetPool.PickRandom();

        public bool IsValidWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            if (word.Length != 5) return false;
            if (!word.All(char.IsLetter)) return false;
            return _dictionary.Check(word.ToLowerInvariant());
        }
    }
}
