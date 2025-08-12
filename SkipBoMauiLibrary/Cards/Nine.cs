using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Nine : Cards
    {
        public override int CardValue { get; set; } = 9;
        public override CardType CardType => CardType.Nine;
        public Nine()
        {
            // Additional initialization if needed
        }
    }
}
