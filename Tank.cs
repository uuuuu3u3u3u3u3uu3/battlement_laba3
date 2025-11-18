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
