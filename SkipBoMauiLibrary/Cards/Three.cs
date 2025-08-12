using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class Three : Cards
    {
        public override int CardValue { get; set; } = 3;
        public override CardType CardType => CardType.Three;
        public Three()
        {
            // Additional initialization if needed
        }
    }
}
