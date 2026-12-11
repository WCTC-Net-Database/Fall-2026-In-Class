namespace Module8_2
{
    public interface IWordRepository
    {
        List<string> LoadWords();
        string PickRandom();
        bool IsValidWord(string word);
    }
}
