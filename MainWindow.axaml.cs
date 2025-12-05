using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using System;
using System.Collections.Generic;
using System.Timers;

namespace BattleCity
{
    public partial class MainWindow : Window
    {
        private Game game;
        private Timer gameTimer;
        private Dictionary<Key, bool> keyStates = new Dictionary<Key, bool>();
        private Canvas canvas;
        
        public MainWindow()
        {
            Width = 13 * 32 + 16;
            Height = 13 * 32 + 39;
            Title = "Battle City";
            
            canvas = new Canvas
            {
                Width = 13 * 32,
                Height = 13 * 32,
                Background = Avalonia.Media.Brushes.Black
            };
            
            Content = canvas;
            
            game = new Game();
            game.Start();
            
            InitializeKeyStates();
            
            gameTimer = new Timer(16);
            gameTimer.Elapsed += (s, e) => UpdateGame();
            gameTimer.Start();
            
            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;
            
            RenderGame();
        }
        
        private void InitializeKeyStates()
        {
            var keys = new[] { Key.Up, Key.Down, Key.Left, Key.Right, Key.Space };
            foreach (var key in keys)
            {
                keyStates[key] = false;
            }
        }
        
        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (keyStates.ContainsKey(e.Key))
            {
                keyStates[e.Key] = true;
            }
        }
        
        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            if (keyStates.ContainsKey(e.Key))
            {
                keyStates[e.Key] = false;
                
                if (e.Key == Key.Space)
                {
                    game.HandlePlayerShoot();
                }
            }
        }
        
        private void UpdateGame()
        {
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (game.IsGameOver || game.IsLevelComplete)
                {
                    gameTimer.Stop();
                    return;
                }
                
                if (keyStates[Key.Up]) game.HandlePlayerInput(0);
                if (keyStates[Key.Right]) game.HandlePlayerInput(1);
                if (keyStates[Key.Down]) game.HandlePlayerInput(2);
                if (keyStates[Key.Left]) game.HandlePlayerInput(3);
                
                game.Update();
                RenderGame();
            });
        }
        
        private void RenderGame()
        {
            canvas.Children.Clear();
            game.Draw(canvas);
            
            if (game.IsGameOver)
            {
                var textBlock = new TextBlock
                {
                    Text = "GAME OVER",
                    Foreground = Avalonia.Media.Brushes.Red,
                    FontSize = 24
                };
                Canvas.SetLeft(textBlock, 13 * 32 / 2 - 80);
                Canvas.SetTop(textBlock, 13 * 32 / 2 - 15);
                canvas.Children.Add(textBlock);
            }
            else if (game.IsLevelComplete)
            {
                var textBlock = new TextBlock
                {
                    Text = "LEVEL COMPLETE!",
                    Foreground = Avalonia.Media.Brushes.Green,
                    FontSize = 24
                };
                Canvas.SetLeft(textBlock, 13 * 32 / 2 - 120);
                Canvas.SetTop(textBlock, 13 * 32 / 2 - 15);
                canvas.Children.Add(textBlock);
            }
        }
    }
}