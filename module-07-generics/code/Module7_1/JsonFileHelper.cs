using System.Text.Json;

namespace Module7_1
{
    // =============================================================================
    // SOLID callout — why this class exists
    //
    // Single Responsibility Principle:
    //   This class knows how to turn an object into a JSON file and back.
    //   That is its ONE reason to change. It knows nothing about Book, Library,
    //   or any domain type.
    //
    // Open/Closed Principle:
    //   The methods are generic over <T>. Saving Pets, Players, Bicycles, or
    //   CoffeeOrders works without modifying one line here. Open to new types,
    //   closed to modification.
    //
    // Why no try/catch here:
    //   Deciding what "failure" means is a DOMAIN decision — should it return an
    //   empty list? Log a message? Prompt the user to retry? The helper has no
    //   opinion. It propagates exceptions so each caller can apply its own
    //   policy. That is also SRP: error strategy and JSON I/O are separate
    //   responsibilities.
    // =============================================================================

    public static class DataSaver
    {
        
    }
    public static class JsonFileHelper
    {
        private static readonly JsonSerializerOptions Options =
            new(JsonSerializerDefaults.Web) { WriteIndented = true };

        public static void Save<T>(T data, string path)
        {
            string json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(path, json);
        }

        public static T? Load<T>(string path)
        {
            if (!File.Exists(path))
            {
                return default;
            }

            string json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(json, Options);
        }
    }
}
