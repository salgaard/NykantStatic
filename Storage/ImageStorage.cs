using NykantStatic.Models;

namespace NykantStatic.Storage
{
    public static class ImageStorage
    {
        private static List<Image> Images { get; set; }

        public static void SetImages(List<Image> images)
        {
            Images = images;
        }

        public static List<Image> GetImages() { return Images; }

        public static bool IsEmpty()
        {
            if (Images == null)
                return true;

            return false;
        }
    }
}
