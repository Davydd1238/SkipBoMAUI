

namespace SkipBoDemoLibrary
{
    public class TwoPlayerGame
    {
        public void InitializeGame(PlayerModel activePlayer, PlayerModel opponent)
        {
            CardDeck cardDeck = new CardDeck();
            activePlayer.PlayerTitle = "Player One";
            opponent.PlayerTitle = "Player Two";
            activePlayer.StockPile.Add(CardType.One.ToString());
            do
            {
                cardDeck.DealStockPileCards(activePlayer);
                cardDeck.DealStockPileCards(opponent);
            } while (activePlayer.StockPile.Count < 30 && opponent.StockPile.Count < 30);
        }
    }
}