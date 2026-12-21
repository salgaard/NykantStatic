using NykantStatic.Models;
using NykantStatic.Storage;
using System.IO;
using System.Text.Json;

namespace NykantStatic.Services
{
    public class ImageService
    {
        private readonly HttpClient _httpClient;

        public ImageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Image>> GetImagesAsync()
        {
            if (!ImageStorage.IsEmpty()) { return ImageStorage.GetImages(); }

            // Læs JSON-filen fra en given URL
            var json = await _httpClient.GetStringAsync("/data/images.json");

            // Deserialiser JSON-dataen til en liste af Category-objekter
            var document = JsonDocument.Parse(json);
            var rootElement = document.RootElement;

            // Ekstrakterer rækkerne fra JSON-dataen
            var rowsElement = rootElement.GetProperty("rows");
            var images = JsonSerializer.Deserialize<List<Image>>(rowsElement.GetRawText());
            ImageStorage.SetImages(images);

            return images;
        }
    }
}
