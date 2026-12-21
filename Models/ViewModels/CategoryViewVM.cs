using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NykantStatic.Models.ViewModels
{
    public class CategoryViewVM
    {
        public List<Category> Categories { get; set; }
        public List<Product> Products { get; set; }
        public List<Color> Colors { get; set; }
    }
}
