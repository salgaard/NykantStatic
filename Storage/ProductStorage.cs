using NykantStatic.Models;

namespace NykantStatic.Storage
{
    public static class ProductStorage
    {
        private static List<Product> Products { get; set; } = null;

        public static void SetProducts(List<Product> products)
        {
            Products = products;
        }

        public static List<Product> GetProducts() { return Products; }

        public static bool IsEmpty()
        {
            if (Products == null)
                return true;

            return false;
        }
    }
}
