using System.Text.Json;

namespace Student_Book_Managment.DataHandlers
{
    static class JsonFIleStorage // one class having 2 generic async methods, that handle all the file work.
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions() { WriteIndented = true };

        public static bool Save<T>(T data, string path)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, Options);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, json);
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Couldn't save. {ex.Message}.");
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"You don't have permission to modify the file. {ex.Message}.");
                return false;
            }
        }

        public static T Load<T>(string path) where T : new() // T : new() means T must be a type with an public empty constructor.
        {
            if (!File.Exists(path)) return new T();

            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<T>(json, Options) ?? new T();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Couldn't load. {ex.Message}.");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"You don't have permission to access this file. {ex.Message}.");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"The text isn't a valid JSON. {ex.Message}.");
            }

            return new T();
        }
    }
}
