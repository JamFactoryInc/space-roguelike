using Godot;
using System;

public partial class Root3d : Node3D
{
    public static Root3d Instance { get; private set; } = null!;

    public Mesh Mesh { get; private set; } = null!;
    public World3D World { get; private set; } = null!;
    public Rid Scenario { get; private set; }

    public override void _EnterTree()
    {
        Instance = this;
        Mesh = ((MeshInstance3D)Instance.FindChild("ProjectileMesh")).Mesh;
        World = this.GetWorld3D();
        Scenario = World.Scenario;
    }
}
