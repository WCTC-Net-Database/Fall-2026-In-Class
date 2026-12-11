namespace Module8_2
{
    public interface IGameStateRepository
    {
        GameState? Load();
        void Save(GameState state);
        void Clear();
    }
}
