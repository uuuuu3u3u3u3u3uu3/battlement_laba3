using System.Collections.Generic;
using System.Linq;

public class Game
{
    public Map Map { get; set; }
    public Tank Player { get; set; }
    public List<Tank> Enemies { get; set; } = new List<Tank>();
    public CollisionManager CollisionManager { get; set; } = new CollisionManager();
    public EnemyAI EnemyAI { get; set; } = new EnemyAI();
    
    public bool IsGameOver { get; private set; }
    public bool IsLevelComplete { get; private set; }

    public void Start()
    {
        Map = new Map();
        Map.LoadLevel(1);
        FindPlayerAndEnemies();
        IsGameOver = false;
        IsLevelComplete = false;
    }

    public void Update()
    {
        if (IsGameOver || IsLevelComplete) return;

        Map.Update();
        
        foreach (var enemy in Enemies)
        {
            EnemyAI.UpdateAI(enemy, Map);
        }

        CollisionManager.HandleCollisions(Map.Objects);

        Map.Objects.RemoveAll(obj => !obj.IsActive);

        CheckGameState();
    }

    public void Draw()
    {
        Map.Draw();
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
        Player = Map.Objects.OfType<Tank>().FirstOrDefault(t => t.IsPlayer);
        Enemies = Map.Objects.OfType<Tank>().Where(t => !t.IsPlayer).ToList();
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