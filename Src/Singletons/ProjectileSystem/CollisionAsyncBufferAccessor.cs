using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using SpaceRoguelike.Ships;
using Vector4 = System.Numerics.Vector4;

namespace SpaceRoguelike;

public class CollisionAsyncBufferAccessor: AsyncBufferAccessor<Nil>
{
    private readonly PhysicsDirectSpaceState3D directSpace;

    public CollisionAsyncBufferAccessor(
        SyncedBuffer<Vector4> positions,
        SyncedBuffer<Vector4> velocities
    ) : base(positions, velocities) {
        var world3d = Root3d.Instance.GetWorld3D();
        var physicsSpace3d = world3d.Space;

        directSpace = PhysicsServer3D.SpaceGetDirectState(physicsSpace3d);
    }

    // TODO: This is a bottleneck, and should be threaded, rate-limited, or migrated to c++
    private void CheckCollision(ProjectileIndex index, Vector3 from, Vector3 to, ref PhysicsRayQueryParameters3D query, ref Dictionary<ProjectileIndex, ShipNode> collisions)
    {
        query.SetFrom(from);
        query.SetTo(to);

        // TODO: this specifically is quite awful and should be migrated to a c++ process
        Godot.Collections.Dictionary collisionResult = directSpace.IntersectRay(query);
        if (collisionResult.Count == 0) return;
        
        var collidingNodePath = collisionResult["collider"].AsNodePath();
        var collidingNode = Root3d.Instance.GetNodeOrNull<ShipNode>(collidingNodePath);
            
        if (collidingNode == null) return;
        
        collisions[index] = collidingNode;
    }
    
    public override void Update(ref Vector4 deltaTimeVector)
    {
        var physicsQuery = new PhysicsRayQueryParameters3D();
        var collidingProjectiles = new Dictionary<ProjectileIndex, ShipNode>();
        
        this.positions.rwLock.EnterReadLock();

        for (nuint i = 0; i < this.positions.Length; i += 2)
        {
            ref var projectileXs = ref this.positions[i];
            ref var projectileYs = ref this.positions[i + 1];
            
            ref var velXs = ref this.positions[i];
            ref var velYs = ref this.positions[i + 1];

            var normalizedVelXs = velXs * deltaTimeVector;
            var normalizedVelYs = velYs * deltaTimeVector;

            var toPosXs = velXs + normalizedVelXs;
            var toPosYs = velXs + normalizedVelYs;

            var projectileIndex = i / 2;
            CheckCollision(
                new ProjectileIndex(projectileIndex),
                new Vector3(projectileXs.X, projectileYs.X, 0f),
                new Vector3(toPosXs.X, toPosYs.X, 0f),
                ref physicsQuery,
                ref collidingProjectiles
            );
            CheckCollision(
                new ProjectileIndex(++projectileIndex),
                new Vector3(projectileXs.Y, projectileYs.Y, 0f),
                new Vector3(toPosXs.Y, toPosYs.Y, 0f),
                ref physicsQuery,
                ref collidingProjectiles
            );
            CheckCollision(
                new ProjectileIndex(++projectileIndex),
                new Vector3(projectileXs.Z, projectileYs.Z, 0f),
                new Vector3(toPosXs.Z, toPosYs.Z, 0f),
                ref physicsQuery,
                ref collidingProjectiles
            );
            CheckCollision(
                new ProjectileIndex(++projectileIndex),
                new Vector3(projectileXs.W, projectileYs.W, 0f),
                new Vector3(toPosXs.W, toPosYs.W, 0f),
                ref physicsQuery,
                ref collidingProjectiles
            );
        }
        
        this.positions.rwLock.ExitReadLock();
        
        // TODO: do something with our collision results
        foreach (var (index, ship) in collidingProjectiles)
        {
            Debug.Log($"Projectile w/ index {index} hit {ship.Name} ");
        }
    }

    public override void AddProjectile(ProjectileIndex projectileIndex, Nil _)
    {
        
    }

    public override void RemoveProjectile(ProjectileIndex projectileIndex)
    {
        
    }
}