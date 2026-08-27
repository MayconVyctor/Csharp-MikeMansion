using CapstonePacMan.app.Models;
using CapstonePacMan.app.Services;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using Avalonia.Threading;

namespace CapstonePacMan.app.ViewModels
{
    public class GameBoardViewModel : ViewModelBase
    {
        public Game Game { get; }
        
        public bool IsFacingRight { get; private set; } = true;
        public bool IsFacingLeft { get; private set; }
        public bool IsFacingUp { get; private set; }
        public bool IsFacingDown { get; private set; }
        
        public int Score => Game.Score;
        public int Lives => Game.PacMan.Lives;
        public bool IsGameOver => Game.IsGameOver; 
        public bool IsPaused => Game.IsPaused;
        public IEnumerable<Tile> MapTiles => Game.Map.AllTiles();
        
        public event Action? GameOverEvent;
        public event Action? GameWonEvent;

        public const int TileSize = 24;
        public double PacManScreenX => Game.PacMan.X * TileSize;
        public double PacManScreenY => Game.PacMan.Y * TileSize;
        
        private Direction _pacmanDirection = Direction.None;
        private Direction _requestedPacmanDirection = Direction.None;
        
        private DispatcherTimer? _pacmanTimer;
        private DispatcherTimer? _ghostTimer;
        private DispatcherTimer? _powerTimer;
        private DispatcherTimer? _ghostReleaseTimer;
        
        private bool _gameOverTriggered = false; 
        private bool _gameWonTriggered = false;

        private readonly ISoundService _soundService;

        public GameBoardViewModel(int level = 1, string difficulty = "Normal", ISoundService? soundService = null)
        {
            _soundService = soundService ?? new SoundService(); // fallback for designer/default
            Game = new Game(level);
            
            // Subscreve nos eventos do jogo
            Game.PelletEaten += () => { _soundService.PlayChomp(); UpdateBindings(); };
            Game.PowerPelletEaten += () => { _soundService.PlayEatFruit(); _powerTimer?.Start(); UpdateBindings(); };
            Game.CherryEaten += () => { _soundService.PlayChomp(); UpdateBindings(); };
            Game.StrawberryEaten += () => { _soundService.PlayEatFruit(); UpdateBindings(); };
            Game.GhostEaten += () => { UpdateBindings(); };
            Game.PacManDied += () => { UpdateBindings(); };
            Game.GameOver += () => 
            {
                UpdateBindings();
                if (!_gameOverTriggered)
                {
                    _gameOverTriggered = true;
                    StopTimers();
                    GameOverEvent?.Invoke();
                }
            };
            Game.GameWon += () => 
            {
                UpdateBindings();
                if (!_gameWonTriggered)
                {
                    _gameWonTriggered = true;
                    StopTimers();
                    GameWonEvent?.Invoke();
                }
            };

            var intervals = GetDifficultyIntervals(difficulty);
            
            _pacmanTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(intervals.pacmanMilliseconds) };
            _pacmanTimer.Tick += (s, e) =>
            {
                if (_requestedPacmanDirection != Direction.None && Game.CanMovePacman(_requestedPacmanDirection))
                {
                    _pacmanDirection = _requestedPacmanDirection;
                    Game.MovePacman(_requestedPacmanDirection);
                }
                else if (_pacmanDirection != Direction.None)
                {
                    Game.MovePacman(_pacmanDirection);
                }
                UpdateFacingDirection();
                UpdateBindings();
            };
            _pacmanTimer.Start();

            _ghostTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(intervals.ghostMilliseconds) };
            _ghostTimer.Tick += (s, e) =>
            {
                Game.MoveGhosts();
                Game.CheckGhostCollision();
                UpdateBindings();
            };
            _ghostTimer.Start();

            _powerTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _powerTimer.Tick += (s, e) => 
            {
                Game.UpdatePowerMode();
                // We'd ideally check if power mode ended to stop timer. 
                // For simplicity, we can let it run or check ghost states.
            };

            _ghostReleaseTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
            _ghostReleaseTimer.Tick += (s, e) => Game.ReleaseNextGhost();
            _ghostReleaseTimer.Start();
        }

        private void UpdateFacingDirection()
        {
            IsFacingUp = _pacmanDirection == Direction.Up;
            IsFacingDown = _pacmanDirection == Direction.Down;
            IsFacingLeft = _pacmanDirection == Direction.Left;
            IsFacingRight = _pacmanDirection == Direction.Right || _pacmanDirection == Direction.None;
        }

        private void UpdateBindings()
        {
            OnPropertyChanged(nameof(Score));
            OnPropertyChanged(nameof(Lives));
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(PacManScreenX));
            OnPropertyChanged(nameof(PacManScreenY));
            OnPropertyChanged(nameof(IsFacingRight));
            OnPropertyChanged(nameof(IsFacingLeft));
            OnPropertyChanged(nameof(IsFacingUp));
            OnPropertyChanged(nameof(IsFacingDown));
            OnPropertyChanged(nameof(Game));
        }

        private static (int pacmanMilliseconds, int ghostMilliseconds) GetDifficultyIntervals(string difficulty)
        {
            return difficulty switch
            {
                "Facil" => (300, 800),
                "Dificil" => (220, 320),
                _ => (260, 600)
            };
        }

        public void ChangePacmanDirection(Direction direction)
        {
            _requestedPacmanDirection = direction;
            if (_pacmanDirection == Direction.None || Game.CanMovePacman(direction))
            {
                _pacmanDirection = direction;
                Game.MovePacman(direction);
                UpdateFacingDirection();
                UpdateBindings();
            }
        }

        public void ResetGame()
        {
            Game.Reset();
            _pacmanDirection = Direction.None;
            _requestedPacmanDirection = Direction.None;
            _gameOverTriggered = false;
            _gameWonTriggered = false;

            UpdateFacingDirection();
            UpdateBindings();

            StartTimers();
            _powerTimer?.Stop();
        }

        public void TogglePause()
        {
            if (_gameOverTriggered || _gameWonTriggered)
            {
                return;
            }

            Game.IsPaused = !Game.IsPaused;
            if (Game.IsPaused)
            {
                StopTimers();
            }
            else
            {
                StartTimers();
            }

            OnPropertyChanged(nameof(IsPaused));
        }
        
        private void StopTimers()
        {
            _pacmanTimer?.Stop();
            _ghostTimer?.Stop();
            _powerTimer?.Stop();
            _ghostReleaseTimer?.Stop();
        }
        
        private void StartTimers()
        {
            _pacmanTimer?.Start();
            _ghostTimer?.Start();
            _ghostReleaseTimer?.Start();
        }
    }
}
