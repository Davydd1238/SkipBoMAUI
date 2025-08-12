namespace SkipBoDemoLibrary
{

        public interface ICardGame
        {
            void DrawCards(PlayerModel player);
            void DealStockPileCards(PlayerModel player);
            void DoesGameContinue(PlayerModel player);
            void WinnerOfGame();
            void PlayersTurn();
        }
}


