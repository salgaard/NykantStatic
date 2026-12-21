using NykantStatic.Models;
using NykantStatic.Pages;
using NykantStatic.Storage;
using System.IO;
using System.Text.Json;

namespace NykantStatic.Services
{
    public class ProductLengthService
    {
        private readonly HttpClient _httpClient;

        public ProductLengthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Models.ProductLength>> GetProductLengthsAsync()
        {
            if (!ProductLengthStorage.IsEmpty()) { return ProductLengthStorage.GetProductLengths(); }

            // Læs JSON-filen fra en given URL
            var json = await _httpClient.GetStringAsync("/data/lengths.json");

            // Deserialiser JSON-dataen til en liste af Category-objekter
            var document = JsonDocument.Parse(json);
            var rootElement = document.RootElement;

            // Ekstrakterer rækkerne fra JSON-dataen
            var rowsElement = rootElement.GetProperty("rows");
            var productLengths = JsonSerializer.Deserialize<List<Models.ProductLength>>(rowsElement.GetRawText());
            ProductLengthStorage.SetProductLengths(productLengths);

            return productLengths;
        }
    }
}
