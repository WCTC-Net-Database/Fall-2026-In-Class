using System.Text.Json;

// Optional options for how the JSON is written and parsed
// Using JsonSerialierDefaults.Web sets two options:
// 1. Will make the JSON keys camelCase
// 2. Will use case-insensitive comparison for property names during deserialization
// WriteIndented allows for pretty-print JSON text
JsonSerializerOptions options = new(JsonSerializerDefaults.Web)
{
    WriteIndented = true
};

PetDemo();

void JsonDemo()
{
    Pet myPet = new()
    {
        Name = "Lukas",
        Age = 4
    };

    List<Pet> pets = new()
    {
        myPet,
        new()
        {
            Name = "Casper",
            Age = 2
        }
    };

    string json = JsonSerializer.Serialize(pets, options);

// Default location: /bin/Debug/net9.0
// File location is based on where the .exe is created
    File.WriteAllText("pets.json", json);

// Read the JSON file into a string
    string json_input = File.ReadAllText("pets.json");

    Console.WriteLine(json_input);

// Parse the JSON string into a List<Pet> object
// If the string is null, the use an empty List
// You can either use: new List<Pet>();
// Or you can: use [];
// Include the options so that we deserialize with case-insensitive comparison
    pets = JsonSerializer.Deserialize<List<Pet>>(json_input, options) ?? [];

    Console.WriteLine(string.Join("\n", pets));
}

void PetDemo()
{
    // When we start the app, load the file
    List<Pet> pets = LoadPets();

    do
    {
        Console.Write("""
                      1. List Pets
                      2. Add Pet
                      3. Remove Pet
                      4. Save Pets
                      5. Exit
                      Choice: 
                      """);
        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
        {
            ListPets(pets);
        }
        else if (choice == "2")
        {
            Pet pet = new Pet();

            Console.Write("Pet name: ");
            string name = Console.ReadLine() ?? "";
            
            // Do not move forward with a blank name
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be blank.");
                Console.Write("Pet name: ");
                name = Console.ReadLine() ?? "";
            }

            pet.Name = name;

            Console.Write("Pet age: ");
            int age;
            
            // Do not move forward if I can't parse age as int
            while (!int.TryParse(Console.ReadLine() ?? "", out age))
            {
                Console.WriteLine("Input must be numeric.");
                Console.Write("Pet age: ");
            }

            pet.Age = age;
            
            // We have a Pet object with data
            // We can add it to the List
            pets.Add(pet);
        }
        else if (choice == "3")
        {
            // Do not move forward with an empty List
            if (pets.Count == 0)
            {
                Console.WriteLine("No pets available.");
                continue; // moves to the next iteration, skipping the current
            }
            
            // List the Pet objects and ask which one to remove (number)
            ListPets(pets);
            Console.Write("Enter pet # to remove: ");
            int index;

            while (!int.TryParse(Console.ReadLine() ?? "", out index)
                   || (index < 0 || index > pets.Count))
            {
                Console.WriteLine("Invalid choice.");
                Console.Write("Enter pet # to remove: ");
            }
            
            // Remove a pet using an index (input - 1)
            pets.RemoveAt(--index);
        }
        else if (choice == "4")
        {
            SavePets(pets);
            Console.WriteLine("Pets saved successfully.");
        }
        else if (choice == "5")
        {
            break;
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }

        Console.WriteLine("\n");
    } while (true);

    Console.WriteLine("Closing application...");
}

// To list all pet objects
void ListPets(List<Pet> pets)
{
    for (int i = 0; i < pets.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {pets[i]}");
    }
}

// Transform the List to a JSON string and write it to a file
void SavePets(List<Pet> pets)
{
    string json = JsonSerializer.Serialize(pets, options);
    
    File.WriteAllText("pets.json", json);
}

// Load the JSON and parse into and return a List<Pet>
List<Pet> LoadPets()
{
    string file = "pets.json";
    
    // Do not connect to a file that does't exist
    if (!File.Exists(file))
        return [];

    try
    {
        // Try to read file into a string
        string json = File.ReadAllText(file);

        // Do not try to parse the file if it has no data
        if (string.IsNullOrWhiteSpace(json))
            return [];

        return JsonSerializer.Deserialize<List<Pet>>(json, options) ?? [];
    }
    catch (JsonException)
    {
        Console.WriteLine("Could not parse file: contains invalid JSON.");
        return [];
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        Console.WriteLine($"Error connecting to file: {ex.Message}");
        return [];
    }
}

class Pet
{
    public string Name { get; set; }
    public int Age { get; set; }

    public override string ToString()
    {
        return $"{Name}, age {Age}";
    }
}