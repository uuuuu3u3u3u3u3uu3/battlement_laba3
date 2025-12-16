using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BattleCity
{
    public class Base : GameObject
    {
        public bool IsDestroyed { get; set; }

        public override void Update() { }
        
        public override void Draw(Canvas canvas)
        {
            if (!IsActive || IsDestroyed) return;
            
            var rect = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = Width,
                Height = Height,
                Fill = Brushes.Gray,
                Stroke = Brushes.White,
                StrokeThickness = 2
            };
            
            Canvas.SetLeft(rect, X);
            Canvas.SetTop(rect, Y);
            canvas.Children.Add(rect);
            
            if (!IsDestroyed)
            {
                var letter = new Avalonia.Controls.TextBlock
                {
                    Text = "B",
                    FontSize = 20,
                    Foreground = Brushes.White,
                    FontWeight = FontWeight.Bold
                };
                Canvas.SetLeft(letter, X + Width / 2 - 6);
                Canvas.SetTop(letter, Y + Height / 2 - 10);
                canvas.Children.Add(letter);
            }
        }
    }
}