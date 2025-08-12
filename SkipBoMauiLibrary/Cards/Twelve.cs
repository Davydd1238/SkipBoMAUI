using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Twelve : Cards
    {
        public override int CardValue { get; set; } = 12;
        public override CardType CardType => CardType.Twelve;
        public Twelve()
        {
            // Additional initialization if needed
        }
    }
}
