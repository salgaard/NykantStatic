using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NykantStatic.Models.ViewModels
{
    public class FrontPageVM
    {
        public List<Category> Categories { get; set; } = new List<Category>();
        public Product Nora { get; set; } = new Product();
        public Product Filippa { get; set; } = new Product();
        public Product Thyra { get; set; } = new Product();
        public Product Dagmar { get; set; } = new Product();    
        public Image NoraImg { get; set; } = new Image();
        public Image FilippaImg { get; set; } = new Image();
        public Image ThyraImg { get; set; } = new Image();
        public Image DagmarImg { get; set; } = new Image();
    }
}
