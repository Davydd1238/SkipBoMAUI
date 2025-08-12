using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Eleven : Cards
    {
        public override int CardValue { get; set; } = 11;
        public override CardType CardType => CardType.Eleven;
        public Eleven()
        {
            // Additional initialization if needed
        }
    }
}
