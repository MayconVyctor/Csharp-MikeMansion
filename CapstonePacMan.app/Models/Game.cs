namespace CapstonePacMan.app.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Game
    {
        public PacMan PacMan { get; set; }
        public List<Ghost> Ghosts { get; set; }
        public GameMap Map { get; set; }
        public int Score { get; set; }
        public int CurrentLevel { get; set; }
        public bool IsPaused { get; set; }

        public bool IsGameOver => PacMan.Lives <= 0;

        private int _vulnerableSecondsRemaining;
        private Tile? _cherryTile;
        private int _nextCherryScore = 100;
        private Tile? _strawberryTile;
        private int _nextStrawberryScore = 150;

        public event Action? PelletEaten;
        public event Action? PowerPelletEaten;
        public event Action? CherryEaten;
        public event Action? StrawberryEaten;
        public event Action? GhostEaten;
        public event Action? PacManDied;
        public event Action? GameOver;
        public event Action? GameWon;

        private static readonly Random _rng = new Random();
        private static readonly (int dx, int dy)[] Directions = new (int, int)[]
        {
            (0, -1), (0, 1), (-1, 0), (1, 0)
        };

        public Game(int level = 1)
        {
            CurrentLevel = level;
            InitializeGame();
        }

        private void InitializeGame()
        {
            PacMan = new PacMan();
            Score = 0;
            IsPaused = false;
            _vulnerableSecondsRemaining = 0;
            _cherryTile = null;
            _nextCherryScore = 100;
            _strawberryTile = null;
            _nextStrawberryScore = 150;

            Ghosts = new List<Ghost>
            {
                new Ghost { X = 12, Y = 10, Type = GhostType.Red },
                new Ghost { X = 13, Y = 10, State = GhostState.InBase, Type = GhostType.Pink },
                new Ghost { X = 14, Y = 10, State = GhostState.InBase, Type = GhostType.Blue }
            };

            Map = new GameMap();
            Map.Load($"Maps/Level{CurrentLevel}.txt");

            Tile? spawn = Map.GetPacManSpawn();
            if (spawn != null)
            {
                PacMan.X = spawn.X;
                PacMan.Y = spawn.Y;
            }
        }

        public void Reset()
        {
            InitializeGame();
        }

        public bool CanMovePacman(Direction direction)
        {
            int nextX = PacMan.X;
            int nextY = PacMan.Y;

            switch (direction)
            {
                case Direction.Up: nextY--; break;
                case Direction.Down: nextY++; break;
                case Direction.Left: nextX--; break;
                case Direction.Right: nextX++; break;
                default: return false;
            }

            return !Map.IsWall(nextX, nextY);
        }

        public void MovePacman(Direction direction)
        {
            if (IsPaused) return;

            int speed = 1;
            int nextX = PacMan.X;
            int nextY = PacMan.Y;

            switch (direction)
            {
                case Direction.Up: nextY -= speed; break;
                case Direction.Down: nextY += speed; break;
                case Direction.Left: nextX -= speed; break;
                case Direction.Right: nextX += speed; break;
            }

            if (Map.IsWall(nextX, nextY)) return;

            PacMan.X = nextX;
            PacMan.Y = nextY;

            Tile? tile = Map.GetTile(nextX, nextY);
            if (tile != null)
            {
                if (tile.Type == TileType.Pellet)
                {
                    Score += 10;
                    tile.Type = TileType.Empty;
                    PelletEaten?.Invoke();
                }
                else if (tile.Type == TileType.PowerPellet)
                {
                    Score += 50;
                    tile.Type = TileType.Empty;
                    ActivatePowerMode();
                    PowerPelletEaten?.Invoke();
                }
                else if (tile.Type == TileType.Cherry)
                {
                    Score += 100;
                    if (PacMan.Lives < 3)
                    {
                        PacMan.Lives++;
                    }
                    tile.Type = TileType.Empty;
                    _cherryTile = null;
                    CherryEaten?.Invoke();
                }
                else if (tile.Type == TileType.Strawberry)
                {
                    Score += 200; // Let's give it more points!
                    tile.Type = TileType.Empty;
                    _strawberryTile = null;
                    StrawberryEaten?.Invoke();
                }

                SpawnCherryIfEligible();
                SpawnStrawberryIfEligible();
                CheckWinCondition();
            }

            CheckGhostCollision();
        }

        public void MoveGhosts()
        {
            if (IsPaused) return;

            foreach (var ghost in Ghosts)
            {
                if (ghost.State == GhostState.InBase) continue;

                var options = new List<(int dx, int dy)>();

                foreach (var dir in Directions)
                {
                    int checkX = ghost.X + dir.dx;
                    int checkY = ghost.Y + dir.dy;

                    if (!Map.IsWall(checkX, checkY))
                    {
                        bool isBackwards = checkX == ghost.CameFromX && checkY == ghost.CameFromY;
                        if (!isBackwards)
                        {
                            options.Add(dir);
                        }
                    }
                }
                
                if (options.Count == 0)
                {
                    foreach (var dir in Directions)
                    {
                        int checkX = ghost.X + dir.dx;
                        int checkY = ghost.Y + dir.dy;

                        if (!Map.IsWall(checkX, checkY))
                        {
                            options.Add(dir);
                        }
                    }
                }

                if (options.Count == 0) continue; 

                var chosen = ChooseGhostDirection(ghost, options);
                ghost.CameFromX = ghost.X;
                ghost.CameFromY = ghost.Y;

                ghost.DirX = chosen.dx;
                ghost.DirY = chosen.dy;

                ghost.X += chosen.dx;
                ghost.Y += chosen.dy;
            }
        }

        private (int dx, int dy) ChooseGhostDirection(Ghost ghost, List<(int dx, int dy)> options)
        {
            if (ghost.State != GhostState.Chase)
            {
                return options[_rng.Next(options.Count)];
            }

            int targetX = PacMan.X;
            int targetY = PacMan.Y;

            return options
                .OrderBy(direction => Math.Abs(ghost.X + direction.dx - targetX)
                    + Math.Abs(ghost.Y + direction.dy - targetY))
                .First();
        }

        public void CheckGhostCollision()
        {
            foreach (var ghost in Ghosts)
            {
                if (ghost.X == PacMan.X && ghost.Y == PacMan.Y)
                {
                    if (ghost.State == GhostState.Scared)
                    {
                        Score += 200;
                        ReturnGhostToBase(ghost);
                        GhostEaten?.Invoke();
                        return;
                    }

                    PacMan.Lives -= 1;
                    
                    if (PacMan.Lives <= 0)
                    {
                        GameOver?.Invoke();
                    }
                    else
                    {
                        PacManDied?.Invoke();
                        ResetPositions();
                    }
                    return;
                }
            }
        }

        public void ActivatePowerMode()
        {
            _vulnerableSecondsRemaining = 8;

            foreach (var ghost in Ghosts)
            {
                if (ghost.State != GhostState.Eaten && ghost.State != GhostState.InBase)
                {
                    ghost.State = GhostState.Scared;
                }
            }
        }

        public void UpdatePowerMode()
        {
            if (IsPaused) return;
            _vulnerableSecondsRemaining--;
            if (_vulnerableSecondsRemaining > 0) return;

            foreach (var ghost in Ghosts)
            {
                if (ghost.State == GhostState.Scared)
                {
                    ghost.State = GhostState.Chase;
                }
            }
        }

        private void SpawnCherryIfEligible()
        {
            if (_cherryTile != null || Score < _nextCherryScore) return;

            List<Tile> emptyTiles = Map.AllTiles()
                .Where(tile => tile.Type == TileType.Empty)
                .ToList();

            if (emptyTiles.Count == 0) return;

            _cherryTile = emptyTiles[_rng.Next(emptyTiles.Count)];
            _cherryTile.Type = TileType.Cherry;
            _nextCherryScore += 100;
        }

        private void SpawnStrawberryIfEligible()
        {
            if (_strawberryTile != null || Score < _nextStrawberryScore) return;

            List<Tile> emptyTiles = Map.AllTiles()
                .Where(tile => tile.Type == TileType.Empty)
                .ToList();

            if (emptyTiles.Count == 0) return;

            _strawberryTile = emptyTiles[_rng.Next(emptyTiles.Count)];
            _strawberryTile.Type = TileType.Strawberry;
            _nextStrawberryScore += 150; // Spawns slightly less frequently than the cherry
        }

        private void ReturnGhostToBase(Ghost ghost)
        {
            ghost.State = GhostState.Eaten;
            ghost.X = 13;
            ghost.Y = 10;
            ghost.State = GhostState.Chase;
        }

        public void ReleaseNextGhost()
        {
            if (IsPaused) return;

            Ghost? ghost = Ghosts.FirstOrDefault(item => item.State == GhostState.InBase);
            if (ghost != null)
            {
                ghost.State = GhostState.Chase;
            }
        }

        private void CheckWinCondition()
        {
            bool hasCollectibles = Map.AllTiles().Any(tile =>
                tile.Type == TileType.Pellet || tile.Type == TileType.PowerPellet);

            if (!hasCollectibles)
            {
                GameWon?.Invoke();
            }
        }

        private void ResetPositions()
        {
            Tile? spawn = Map.GetPacManSpawn();
            if (spawn != null)
            {
                PacMan.X = spawn.X;
                PacMan.Y = spawn.Y;
            }

            if (Ghosts.Count >= 3)
            {
                Ghosts[0].X = 12;
                Ghosts[0].Y = 10;
                Ghosts[1].X = 13;
                Ghosts[1].Y = 10;
                Ghosts[2].X = 14;
                Ghosts[2].Y = 10;
            }
        }
    }
}
