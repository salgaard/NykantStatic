using NykantStatic.Models;
using NykantStatic.Storage;
using System.IO;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace NykantStatic.Services
{
    public class ColorService
    {
        private readonly HttpClient _httpClient;

        public ColorService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Color>> GetColorsAsync()
        {
            if (!ColorStorage.IsEmpty()) { return ColorStorage.GetColors(); }

            // Læs JSON-filen fra en given URL
            var json = await _httpClient.GetStringAsync("/data/colors.json");

            // Deserialiser JSON-dataen til en liste af Category-objekter
            var document = JsonDocument.Parse(json);
            var rootElement = document.RootElement;

            // Ekstrakterer rækkerne fra JSON-dataen
            var rowsElement = rootElement.GetProperty("rows");
            var colors = JsonSerializer.Deserialize<List<Color>>(rowsElement.GetRawText());
            ColorStorage.SetColors(colors);

            return colors;
        }
    }
}
