using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BattleCity
{
    public class Base : GameObject
    {
        public int MaxHealth { get; set; } = 5;
        public int CurrentHealth { get; set; } = 5;
        public bool IsDestroyed => CurrentHealth <= 0;

        public void TakeDamage(int damage = 1)
        {
            if (IsDestroyed) return;
            
            CurrentHealth -= damage;
            if (CurrentHealth < 0) CurrentHealth = 0;
            
            if (IsDestroyed)
            {
                IsActive = false;
            }
        }
        
        public void Repair(int amount = 1)
        {
            CurrentHealth += amount;
            if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
            IsActive = true;
        }

        public override void Update() { }
        
        public override void Draw(Canvas canvas)
        {
            if (!IsActive) return;
            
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
            
            var letter = new Avalonia.Controls.TextBlock
            {
                Text = "B",
                FontSize = 20,
                Foreground = IsDestroyed ? Brushes.Red : Brushes.White,
                FontWeight = FontWeight.Bold
            };
            Canvas.SetLeft(letter, X + Width / 2 - 6);
            Canvas.SetTop(letter, Y + Height / 2 - 10);
            canvas.Children.Add(letter);
            
            if (!IsDestroyed)
            {
                var healthBar = new StackPanel
                {
                    Orientation = Avalonia.Layout.Orientation.Horizontal,
                    Spacing = 1,
                    Margin = new Thickness(0, -20, 0, 0)
                };
                
                for (int i = 0; i < MaxHealth; i++)
                {
                    var healthSegment = new Avalonia.Controls.Shapes.Rectangle
                    {
                        Width = 6,
                        Height = 8,
                        Fill = i < CurrentHealth ? Brushes.LimeGreen : Brushes.DarkRed,
                        Stroke = Brushes.Black,
                        StrokeThickness = 0.5
                    };
                    healthBar.Children.Add(healthSegment);
                }
                
                Canvas.SetLeft(healthBar, X + Width / 2 - (MaxHealth * 3.5));
                Canvas.SetTop(healthBar, Y - 15);
                canvas.Children.Add(healthBar);
            }
        }
    }
}