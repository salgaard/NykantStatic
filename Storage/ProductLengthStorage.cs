using NykantStatic.Models;

namespace NykantStatic.Storage
{
    public static class ProductLengthStorage
    {
        private static List<ProductLength> ProductLengths { get; set; }

        public static void SetProductLengths(List<ProductLength> productLengths)
        {
            ProductLengths = productLengths;
        }

        public static List<ProductLength> GetProductLengths() { return ProductLengths; }

        public static bool IsEmpty()
        {
            if (ProductLengths == null)
                return true;

            return false;
        }
    }
}
