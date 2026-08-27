using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CapstonePacMan.app.Models;

public class Ghost : INotifyPropertyChanged
{
    private int _x;
    private int _y;
    private GhostState _state;
    private int _dirX = 0;
    private int _dirY = 0;

    public GhostType Type { get; set; } = GhostType.Red;

    public int X { get => _x; set { _x = value; OnPropertyChanged(); OnPropertyChanged(nameof(ScreenX)); } }
    public int Y { get => _y; set { _y = value; OnPropertyChanged(); OnPropertyChanged(nameof(ScreenY)); } }
    public int Speed { get; set; }
    public double ScreenX => X * 24;
    public double ScreenY => Y * 24;

    public GhostState State
    {
        get => _state;
        set { _state = value; OnPropertyChanged(); }
    }

    public int DirX { get => _dirX; set { _dirX = value; } }
    public int DirY { get => _dirY; set { _dirY = value; } }

    public int CameFromX { get; set; } = -1;
    public int CameFromY { get; set; } = -1;

    public Ghost()
    {
        State = GhostState.Chase;
        Speed = 1;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}