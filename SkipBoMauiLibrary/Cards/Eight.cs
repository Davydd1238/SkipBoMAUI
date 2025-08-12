using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Eight : Cards
    {
        public override int CardValue { get; set; } = 8;
        public override CardType CardType => CardType.Eight;
        public Eight()
        {
            // Additional initialization if needed
        }
    }
}
