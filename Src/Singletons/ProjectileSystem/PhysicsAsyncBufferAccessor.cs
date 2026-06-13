using System;
using Godot;
using Vector2 = Godot.Vector2;
using Vector4 = System.Numerics.Vector4;

namespace SpaceRoguelike;

public record struct NewProjectilePhysicsData(
    Vector2 Pos,
    Vector2 Vel
);

public class PhysicsAsyncBufferAccessor: AsyncBufferAccessor<NewProjectilePhysicsData>
{
    public PhysicsAsyncBufferAccessor(SyncedBuffer<Vector4> positions, SyncedBuffer<Vector4> velocities) : base(positions, velocities) { }

    public override void Update(ref Vector4 deltaTimeVector)
    {
        this.positions.rwLock.EnterWriteLock();
        
        for (nuint i = 0; i < this.positions.Length;)
        {
            ref var posXs = ref this.positions[i];
            ref var velXs = ref this.velocities[i];
            posXs += velXs * deltaTimeVector;

            ++i;
            
            ref var posYs = ref this.positions[i];
            ref var velYs = ref this.velocities[i];
            posYs += velYs * deltaTimeVector;
            
            ++i;
        }
        
        this.positions.rwLock.ExitWriteLock();
    }

    public override void AddProjectile(ProjectileIndex projectileIndex, NewProjectilePhysicsData data)
    {
        var (vectorPairIndex, indexWithinVector) = Math.DivRem(projectileIndex.Index, 4);
        var xVectorIndex = vectorPairIndex * 2;
        var yVectorIndex = xVectorIndex + 1;
        
        this.positions.rwLock.EnterWriteLock();
        
        // we have to append the vectors here to maintain the length
        var length = (int)yVectorIndex + 1;
        this.positions.SetLength(length);
        this.velocities.SetLength(length);
        
        this.positions.EnsureCapacity(length);
        this.velocities.EnsureCapacity(length);

        ref var posXVector = ref this.positions[xVectorIndex];
        ref var posYVector = ref this.positions[yVectorIndex];
        ref var velXVector = ref this.velocities[xVectorIndex];
        ref var velYVector = ref this.velocities[yVectorIndex];

        switch (indexWithinVector)
        {
            case 0:
                posXVector = new() { X = data.Pos.X, };
                posYVector = new() { X = data.Pos.Y, };
                velXVector = new() { X = data.Vel.X, };
                velYVector = new() { X = data.Vel.Y, };
                break;
            case 1:
                posXVector.Y = data.Pos.X;
                posYVector.Y = data.Pos.Y;
                velXVector.Y = data.Vel.X;
                velYVector.Y = data.Vel.Y;
                break;
            case 2:
                posXVector.Z = data.Pos.X;
                posYVector.Z = data.Pos.Y;
                velXVector.Z = data.Vel.X;
                velYVector.Z = data.Vel.Y;
                break;
            case 3:
                posXVector.W = data.Pos.X;
                posYVector.W = data.Pos.Y;
                velXVector.W = data.Vel.X;
                velYVector.W = data.Vel.Y;
                break;
        }
        
        this.positions.rwLock.ExitWriteLock();
    }

    public override void RemoveProjectile(ProjectileIndex projectileIndex)
    {
        this.positions.rwLock.EnterWriteLock();
        
        // removed values
        var (vectorPairIndexToRemove, indexWithinVectorToRemove) = Math.DivRem(projectileIndex.Index, 4);
        var xVectorIndexToRemove = vectorPairIndexToRemove * 2;
        var yVectorIndexToRemove = xVectorIndexToRemove + 1;

        ref float reassignedPosX = ref this.positions[xVectorIndexToRemove].GetIndex(indexWithinVectorToRemove);
        ref float reassignedPosY = ref this.positions[yVectorIndexToRemove].GetIndex(indexWithinVectorToRemove);
        ref float reassignedVelX = ref this.velocities[xVectorIndexToRemove].GetIndex(indexWithinVectorToRemove);
        ref float reassignedVelY = ref this.velocities[yVectorIndexToRemove].GetIndex(indexWithinVectorToRemove);
        
        // current last values
        var (vectorPairIndex, indexWithinVector) = Math.DivRem(ProjectileIndex.LastIndex.Index, 4);
        var xVectorIndex = vectorPairIndex * 2;
        var yVectorIndex = xVectorIndex + 1;
        
        reassignedPosX = this.positions[xVectorIndex].GetIndex(indexWithinVector);
        reassignedPosY = this.positions[yVectorIndex].GetIndex(indexWithinVector);
        reassignedVelX = this.velocities[xVectorIndex].GetIndex(indexWithinVector);
        reassignedVelY = this.velocities[yVectorIndex].GetIndex(indexWithinVector);
        
        
        this.positions.rwLock.ExitWriteLock();
    }
}