using NykantStatic.Models;
using NykantStatic.Storage;
using System.IO;
using System.Text.Json;

namespace NykantStatic.Services
{
    public class CategoryService
    {
        private readonly HttpClient _httpClient;

        public CategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            if (!CategoryStorage.IsEmpty()) { return CategoryStorage.GetCategories(); }

            // Læs JSON-filen fra en given URL
            var json = await _httpClient.GetStringAsync("/data/categories.json");

            // Deserialiser JSON-dataen til en liste af Category-objekter
            var document = JsonDocument.Parse(json);
            var rootElement = document.RootElement;

            // Ekstrakterer rækkerne fra JSON-dataen
            var rowsElement = rootElement.GetProperty("rows");
            var categories = JsonSerializer.Deserialize<List<Category>>(rowsElement.GetRawText());
            CategoryStorage.SetCategories(categories);

            return categories;
        }
    }
}
