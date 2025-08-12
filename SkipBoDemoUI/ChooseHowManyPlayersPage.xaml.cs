using SkipBoDemoLibrary;
using System.Threading.Tasks;
namespace SkipBoDemoUI;

public partial class ChooseHowManyPlayersPage : ContentPage
{
	public ChooseHowManyPlayersPage()
	{
		InitializeComponent();
	}

    private void onePlayerBtn_Clicked(object sender, EventArgs e)
    {
        
    }

    private async void twoPlayerBtn_Clicked(object sender, EventArgs e)
    {
        TwoPlayerGame twoPlayerGame = new TwoPlayerGame();
        await Navigation.PushAsync(new GameStartPage(twoPlayerGame));
    }

    private void threePlayerBtn_Clicked(object sender, EventArgs e)
    {

    }

    private void fourPlayerBtn_Clicked(object sender, EventArgs e)
    {

    }
}