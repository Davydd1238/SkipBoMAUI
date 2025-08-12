using SkipBoDemoLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkipBoMauiLibrary.Cards
{
    public class One : Cards
    {
        public override int CardValue { get; set; } = 1;
        public override CardType CardType => CardType.One;
        public One()
        {
            // Additional initialization if needed
        }
    }
}
