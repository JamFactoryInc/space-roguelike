using System;
using System.Numerics;
using Godot;
using Vector4 = System.Numerics.Vector4;

namespace SpaceRoguelike;

public record struct Nil { };

public abstract class AsyncBufferAccessor<AddData>
{
    protected readonly SyncedBuffer<Vector4> positions;
    protected readonly SyncedBuffer<Vector4> velocities;

    public AsyncBufferAccessor(
        SyncedBuffer<Vector4> positions,
        SyncedBuffer<Vector4> velocities
    )
    {
        this.positions = positions;
        this.velocities = velocities;
    }
    
    public abstract void Update(ref Vector4 deltaTimeVector);

    public abstract void AddProjectile(ProjectileIndex projectileIndex, AddData data);
    public abstract void RemoveProjectile(ProjectileIndex projectileIndex);

}

static class VectorExt
{
    public static ref float GetIndex(this ref Vector4 vec, ulong index) {
        switch (index)
        {
            case 0: return ref vec.X;
            case 1: return ref vec.Y;
            case 2: return ref vec.Z;
            case 3: return ref vec.W;
        }

        throw new IndexOutOfRangeException();
    }
    
    private const float PI_OVER_2 = Mathf.Pi / 2f;
    private const float THREE_HALVES = 1.5f;
    // clamping the input of FastAtan to +- MAX_ATAN_INPUT guarantees a non-NaN output bounded by +-pi/2
    private static readonly float MAX_ATAN_INPUT = Mathf.Sqrt(float.MaxValue) / 10f;
    private static readonly Vector4 MAX_ATAN_INPUT_VEC = new(MAX_ATAN_INPUT);
    private static readonly Vector4 MIN_ATAN_INPUT_VEC = -MAX_ATAN_INPUT_VEC;

    /// simd approximation of arctan
    public static Vector4 FastAtan(this ref Vector4 x)
    {
        var boundedX = Vector4.Clamp(x, MIN_ATAN_INPUT_VEC, MAX_ATAN_INPUT_VEC);
        var absX = Vector4.Abs(boundedX);
        var xSquared = boundedX * boundedX;
        var absXPlusOne = absX + Vector4.One;
        var numerator = (boundedX * PI_OVER_2) * absXPlusOne;
        var denominator = (absXPlusOne * THREE_HALVES) + xSquared;
        return numerator / denominator;
    }
}