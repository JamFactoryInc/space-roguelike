using Godot;

namespace SpaceRoguelike.HybridEntity;

public class BaseHybridEntity(EntityRids entityRids)
{

    protected Vector2 LinearVelocity
    {
        set => PhysicsServer2D.BodySetState(entityRids.PhysicsRid, PhysicsServer2D.BodyState.LinearVelocity, value);
        get => PhysicsServer2D.BodyGetState(entityRids.PhysicsRid, PhysicsServer2D.BodyState.LinearVelocity).AsVector2();
    }

    protected double AngularVelocity
    {
        set => PhysicsServer2D.BodySetState(entityRids.PhysicsRid, PhysicsServer2D.BodyState.AngularVelocity, value);
        get => PhysicsServer2D.BodyGetState(entityRids.PhysicsRid, PhysicsServer2D.BodyState.AngularVelocity).AsDouble();
    }
    
    protected virtual Transform2D Transform
    {
        set => PhysicsServer2D.BodySetState(entityRids.PhysicsRid, PhysicsServer2D.BodyState.Transform, value);
        get => PhysicsServer2D.BodyGetState(entityRids.PhysicsRid, PhysicsServer2D.BodyState.Transform).AsTransform2D();
    }

    public virtual void PhysicsProcess()
    {
        
    }
    
    public virtual void RenderProcess()
    {
        
    }
    
}