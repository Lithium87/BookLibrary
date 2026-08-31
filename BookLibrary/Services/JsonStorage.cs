using System.Text.Json;
using BookLibrary.Factories;
using BookLibrary.Models;

namespace BookLibrary.Services
{
    internal class JsonStorage<T, TDto> : IStorage<T> where T : IEntity
    {
        private readonly string _filePath;
        private readonly IFactory<T, TDto> _factory;

        public JsonStorage(string filePath, IFactory<T, TDto> factory)
        {
            _filePath = filePath;
            _factory = factory;
        }

        public void Save(IEnumerable<T> items)
        {
            try
            {
                string? directory = Path.GetDirectoryName(_filePath);

                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }


                string json = JsonSerializer.Serialize(items, new JsonSerializerOptions
                {
                    WriteIndented = true,
                });

                File.WriteAllText(_filePath, json);
            }
            catch(Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new StorageException($"Failed to save to file '{_filePath}'.", ex);
            }
        }

        public IReadOnlyList<T> Load()
        {
            if(!File.Exists(_filePath))
            {
                return new List<T>();
            }
            

            try
            {
                string json = File.ReadAllText(_filePath);
                List<TDto> dtos = JsonSerializer.Deserialize<List<TDto>>(json) ?? new List<TDto>();
                return dtos.Select(dto => _factory.Reconstitute(dto)).ToList();
            }
            catch(JsonException ex)
            {
                throw new StorageException($"Failed to deserialize JSON from file '{_filePath}'.", ex);
            }
        }
    }
}
