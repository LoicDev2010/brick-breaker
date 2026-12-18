namespace BrickBreaker;

public partial class Form1 : Form
{
    const int WidthOfPlayer = 100;
    const int HeightOfPlayer = 30;

    Paddle? player = null;

    public Form1()
    {
        Text = "Brick Breaker";
        Width = 1000;
        Height = 1000;
        BackColor = Color.Black;

        GameInit();


    }

    private void GameInit()
    {
        player = new Paddle(Color.Red, new Size(WidthOfPlayer, HeightOfPlayer));
        player.Location = new Point(ClientSize.Width / 2 - player.Width / 2, ClientSize.Height - player.Height - 100);
        Controls.Add(player);
    }
}
