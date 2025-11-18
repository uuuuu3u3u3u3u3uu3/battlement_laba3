public abstract class GameObject
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public abstract void Update();
    public abstract void Draw();
}

public class Tank : GameObject
{
    public int Speed { get; set; }
    public int Direction { get; set; }
    public bool IsPlayer { get; set; }

    public void Move() { }
    public void Shoot() { }

    public override void Update() { }
    public override void Draw() { }
}


public class Wall : GameObject
{
    public bool IsBreakable { get; set; }

    public override void Update() { }
    public override void Draw() { }
}

public class Bullet : GameObject
{
    public int Speed { get; set; }
    public int Direction { get; set; }

    public override void Update() { }
    public override void Draw() { }
}

public class Base : GameObject
{
    public bool IsDestroyed { get; set; }

    public override void Update() { }
    public override void Draw() { }
}

