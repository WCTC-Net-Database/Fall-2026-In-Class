namespace Module8_2
{
    public class JsonWordRepository : IWordRepository
    {
        private readonly string _path;
        private readonly Random _random = new();
        private List<string>? _cached;

        public JsonWordRepository(string path = "Files/words.json")
        {
            _path = path;
        }

        public List<string> LoadWords()
        {
            if (_cached != null) return _cached;

            var words = JsonFileHelper.Load<List<string>>(_path) ?? new List<string>();
            _cached = words
                .Where(w => !string.IsNullOrWhiteSpace(w) && w.Length == 5)
                .Select(w => w.ToUpperInvariant())
                .Distinct()
                .ToList();
            return _cached;
        }

        public string PickRandom()
        {
            var words = LoadWords();
            if (words.Count == 0)
                throw new InvalidOperationException($"No valid 5-letter words found in {_path}");
            return words[_random.Next(words.Count)];
        }

        // Accept anything that LOOKS like a word without requiring a dictionary.
        // Rules: 5 alphabetic letters, at least one vowel, at least 3 distinct letters.
        // Rejects AAAAA, QQQQQ, BCDFG, PPPQQ. Accepts HELLO, PIZZA, AUDIO.
        // Swap this repo for a dictionary-backed one later if you want strict mode.
        private static readonly HashSet<char> Vowels = new() { 'A', 'E', 'I', 'O', 'U', 'Y' };

        public bool IsValidWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            string w = word.ToUpperInvariant();
            if (w.Length != 5) return false;
            if (!w.All(char.IsLetter)) return false;
            if (!w.Any(c => Vowels.Contains(c))) return false;
            if (w.Distinct().Count() < 3) return false;
            return true;
        }
    }
}
