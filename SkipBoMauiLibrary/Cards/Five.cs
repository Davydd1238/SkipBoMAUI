using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Five : Cards
    {
        public override int CardValue { get; set; } = 5;
        public override CardType CardType => CardType.Five;
        public Five()
        {
            // Additional initialization if needed
        }
    }
}
