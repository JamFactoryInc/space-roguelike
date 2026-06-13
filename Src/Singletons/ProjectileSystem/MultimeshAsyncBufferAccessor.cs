using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Godot;
using SpaceRoguelike.Projectiles;
using Vector2 = Godot.Vector2;
using Vector4 = System.Numerics.Vector4;

namespace SpaceRoguelike;



[StructLayout(LayoutKind.Sequential)]
struct TransformData
{
    public const int FLOAT_COUNT = 12;

    public float x_x;
    public float y_x;
    public float padding_1;
    public float origin_x;
    public float x_y;
    public float y_y;
    public float padding_2;
    public float origin_y;
    
    /// shader customData
    
    // index of the sample array 2d that holds our texture
    public float textureIndex;
    public float customData1;
    public float customData2;
    public float customData3;

    public TransformData(float textureIndex)
    {
        this.x_x = 1f;
        this.x_y = 0f;
        this.y_x = 0f;
        this.y_y = 1f;
        this.origin_x = 0f;
        this.origin_y = 0f;
        this.textureIndex = textureIndex;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private readonly float BasisDeterminant()
    {
        return x_x * y_y - x_y * y_x;
    }

    private readonly float XLen() => Mathf.Sqrt(x_x * x_x + x_y * x_y);
    private readonly float YLen() => Mathf.Sqrt(y_x * y_x + y_y * y_y);
    
    
    public void SetScale(Vector2 scale)
    {
        x_x *= scale.X;
        x_y *= scale.Y;
        y_x *= scale.X;
        y_y *= scale.Y;
        origin_x *= scale.X;
        origin_y *= scale.Y;
    }
    
    public void SetRotation(float angle)
    {
        var (sin, cos) = Mathf.SinCos(angle);

        x_x = sin;
        y_x = -cos;
        x_y = cos;
        y_y = sin;
    }
}

public class MultimeshAsyncBufferReader: AsyncBufferAccessor<ProjectilePreset>
{
    private readonly Rid multiMeshRid;
    
    private float[] multimeshBuffer = new float[TransformData.FLOAT_COUNT * 8];
    
    private readonly List<ProjectileIndex> projectilesQueuedForRemoval = new();

    public MultimeshAsyncBufferReader(
        SyncedBuffer<Vector4> positions,
        SyncedBuffer<Vector4> velocities
    ) : base(positions, velocities) {
        var meshRid = Root3d.Instance.Mesh.GetRid();

        multiMeshRid = RenderingServer.MultimeshCreate();
        RenderingServer.MultimeshSetMesh(multiMeshRid, meshRid);

        var multimeshInstance = RenderingServer.InstanceCreate();
        RenderingServer.InstanceSetBase(multimeshInstance, multiMeshRid);
        
        RenderingServer.InstanceSetScenario(multimeshInstance, Root3d.Instance.Scenario);
        
        RenderingServer.MultimeshSetVisibleInstances(multiMeshRid, -1);
    }

    private void EnsureCapacity(int minLength)
    {
        var minFloats = minLength * TransformData.FLOAT_COUNT;
        if (multimeshBuffer.Length >= minFloats) return;

        var newLen = Mathf.NearestPo2(minLength);
        Array.Resize(ref multimeshBuffer, newLen * TransformData.FLOAT_COUNT);
    }

    public unsafe void Render()
    {
        fixed (void* buffer = multimeshBuffer)
        {
            var transformPtr = (TransformData*)buffer;
            foreach (var projectile in this.projectilesQueuedForRemoval)
            {
                transformPtr[projectile.Index] = transformPtr[ProjectileIndex.LastIndex.Index];
            }

            if (this.projectilesQueuedForRemoval.Count != 0)
            {
                RenderingServer.MultimeshSetVisibleInstances(multiMeshRid, (int)ProjectileIndex.Length);
            }
            this.projectilesQueuedForRemoval.Clear();
        }
    }

    public override unsafe void Update(ref Vector4 deltaTimeVector)
    {
        if (ProjectileIndex.Length <= 0) return;
        
        this.positions.rwLock.EnterReadLock();

        // this.localPositionsCopy.EnsureCapacity((int)this.positions.Length);
        // this.localPositionsCopy.SetLength((int)this.positions.Length);
        // this.positions.AsSpan.CopyTo(this.localPositionsCopy.AsSpan);

        this.positions.rwLock.ExitReadLock();

        fixed (void* buffer = multimeshBuffer)
        {
            var transformPtr = (TransformData*)buffer;

            for (nuint i = 0; i < this.positions.Length;)
            {
                ref var posXs = ref this.positions[i];
                ref var velXs = ref this.velocities[i];
                
                var transformIndex = i * 2;

                ++i;
                
                ref var posYs = ref this.positions[i];
                ref var velYs = ref this.velocities[i];

                ++i;
                
                // rotation in direction of velocity
                var oppositeOverAdj = velXs / velYs;
                var angle = oppositeOverAdj.FastAtan();
                
                
                ref var transform1 = ref transformPtr[transformIndex];
                transform1.origin_x = posXs.X;
                transform1.origin_y = posYs.X;
                transform1.SetRotation(angle.X);

                ref var transform2 = ref transformPtr[++transformIndex];
                transform2.origin_x = posXs.Y;
                transform2.origin_y = posYs.Y;
                transform2.SetRotation(angle.Y);

                ref var transform3 = ref transformPtr[++transformIndex];
                transform3.origin_x = posXs.Z;
                transform3.origin_y = posYs.Z;
                transform3.SetRotation(angle.Z);

                ref var transform4 = ref transformPtr[++transformIndex];
                transform4.origin_x = posXs.W;
                transform4.origin_y = posYs.W;
                transform4.SetRotation(angle.W);
            }
        }

        RenderingServer.MultimeshAllocateData(
            multiMeshRid,
            this.multimeshBuffer.Length / TransformData.FLOAT_COUNT,
            RenderingServer.MultimeshTransformFormat.Transform2D,
            customDataFormat: true
        );
        RenderingServer.MultimeshSetBuffer(multiMeshRid, multimeshBuffer);
        RenderingServer.MultimeshSetVisibleInstances(multiMeshRid, (int)ProjectileIndex.Length);
    }

    public override unsafe void AddProjectile(ProjectileIndex projectileIndex, ProjectilePreset data)
    {
        this.EnsureCapacity((int)projectileIndex.Index + 1);
        fixed (void* buffer = multimeshBuffer)
        {
            var transformPtr = (TransformData*)buffer;
            ref var transform = ref transformPtr[projectileIndex.Index];
            transform = new TransformData(data.textureArrayIndex);
        }
    }

    public override void RemoveProjectile(ProjectileIndex projectileIndex)
    {
        this.projectilesQueuedForRemoval.Add(projectileIndex);
    }
}