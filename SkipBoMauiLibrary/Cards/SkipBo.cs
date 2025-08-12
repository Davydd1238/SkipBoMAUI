using SkipBoDemoLibrary;

namespace SkipBoMauiLibrary.Cards
{
    public class SkipBo : Cards
    {
        public override int CardValue { get; set; } = 0; // SkipBo cards are wild and have no value
        public override CardType CardType => CardType.SkipBo;
        public SkipBo()
        {
            // Additional initialization if needed
        }
    }
}
