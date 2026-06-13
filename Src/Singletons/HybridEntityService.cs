using System.Collections.Generic;
using Godot;
using SpaceRoguelike.HybridEntity;

namespace SpaceRoguelike;

public record struct EntityRids(
    Rid PhysicsRid,
    Rid RenderRid
);

public partial class HybridEntityService: Node2D
{
    private readonly List<BaseHybridEntity> entities = new();
    
    private Rid spaceRid;
    private Rid circleShapeRid;
    private PhysicsDirectSpaceState2D directSpace = null!;

    private Rid CreateRenderComponent()
    {
        var instanceRid = RenderingServer.InstanceCreate();
        RenderingServer.InstanceSetScenario(instanceRid, Root3d.Instance.Scenario);
        RenderingServer.InstanceSetBase(instanceRid, Root3d.Instance.Mesh.GetRid());
        return instanceRid;
    }
    
    private Rid CreatePhysicsComponent()
    {
        var bodyRid = PhysicsServer2D.BodyCreate();
        PhysicsServer2D.BodySetSpace(bodyRid, spaceRid);
        PhysicsServer2D.BodyAddShape(bodyRid, circleShapeRid);
        PhysicsServer2D.BodySetMode(bodyRid, PhysicsServer2D.BodyMode.Kinematic);
        return bodyRid;
    }
    
    public EntityRids CreateEntityRids() => new (
        CreatePhysicsComponent(),
        CreateRenderComponent()
    );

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
        foreach (var entity in entities)
        {
            entity.PhysicsProcess();
        }
    }

    public override void _Process(double delta)
    {
        foreach (var entity in entities)
        {
            entity.RenderProcess();
        }
    }
}