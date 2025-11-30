using System.Collections.Generic;
using System.Linq;

public class Map
{
    public List<GameObject> Objects { get; set; } = new List<GameObject>();
    public Base PlayerBase { get; set; }
    public int Level { get; private set; } = 1;

    public void LoadLevel(int level)
    {
        Level = level;
        Objects.Clear();
        
        for (int i = 0; i < 13; i++)
        {
            Objects.Add(new Wall { X = i * 32, Y = 0, IsBreakable = false });
            Objects.Add(new Wall { X = i * 32, Y = 12 * 32, IsBreakable = false });
        }
        
        for (int i = 1; i < 12; i++)
        {
            Objects.Add(new Wall { X = 0, Y = i * 32, IsBreakable = false });
            Objects.Add(new Wall { X = 12 * 32, Y = i * 32, IsBreakable = false });
        }
        
        for (int i = 2; i < 6; i++)
        {
            Objects.Add(new Wall { X = i * 32, Y = 4 * 32, IsBreakable = true });
            Objects.Add(new Wall { X = i * 32, Y = 8 * 32, IsBreakable = true });
        }
        
        PlayerBase = new Base { X = 6 * 32, Y = 12 * 32 - 32, Width = 32, Height = 32 };
        Objects.Add(PlayerBase);
        
        var playerTank = new Tank 
        { 
            X = 5 * 32, 
            Y = 12 * 32 - 64, 
            IsPlayer = true,
            Direction = 0
        };
        Objects.Add(playerTank);
        
        for (int i = 0; i < 3; i++)
        {
            var enemyTank = new Tank 
            { 
                X = (2 + i * 3) * 32, 
                Y = 32, 
                IsPlayer = false,
                Direction = 2
            };
            Objects.Add(enemyTank);
        }
    }

    public void Update()
    {
        foreach (var obj in Objects.ToList())
        {
            if (obj.IsActive)
                obj.Update();
        }
    }

    public void Draw()
    {
        foreach (var obj in Objects)
        {
            if (obj.IsActive)
                obj.Draw();
        }
    }
}