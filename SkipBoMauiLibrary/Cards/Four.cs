using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Four : Cards
    {
        public override int CardValue { get; set; } = 4;
        public override CardType CardType => CardType.Four;
        public Four()
        {
            // Additional initialization if needed
        }
    }
}
