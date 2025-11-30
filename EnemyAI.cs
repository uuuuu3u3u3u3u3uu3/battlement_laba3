using System;

public class EnemyAI
{
    private Random random = new Random();
    private int actionTimer = 0;
    private const int ACTION_INTERVAL = 60;

    public void UpdateAI(Tank enemy, Map map)
    {
        if (enemy.IsDestroyed) return;

        actionTimer++;
        if (actionTimer >= ACTION_INTERVAL)
        {
            actionTimer = 0;
            
            if (random.Next(0, 100) < 70)
            {
                int newDirection = random.Next(0, 4);
                enemy.Move(newDirection, map);
            }
            else
            {
                var bullet = enemy.Shoot();
                if (bullet != null)
                {
                    map.Objects.Add(bullet);
                }
            }
        }
        
        enemy.Update();
    }
}