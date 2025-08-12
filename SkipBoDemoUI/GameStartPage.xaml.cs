using SkipBoDemoLibrary;

namespace SkipBoDemoUI;

public partial class GameStartPage : ContentPage
{
	public GameStartPage(TwoPlayerGame twoPlayerGame)
	{
		InitializeComponent();
		PlayerModel activePlayer = new PlayerModel();
		PlayerModel opponent = new PlayerModel();
		twoPlayerGame.InitializeGame(activePlayer, opponent);
        GameLogic gameLogic = new GameLogic();
		gameLogic.WinnerOfGame(activePlayer,opponent);



    }
}