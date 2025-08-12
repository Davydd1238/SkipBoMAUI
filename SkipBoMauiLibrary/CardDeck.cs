
namespace SkipBoDemoLibrary
{
    public class CardDeck
    {
        public List<object> NumberedCards = new List<object>();

        public List<object> SkipBoCards = new List<object>();
       
        public List<object> FullDeck = new List<object>();
       
        public List<object> PlayingDeck = new List<object>();
        
        public List<object> StockPile = new List<object>();

        public CardDeck()
        {
            CreateFullDeck();
            ShuffleDeck();
        }
        private void CreateDeckNumbers()
        {
            while (NumberedCards.Count < 144)
            {
                NumberedCards.Add(CardType.One);
                NumberedCards.Add(CardType.Two);
                NumberedCards.Add(CardType.Three);
                NumberedCards.Add(CardType.Four);
                NumberedCards.Add(CardType.Five);
                NumberedCards.Add(CardType.Six);
                NumberedCards.Add(CardType.Seven);
                NumberedCards.Add(CardType.Eight);
                NumberedCards.Add(CardType.Nine);
                NumberedCards.Add(CardType.Ten);
                NumberedCards.Add(CardType.Eleven);
                NumberedCards.Add(CardType.Twelve);

            }
        }
        private void CreateSkipBoCards()
        {
            while (SkipBoCards.Count < 18)
            {
                SkipBoCards.Add(CardType.SkipBo);
            }
        }
        private void ShuffleDeck()
        {
            Random.Shared.Shuffle(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(FullDeck));
        }
        private void CreateFullDeck()
        {
            CreateDeckNumbers();
            CreateSkipBoCards();
            FullDeck.AddRange(NumberedCards.Cast<object>());
            FullDeck.AddRange(SkipBoCards.Cast<object>());
        }
        public void DealStockPileCards(PlayerModel player)
        {
            var output = FullDeck.Take(1).First().ToString();
            player.StockPile.Add(output);
            FullDeck.RemoveRange(0,1);
        }
        public void DrawCards(PlayerModel player)
        {
            do
            {
                var output = FullDeck.Take(1).First().ToString();
                player.PlayingCards.Add(output);
                FullDeck.RemoveRange(0, 1);
            } while (player.PlayingCards.Count < 5);
        }
        public void DiscardOneCardToPileOne(PlayerModel player)
        {
            var card = player.PlayingCards.Take(1).ToString();
            player.PlayingCards.Remove(card);
            player.DiscardPileOne.Add(card);
        }
        public void DiscardOneCardToPileTwo(PlayerModel player)
        {
            var card = player.PlayingCards.Take(1).ToString();
            player.PlayingCards.Remove(card);
            player.DiscardPileTwo.Add(card);
        }
        public void DiscardOneCardToPileThree(PlayerModel player)
        {
            var card = player.PlayingCards.Take(1).ToString();
            player.PlayingCards.Remove(card);
            player.DiscardPileThree.Add(card);
        }
        public void DiscardOneCardToPileFour(PlayerModel player)
        {
            var card = player.PlayingCards.Take(1).ToString();
            player.PlayingCards.Remove(card);
            player.DiscardPileFour.Add(card);
        }

    }
}
