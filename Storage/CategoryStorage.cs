using NykantStatic.Models;

namespace NykantStatic.Storage
{
    public static class CategoryStorage
    {
        private static List<Category> Categories { get; set; }

        public static void SetCategories(List<Category> categories)
        {
            Categories = categories;
        }

        public static List<Category> GetCategories() { return Categories; }

        public static bool IsEmpty()
        {
            if (Categories == null)
                return true;

            return false;
        }
    }
}
