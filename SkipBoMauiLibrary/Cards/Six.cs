using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Six : Cards
    {
        public override int CardValue { get; set; } = 6;
        public override CardType CardType => CardType.Six;
        public Six()
        {
            // Additional initialization if needed
        }
    }
}
