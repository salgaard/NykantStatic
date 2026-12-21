using NykantStatic.Models;
using NykantStatic.Pages;
using System.IO;
using NykantStatic.Storage;
using System.Text.Json;

namespace NykantStatic.Services
{
    public class ProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Models.Product>> GetProductsAsync()
        {
            if (!ProductStorage.IsEmpty()) { return ProductStorage.GetProducts(); }

            // Læs JSON-filen fra en given URL
            var json = await _httpClient.GetStringAsync("/data/products.json");

            // Deserialiser JSON-dataen til en liste af Category-objekter
            var document = JsonDocument.Parse(json);
            var rootElement = document.RootElement;

            // Ekstrakterer rækkerne fra JSON-dataen
            var rowsElement = rootElement.GetProperty("rows");
            var products = JsonSerializer.Deserialize<List<Models.Product>>(rowsElement.GetRawText());
            ProductStorage.SetProducts(products);

            return products;
        }
    }
}
