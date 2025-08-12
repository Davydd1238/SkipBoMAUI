using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Seven : Cards
    {
        public override int CardValue { get; set; } = 7;
        public override CardType CardType => CardType.Seven;
        public Seven()
        {
            // Additional initialization if needed
        }
    }
}
