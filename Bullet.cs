using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BattleCity
{
    public class Bullet : GameObject
    {
        public int Speed { get; set; } = 5;
        public int Direction { get; set; }
        public bool IsPlayerBullet { get; set; }

        public override void Update()
        {
            switch (Direction)
            {
                case 0: Y -= Speed; break;
                case 1: X += Speed; break;
                case 2: Y += Speed; break;
                case 3: X -= Speed; break;
            }
            
            if (X < -50 || X > 800 || Y < -50 || Y > 600)
                IsActive = false;
        }

        public override void Draw(Canvas canvas)
        {
            if (!IsActive) return;
            
            var ellipse = new Avalonia.Controls.Shapes.Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = IsPlayerBullet ? Brushes.Green : Brushes.Red
            };
            
            Canvas.SetLeft(ellipse, X);
            Canvas.SetTop(ellipse, Y);
            canvas.Children.Add(ellipse);
        }
    }
}