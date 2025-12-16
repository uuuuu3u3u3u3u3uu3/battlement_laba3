using System;

namespace BattleCity
{
    public class EnemyAI
    {
        private Random random = new Random();
        private int actionTimer = 0;
        private const int ACTION_INTERVAL = 30;
        private int currentDirection;
        private int directionChangeCounter = 0;
        private const int MAX_DIRECTION_CHANGE = 20;

        public void UpdateAI(Tank enemy, Map map)
        {
            if (enemy.IsDestroyed) return;

            actionTimer++;
            directionChangeCounter++;

            if (actionTimer >= ACTION_INTERVAL || directionChangeCounter >= MAX_DIRECTION_CHANGE)
            {
                actionTimer = 0;
                directionChangeCounter = 0;
                
                if (random.Next(0, 100) < 60)
                {
                    currentDirection = random.Next(0, 4);
                    enemy.Move(currentDirection, map);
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
            else
            {
                enemy.Move(currentDirection, map);
            }
            
            enemy.Update();
        }
    }
}