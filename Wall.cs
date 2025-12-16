using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BattleCity
{
    public class Wall : GameObject
    {
        public bool IsBreakable { get; set; }

        public override void Update() { }
        
        public override void Draw(Canvas canvas)
        {
            if (!IsActive) return;
            
            var rect = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = Width,
                Height = Height,
                Fill = IsBreakable ? Brushes.Beige : Brushes.White,
                Stroke = Brushes.Gray,
                StrokeThickness = 1
            };
            
            Canvas.SetLeft(rect, X);
            Canvas.SetTop(rect, Y);
            canvas.Children.Add(rect);
        }
    }
}