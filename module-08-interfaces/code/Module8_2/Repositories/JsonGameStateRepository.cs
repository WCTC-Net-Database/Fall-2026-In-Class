namespace Module8_2
{
    public class JsonGameStateRepository : IGameStateRepository
    {
        private readonly string _path;

        public JsonGameStateRepository(string path = "Files/savegame.json")
        {
            _path = path;
        }

        public GameState? Load() => JsonFileHelper.Load<GameState>(_path);

        public void Save(GameState state) => JsonFileHelper.Save(state, _path);

        public void Clear()
        {
            if (File.Exists(_path)) File.Delete(_path);
        }
    }
}
