using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Ten : Cards
    {
        public override int CardValue { get; set; } = 10;
        public override CardType CardType => CardType.Ten;
        public Ten()
        {
            // Additional initialization if needed
        }
    }
}
