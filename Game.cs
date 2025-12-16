using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;

namespace BattleCity
{
    public class Game
    {
        public Map Map { get; set; } = new Map();
        public Tank Player { get; set; }
        public List<Tank> Enemies { get; set; } = new List<Tank>();
        public CollisionManager CollisionManager { get; set; } = new CollisionManager();
        public EnemyAI EnemyAI { get; set; } = new EnemyAI();
        
        public bool IsGameOver { get; private set; }
        public bool IsLevelComplete { get; private set; }
        public string CurrentLevelName { get; private set; }

        public void Update()
        {
            if (IsGameOver || IsLevelComplete) return;

            Map.Update();
            
            foreach (var enemy in Enemies)
            {
                if (!enemy.IsDestroyed)
                {
                    EnemyAI.UpdateAI(enemy, Map);
                }
            }

            CollisionManager.HandleCollisions(Map.Objects);

            Map.Objects.RemoveAll(obj => !obj.IsActive);

            CheckGameState();
        }

        public void Draw(Canvas canvas)
        {
            Map.Draw(canvas);
        }

        public void HandlePlayerInput(int direction)
        {
            if (Player != null && !Player.IsDestroyed)
            {
                Player.Move(direction, Map);
            }
        }

        public void HandlePlayerShoot()
        {
            if (Player != null && !Player.IsDestroyed)
            {
                var bullet = Player.Shoot();
                if (bullet != null)
                {
                    Map.Objects.Add(bullet);
                }
            }
        }

        private void FindPlayerAndEnemies()
        {
            var player = Map.Objects.OfType<Tank>().FirstOrDefault(t => t.IsPlayer);
            if (player != null)
            {
                Player = player;
            }
            else
            {
                throw new System.InvalidOperationException("Player tank not found in map!");
            }
            
            Enemies = Map.Objects.OfType<Tank>().Where(t => !t.IsPlayer).ToList();
        }

        public void Start(int levelNumber)
        {
            Map = new Map();
            Map.LoadLevel(levelNumber);
            CurrentLevelName = Map.CurrentLevelName;
            FindPlayerAndEnemies();
            IsGameOver = false;
            IsLevelComplete = false;
        }

        public void StartCustomLevel(string fileName)
        {
            Map = new Map();
            Map.LoadCustomLevel(fileName);
            CurrentLevelName = Map.CurrentLevelName;
            FindPlayerAndEnemies();
            IsGameOver = false;
            IsLevelComplete = false;
        }

        private void CheckGameState()
        {
            if (Player == null || Player.IsDestroyed)
            {
                IsGameOver = true;
                return;
            }

            if (Map.PlayerBase != null && Map.PlayerBase.IsDestroyed)
            {
                IsGameOver = true;
                return;
            }

            if (!Enemies.Any(e => !e.IsDestroyed))
            {
                IsLevelComplete = true;
            }
        }
    }
}