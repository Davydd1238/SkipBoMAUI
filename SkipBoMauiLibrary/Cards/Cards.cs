using SkipBoDemoLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkipBoMauiLibrary.Cards
{
    public abstract class Cards
    {
        public abstract int CardValue { get; set; }
        public abstract CardType CardType { get; }
    }
}
