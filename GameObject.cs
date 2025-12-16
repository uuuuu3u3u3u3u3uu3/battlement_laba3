using Avalonia.Controls;

namespace BattleCity
{
    public abstract class GameObject
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; } = 32;
        public int Height { get; set; } = 32;
        public bool IsActive { get; set; } = true;

        public abstract void Update();
        public abstract void Draw(Canvas canvas);
    }
}