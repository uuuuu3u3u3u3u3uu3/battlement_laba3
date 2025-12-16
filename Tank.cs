using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using System.Collections.Generic;
using System.Linq;

namespace BattleCity
{
    public class Tank : GameObject
    {
        public int Speed { get; set; } = 2;
        public int Direction { get; set; }
        public bool IsPlayer { get; set; }
        public int ReloadTime { get; set; } = 30;
        public int CurrentReload { get; set; }
        public int Lives { get; set; } = 3;
        public bool IsDestroyed { get; set; }

        public void Move(int newDirection, Map map)
        {
            if (IsDestroyed) return;
            
            Direction = newDirection;
            
            int newX = X;
            int newY = Y;
            
            switch (Direction)
            {
                case 0: newY -= Speed; break;
                case 1: newX += Speed; break;
                case 2: newY += Speed; break;
                case 3: newX -= Speed; break;
            }
            
            var tempTank = new Tank { 
                X = newX, 
                Y = newY, 
                Width = Width, 
                Height = Height 
            };
            
            bool canMove = true;
            
            foreach (var wall in map.Objects.OfType<Wall>())
            {
                if (wall.IsActive && CheckCollision(tempTank, wall))
                {
                    canMove = false;
                    break;
                }
            }
            
            if (map.PlayerBase != null && !map.PlayerBase.IsDestroyed && 
                CheckCollision(tempTank, map.PlayerBase))
            {
                canMove = false;
            }
            
            foreach (var otherTank in map.Objects.OfType<Tank>())
            {
                if (otherTank != this && otherTank.IsActive && !otherTank.IsDestroyed && 
                    CheckCollision(tempTank, otherTank))
                {
                    canMove = false;
                    break;
                }
            }
            
            if (newX < 32 || newX > 11 * 32 || newY < 32 || newY > 11 * 32)
            {
                canMove = false;
            }
            
            if (canMove)
            {
                X = newX;
                Y = newY;
            }
        }

        public Bullet Shoot()
        {
            if (IsDestroyed || CurrentReload > 0) return null;
            
            CurrentReload = ReloadTime;
            var bullet = new Bullet
            {
                X = X + Width / 2 - 4,
                Y = Y + Height / 2 - 4,
                Direction = Direction,
                IsPlayerBullet = IsPlayer,
                Speed = 5,
                Width = 8,
                Height = 8
            };
            
            switch (Direction)
            {
                case 0: 
                    bullet.Y = Y - 8;
                    bullet.X = X + Width / 2 - 4;
                    break;
                case 1: 
                    bullet.X = X + Width;
                    bullet.Y = Y + Height / 2 - 4;
                    break;
                case 2: 
                    bullet.Y = Y + Height;
                    bullet.X = X + Width / 2 - 4;
                    break;
                case 3: 
                    bullet.X = X - 8;
                    bullet.Y = Y + Height / 2 - 4;
                    break;
            }
            
            return bullet;
        }

        public void TakeDamage()
        {
            Lives--;
            if (Lives <= 0)
            {
                IsDestroyed = true;
                IsActive = false;
            }
        }

        public override void Update()
        {
            if (CurrentReload > 0)
                CurrentReload--;
        }

        public override void Draw(Canvas canvas)
        {
            if (!IsActive || IsDestroyed) return;
            
            var body = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = Width,
                Height = Height,
                Fill = IsPlayer ? Brushes.Green : Brushes.Red,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            
            Canvas.SetLeft(body, X);
            Canvas.SetTop(body, Y);
            canvas.Children.Add(body);
            
            var hatch = new Avalonia.Controls.Shapes.Ellipse
            {
                Width = 12,
                Height = 12,
                Fill = Brushes.DarkGray,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            
            Canvas.SetLeft(hatch, X + Width / 2 - 6);
            Canvas.SetTop(hatch, Y + Height / 2 - 6);
            canvas.Children.Add(hatch);
            
            var barrel = new Avalonia.Controls.Shapes.Rectangle
            {
                Fill = Brushes.DarkGray,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            
            double barrelX = X + Width / 2;
            double barrelY = Y + Height / 2;
            
            switch (Direction)
            {
                case 0:
                    barrel.Width = 6;
                    barrel.Height = 16;
                    barrelX -= 3;
                    barrelY -= 16;
                    break;
                case 1:
                    barrel.Width = 16;
                    barrel.Height = 6;
                    barrelX = X + Width;
                    barrelY -= 3;
                    break;
                case 2:
                    barrel.Width = 6;
                    barrel.Height = 16;
                    barrelX -= 3;
                    barrelY = Y + Height;
                    break;
                case 3:
                    barrel.Width = 16;
                    barrel.Height = 6;
                    barrelX = X - 16;
                    barrelY -= 3;
                    break;
            }
            
            Canvas.SetLeft(barrel, barrelX);
            Canvas.SetTop(barrel, barrelY);
            canvas.Children.Add(barrel);
            
            if (IsPlayer && Lives > 0)
            {
                var livesPanel = new StackPanel
                {
                    Orientation = Avalonia.Layout.Orientation.Horizontal,
                    Spacing = 2
                };
                
                for (int i = 0; i < Lives; i++)
                {
                    var lifeIcon = new Avalonia.Controls.Shapes.Ellipse
                    {
                        Width = 8,
                        Height = 8,
                        Fill = Brushes.LimeGreen
                    };
                    livesPanel.Children.Add(lifeIcon);
                }
                
                Canvas.SetLeft(livesPanel, X - 30);
                Canvas.SetTop(livesPanel, Y);
                canvas.Children.Add(livesPanel);
            }
        }

        private bool CheckCollision(GameObject a, GameObject b)
        {
            return a.X < b.X + b.Width &&
                   a.X + a.Width > b.X &&
                   a.Y < b.Y + b.Height &&
                   a.Y + a.Height > b.Y;
        }
    }
}