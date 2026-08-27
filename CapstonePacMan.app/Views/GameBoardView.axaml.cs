using Avalonia.Controls;
using CapstonePacMan.app.ViewModels;
using Avalonia.Input;
using CapstonePacMan.app.Services;

namespace CapstonePacMan.app.Views;

public partial class GameBoardView : UserControl
{
    private readonly IScoreBoardService _scoreBoardService;

    public GameBoardView() : this(1, "Normal", new SoundService(), new ScoreBoardService())
    {
    }

    public GameBoardView(int level, string difficulty, ISoundService soundService, IScoreBoardService scoreBoardService)
    {
        _scoreBoardService = scoreBoardService;
        InitializeComponent();
        var vm = new GameBoardViewModel(level, difficulty, soundService);
        DataContext = vm;
        KeyDown += OnKeyDown;
        AttachedToVisualTree += (_, _) => Focus();

        vm.GameOverEvent += async () => await ShowEndPopup(vm, "FIM DE JOGO");
        vm.GameWonEvent += async () => await ShowEndPopup(vm, "VOCE VENCEU!");
    }

    private async System.Threading.Tasks.Task ShowEndPopup(GameBoardViewModel vm, string message)
    {
        var popup = new GameResultWindow(message);

        if (TopLevel.GetTopLevel(this) is not Window owner)
        {
            return;
        }

        var result = await popup.ShowDialog<string?>(owner);

        if (result == "restart")
        {
            _scoreBoardService.SaveScore(popup.PlayerName, vm.Score);
            vm.ResetGame();
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is GameBoardViewModel vm)
        {
            if (e.Key == Key.Space)
            {
                vm.TogglePause();
                return;
            }

            switch (e.Key)
            {
                case Key.Up:
                    vm.ChangePacmanDirection(CapstonePacMan.app.Models.Direction.Up);
                    break;

                case Key.Down:
                    vm.ChangePacmanDirection(CapstonePacMan.app.Models.Direction.Down);
                    break;

                case Key.Left:
                    vm.ChangePacmanDirection(CapstonePacMan.app.Models.Direction.Left);
                    break;

                case Key.Right:
                    vm.ChangePacmanDirection(CapstonePacMan.app.Models.Direction.Right);
                    break;
            }
        }
    }
}