using CommunityToolkit.Mvvm.ComponentModel;

namespace CapstonePacMan.app.Models;

public partial class PacMan : ObservableObject
{
    private int _lives;
    public int X { get; set; }
    public int Y { get; set; }
    public double Speed { get; set; }
    public PacManState State { get; set; }

    public PacMan()
    {
        Lives = 3;
        State = PacManState.Alive;
    }

    public int Lives
    {
        get => _lives;
        set => _lives = value < 0 ? 0 : value;
    }
}