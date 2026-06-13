using Godot;

namespace SpaceRoguelike;

public partial class BattleNode: Node3D
{
    public static BattleNode Instance { get; private set; } = null!;

    public void SpawnBody(float mass, Vector2 pos)
    {
		
    }
	
    public override void _PhysicsProcess(double delta)
    {
		
    }

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        
    }
}