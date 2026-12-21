using System.Collections.Generic;

namespace NykantStatic.Models.ViewModels
{
    public class DataVM
    {
        public List<Image> Images { get; set; } = new List<Image>();
        public List<Color> Colors { get; set; } = new List<Color>();
        public List<ProductLength> Lengths { get; set; } = new List<ProductLength>();
    }
}
