using System.Collections.Generic;

namespace SkipBoDemoLibrary
{
    public class GameLogic
    {

        public List<string> BuildingPileOne { get; set; } = new List<string>();
        public List<string> BuildingPileTwo { get; set; } = new List<string>();
        public List<string> BuildingPileThree { get; set; } = new List<string>();
        public List<string> BuildingPileFour { get; set; } = new List<string>();

        public static bool DoesGameContinue(PlayerModel player)
        {
            bool isWinner = false;

                if (player.StockPile.Count == 0)
                {
                    isWinner = true;
                }
            return isWinner;
        }
        public void PlayersTurn(PlayerModel player, CardDeck cardDeck)
        {
            bool playerDiscardedCard = false;
            cardDeck.DrawCards(player);
            do
            {
                if (player.PlayingCards.Count == 0)
                {
                    cardDeck.DrawCards(player);
                }

            } while (playerDiscardedCard != true);
        }
        public void WinnerOfGame(PlayerModel activePlayer, PlayerModel opponent)
        {
            PlayerModel winner = null;
            do
            {

                bool doesGameContinue = GameLogic.DoesGameContinue(opponent);

                if (doesGameContinue)
                {
                    (activePlayer, opponent) = (opponent, activePlayer);
                }
                else
                {
                    winner = activePlayer;
                }

            } while (winner == null);
        }

    }
}

