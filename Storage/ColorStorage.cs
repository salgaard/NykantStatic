using NykantStatic.Models;

namespace NykantStatic.Storage
{
    public static class ColorStorage
    {
        private static List<Color> Colors { get; set; }

        public static void SetColors(List<Color> colors)
        {
            Colors = colors;
        }

        public static List<Color> GetColors() { return Colors; }

        public static bool IsEmpty()
        {
            if (Colors == null)
                return true;

            return false;
        }
    }
}
