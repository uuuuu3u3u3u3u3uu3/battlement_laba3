using System.Collections.Generic;
using System.Linq;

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
            if (CheckCollision(tempTank, wall))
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
            if (otherTank != this && !otherTank.IsDestroyed && 
                CheckCollision(tempTank, otherTank))
            {
                canMove = false;
                break;
            }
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
            Speed = 5
        };
        
        switch (Direction)
        {
            case 0: bullet.Y = Y - 8; break;
            case 1: bullet.X = X + Width; break;
            case 2: bullet.Y = Y + Height; break;
            case 3: bullet.X = X - 8; break;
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

    public override void Draw() { }

    private bool CheckCollision(GameObject a, GameObject b)
    {
        return a.X < b.X + b.Width &&
               a.X + a.Width > b.X &&
               a.Y < b.Y + b.Height &&
               a.Y + a.Height > b.Y;
    }
}