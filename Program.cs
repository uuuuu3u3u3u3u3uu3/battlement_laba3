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

public class Bullet : GameObject
{
    public int Speed { get; set; }
    public int Direction { get; set; }

    public override void Update() { }
    public override void Draw() { }
}

public class Wall : GameObject
{
    public bool IsBreakable { get; set; }

    public override void Update() { }
    public override void Draw() { }
}

public class Base : GameObject
{
    public bool IsDestroyed { get; set; }

    public override void Update() { }
    public override void Draw() { }
}

public class Map
{
    public List<GameObject> Objects { get; set; } = new List<GameObject>();

    public void LoadLevel(int level) { }
    public void Draw() { }
    public void Update() { }
}

public class CollisionManager
{
    public bool CheckCollision(GameObject a, GameObject b) => false;
    public void HandleCollisions(List<GameObject> objects) { }
}

public class EnemyAI
{
    public void UpdateAI(Tank enemy, Map map) { }
}

public class Game
{
    public Map Map { get; set; }
    public Tank Player { get; set; }
    public List<Tank> Enemies { get; set; }

    public void Start() { }
    public void Update() { }
    public void Draw() { }
}
