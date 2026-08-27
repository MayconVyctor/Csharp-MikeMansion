using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CapstonePacMan.app.Models;
using System;
using System.Globalization;

namespace CapstonePacMan.app.Converters
{
    public class GhostToImageConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Ghost ghost)
            {
                string prefix = "ghost";
                if (ghost.Type == GhostType.Pink) prefix = "ghostPink";
                else if (ghost.Type == GhostType.Blue) prefix = "ghostBlue";

                string dirStr = "Front";
                if (ghost.DirX > 0) dirStr = "Right";
                else if (ghost.DirX < 0) dirStr = "Left";
                else if (ghost.DirY < 0) dirStr = "Back";
                else if (ghost.DirY > 0) dirStr = "Front";

                string imagePath = ghost.State == GhostState.Scared
                    ? $"avares://CapstonePacMan.app/Assets/AssetsMikeMansion/AssetsScaredGhots/Ghost1{dirStr}.png"
                    : $"avares://CapstonePacMan.app/Assets/AssetsMikeMansion/AssetsGhosts/{prefix}{dirStr}.png";

                try
                {
                    return new Bitmap(AssetLoader.Open(new Uri(imagePath)));
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

