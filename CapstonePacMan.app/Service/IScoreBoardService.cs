using System.Collections.Generic;
using CapstonePacMan.app.Models;

namespace CapstonePacMan.app.Services
{
    public interface IScoreBoardService
    {
        IReadOnlyList<ScoreEntry> LoadScores();
        void SaveScore(string playerName, int score);
    }
}

