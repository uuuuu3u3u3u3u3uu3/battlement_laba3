using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Layout;
using System;
using System.Collections.Generic;
using System.Timers;

namespace BattleCity
{
    public partial class MainWindow : Window
    {
        private Game? game;
        private Timer? gameTimer;
        private Dictionary<Key, bool> keyStates = new Dictionary<Key, bool>();
        private Canvas? canvas;
        private int level;
        private string? customLevelFileName;
        private bool isPaused = false;
        private Grid? pauseMenu;
        
        public MainWindow(int level = 1)
        {
            this.level = level;
            customLevelFileName = null;
            InitializeWindow();
        }
        
        public MainWindow(string fileName)
        {
            this.level = 0;
            customLevelFileName = fileName;
            InitializeWindow();
        }
        
        private void InitializeWindow()
        {
            InitializeComponent();
            
            Width = 13 * 32 + 16;
            Height = 13 * 32 + 39;
            
            if (customLevelFileName != null)
            {
                Title = $"Battle City - {customLevelFileName}";
            }
            else
            {
                Title = $"Battle City - Уровень {level}";
            }
            
            var mainGrid = new Grid();
            
            canvas = new Canvas
            {
                Width = 13 * 32,
                Height = 13 * 32,
                Background = Brushes.Black
            };
            
            pauseMenu = CreatePauseMenu();
            pauseMenu.IsVisible = false;
            
            mainGrid.Children.Add(canvas);
            mainGrid.Children.Add(pauseMenu);
            
            Content = mainGrid;
            
            game = new Game();
            
            if (customLevelFileName != null)
            {
                game.StartCustomLevel(customLevelFileName);
            }
            else
            {
                game.Start(level);
            }
            
            InitializeKeyStates();
            
            gameTimer = new Timer(16);
            gameTimer.Elapsed += (s, e) => UpdateGame();
            gameTimer.Start();
            
            KeyDown += OnKeyDown;
            KeyUp += OnKeyUp;
            
            RenderGame();
        }
        
        private Grid CreatePauseMenu()
        {
            var grid = new Grid
            {
                Width = 13 * 32,
                Height = 13 * 32,
                Background = new SolidColorBrush(Color.FromArgb(180, 0, 0, 0))
            };
            
            var panel = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Spacing = 20
            };
            
            var title = new TextBlock
            {
                Text = "ПАУЗА",
                FontSize = 32,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.Yellow,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            
            var resumeButton = new Button
            {
                Content = "ПРОДОЛЖИТЬ",
                Width = 200,
                Height = 40,
                FontSize = 16,
                Background = Brushes.DarkGreen,
                Foreground = Brushes.White,
                BorderBrush = Brushes.Gold,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(5)
            };
            
            var restartButton = new Button
            {
                Content = "ЗАНОВО",
                Width = 200,
                Height = 40,
                FontSize = 16,
                Background = Brushes.DarkBlue,
                Foreground = Brushes.White,
                BorderBrush = Brushes.LightBlue,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(5)
            };
            
            var menuButton = new Button
            {
                Content = "ГЛАВНОЕ МЕНЮ",
                Width = 200,
                Height = 40,
                FontSize = 16,
                Background = Brushes.DarkRed,
                Foreground = Brushes.White,
                BorderBrush = Brushes.Red,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(5)
            };
            
            resumeButton.Click += (s, e) => TogglePause();
            restartButton.Click += (s, e) => RestartGame();
            menuButton.Click += (s, e) => ReturnToMenu();
            
            panel.Children.Add(title);
            panel.Children.Add(resumeButton);
            panel.Children.Add(restartButton);
            panel.Children.Add(menuButton);
            
            grid.Children.Add(panel);
            
            return grid;
        }
        
        private Grid CreateGameOverMenu(bool isWin)
        {
            var grid = new Grid
            {
                Width = 13 * 32,
                Height = 13 * 32,
                Background = new SolidColorBrush(Color.FromArgb(200, 0, 0, 0))
            };
            
            var panel = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Spacing = 20
            };
            
            var title = new TextBlock
            {
                Text = isWin ? "ПОБЕДА!" : "ВЫ ПРОИГРАЛИ",
                FontSize = 32,
                FontWeight = FontWeight.Bold,
                Foreground = isWin ? Brushes.Green : Brushes.Red,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            
            var restartButton = new Button
            {
                Content = "ЗАНОВО",
                Width = 200,
                Height = 40,
                FontSize = 16,
                Background = Brushes.DarkBlue,
                Foreground = Brushes.White,
                BorderBrush = Brushes.LightBlue,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(5)
            };
            
            var menuButton = new Button
            {
                Content = "ГЛАВНОЕ МЕНЮ",
                Width = 200,
                Height = 40,
                FontSize = 16,
                Background = Brushes.DarkRed,
                Foreground = Brushes.White,
                BorderBrush = Brushes.Red,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(5)
            };
            
            restartButton.Click += (s, e) => RestartGame();
            menuButton.Click += (s, e) => ReturnToMenu();
            
            panel.Children.Add(title);
            panel.Children.Add(restartButton);
            panel.Children.Add(menuButton);
            
            grid.Children.Add(panel);
            
            return grid;
        }
        
        private void TogglePause()
        {
            isPaused = !isPaused;
            
            if (pauseMenu != null)
            {
                pauseMenu.IsVisible = isPaused;
            }
            
            if (isPaused)
            {
                gameTimer?.Stop();
            }
            else
            {
                gameTimer?.Start();
            }
        }
        
        private void RestartGame()
        {
            if (customLevelFileName != null)
            {
                var gameWindow = new MainWindow(customLevelFileName);
                gameWindow.Show();
            }
            else
            {
                var gameWindow = new MainWindow(level);
                gameWindow.Show();
            }
            this.Close();
        }
        
        private void ReturnToMenu()
        {
            var mainMenu = new MainMenu();
            mainMenu.Show();
            this.Close();
        }
        
        private void InitializeKeyStates()
        {
            var keys = new[] { Key.Up, Key.Down, Key.Left, Key.Right, Key.Space, Key.Escape };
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
                
                if (e.Key == Key.Escape)
                {
                    TogglePause();
                }
            }
        }
        
        private void OnKeyUp(object? sender, KeyEventArgs e)
        {
            if (keyStates.ContainsKey(e.Key))
            {
                keyStates[e.Key] = false;
                
                if (e.Key == Key.Space && !isPaused)
                {
                    game?.HandlePlayerShoot();
                }
            }
        }
        
        private void UpdateGame()
        {
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                if (game == null || isPaused || game.IsGameOver || game.IsLevelComplete)
                {
                    if (game != null && (game.IsGameOver || game.IsLevelComplete))
                    {
                        gameTimer?.Stop();
                        ShowGameOverMenu(game.IsLevelComplete);
                    }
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
            canvas?.Children.Clear();
            game?.Draw(canvas!);
        }
        
        private void ShowGameOverMenu(bool isWin)
        {
            var gameOverMenu = CreateGameOverMenu(isWin);
            
            var mainGrid = Content as Grid;
            if (mainGrid != null)
            {
                if (pauseMenu != null && mainGrid.Children.Contains(pauseMenu))
                {
                    mainGrid.Children.Remove(pauseMenu);
                }
                mainGrid.Children.Add(gameOverMenu);
            }
        }
    }
}