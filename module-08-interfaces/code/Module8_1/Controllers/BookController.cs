namespace Module8_1
{
    public class BookController
    {
        private readonly IBookRepository _repo;
        private readonly ILogger _logger;

        public BookController(IBookRepository repo, ILogger logger, IConfiguration config)
        {
            _repo = repo;
            _logger = logger;
            
            // Example of using IConfiguration to get a value from appsettings.json
            string someSetting = config["SomeSettingKey"];
            _logger.Log($"Configuration setting SomeSettingKey: {someSetting}");
        
        }
    }
}