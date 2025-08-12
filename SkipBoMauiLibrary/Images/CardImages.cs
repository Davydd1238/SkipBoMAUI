using SkipBoDemoLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkipBoMauiLibrary.Images
{
    public class CardImages
    {
        public static Dictionary<CardType, ImageSource> CardImageDictionary = new()
            {
                { CardType.One, LoadImage("Images/One.png") }
            };

        private static ImageSource LoadImage(string filePath)
        {
            return ImageSource.FromFile(filePath);
        }
    }
}
