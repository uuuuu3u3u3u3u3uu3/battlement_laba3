using System.Collections.Generic;
using System.Linq;

namespace BattleCity
{
    public class CollisionManager
    {
        public bool CheckCollision(GameObject a, GameObject b)
        {
            return a.X < b.X + b.Width &&
                   a.X + a.Width > b.X &&
                   a.Y < b.Y + b.Height &&
                   a.Y + a.Height > b.Y;
        }

        public void HandleCollisions(List<GameObject> objects)
        {
            var bullets = objects.OfType<Bullet>().Where(b => b.IsActive).ToList();
            var walls = objects.OfType<Wall>().Where(w => w.IsActive).ToList();
            var tanks = objects.OfType<Tank>().Where(t => t.IsActive && !t.IsDestroyed).ToList();
            var bases = objects.OfType<Base>().Where(b => b.IsActive).ToList();

            foreach (var bullet in bullets)
            {
                foreach (var wall in walls)
                {
                    if (CheckCollision(bullet, wall))
                    {
                        bullet.IsActive = false;
                        if (wall.IsBreakable)
                        {
                            wall.IsActive = false;
                        }
                    }
                }
            }

            foreach (var bullet in bullets)
            {
                foreach (var tank in tanks)
                {
                    if (CheckCollision(bullet, tank) && bullet.IsPlayerBullet != tank.IsPlayer)
                    {
                        bullet.IsActive = false;
                        tank.TakeDamage();
                    }
                }
            }

            foreach (var bullet in bullets)
            {
                foreach (var baseObj in bases)
                {
                    if (CheckCollision(bullet, baseObj) && !baseObj.IsDestroyed)
                    {
                        bullet.IsActive = false;
                        baseObj.IsDestroyed = true;
                        baseObj.IsActive = false;
                    }
                }
            }

            for (int i = 0; i < bullets.Count; i++)
            {
                for (int j = i + 1; j < bullets.Count; j++)
                {
                    if (CheckCollision(bullets[i], bullets[j]) && 
                        bullets[i].IsPlayerBullet != bullets[j].IsPlayerBullet)
                    {
                        bullets[i].IsActive = false;
                        bullets[j].IsActive = false;
                    }
                }
            }
        }
    }
}