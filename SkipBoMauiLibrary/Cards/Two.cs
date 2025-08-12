using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Two : Cards
    {
        public override int CardValue { get; set; } = 2;
        public override CardType CardType => CardType.Two;
        public Two()
        {
            // Additional initialization if needed
        }
    }
}
