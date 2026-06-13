using System.Collections.Generic;
using Godot;

namespace SpaceRoguelike;

public partial class CollisionSystem: Node2D
{
    private Rid spaceRid;
    private Rid circleShapeRid;
    private PhysicsDirectSpaceState2D directSpace = null!;
    private readonly Dictionary<Node3D, Rid> colliders = new();

    public override void _Ready()
    {
        var world2d = this.GetWorld2D();
        spaceRid = world2d.Space;

        directSpace = PhysicsServer2D.SpaceGetDirectState(spaceRid);
        circleShapeRid = PhysicsServer2D.CircleShapeCreate();
        PhysicsServer2D.ShapeSetData(circleShapeRid, 1f);
    }

    public override void _PhysicsProcess(double delta)
    {
        foreach (var (node, rid) in colliders)
        {
            PhysicsServer2D.BodySetShapeTransform(rid, 0, new Transform2D(0, new Vector2()));
        }
    }

    public void Add(Node3D spaceObject)
    {
        var rid = PhysicsServer2D.BodyCreate();
        PhysicsServer2D.BodySetSpace(rid, spaceRid);
        
        // TODO: add something to match the collider to the ship in question
        
        
        
        
    }
    
    public void Remove(Node3D spaceObject)
    {
        colliders.Remove(spaceObject, out var removedRid);
            
        PhysicsServer2D.FreeRid(removedRid);
    }
        
}