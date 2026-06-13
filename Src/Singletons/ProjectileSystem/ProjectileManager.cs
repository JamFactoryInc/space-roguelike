using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;
using Godot;
using Godot.Collections;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Assets.Registry;
using SpaceRoguelike.Projectiles;
using Vector2 = Godot.Vector2;
using Vector4 = System.Numerics.Vector4;

namespace SpaceRoguelike;

public readonly record struct ProjectileId(nuint Id)
{
    private static readonly Stack<ProjectileId> AVAILABLE_IDS = new();
    private static nuint idCounter = 0;

    // outs a unique index, and returns whether a realloc is necessary
    public static void Unique(out ProjectileId index)
    {
        if (!AVAILABLE_IDS.TryPop(out index))
        {
            index = new ProjectileId(++idCounter);
        }
    }
    
    public void Free()
    {
        AVAILABLE_IDS.Push(this);
    }
}

public readonly record struct ProjectileIndex(ulong Index)
{
    private static ulong indexCounter = 0;

    private static ulong capacity = 64;
    public static ulong Capacity
    {
        get => Interlocked.Read(ref capacity);
        private set => Interlocked.Exchange(ref capacity, value);
    }

    // increments the index counter, and returns whether a realloc is necessary
    private static bool IncIndex(out ProjectileIndex index)
    {
        index = new ProjectileIndex(indexCounter++);
        if (indexCounter <= Capacity) return false;
        
        Capacity *= 2;
        return true;

    }

    // outs a unique index, and returns whether a realloc is necessary
    public static bool Unique(out ProjectileIndex index)
    {
        return IncIndex(out index);
    }

    public static ProjectileIndex LastIndex => new (indexCounter - 1);
    public static ulong Length => indexCounter;
    
    public void Free()
    {
        --indexCounter;
    }
}

public partial class ProjectileManager: Node
{
    private const uint DEFAULT_PROJECTILE_TTL = 30;
    
    private List<ProjectilePreset> projectilePresetLookup = new ();

    private readonly System.Collections.Generic.Dictionary<ProjectileId, ProjectileIndex> idToIndex = new();
    private readonly SyncedBuffer<ProjectileId> indexToId = new();

    private PhysicsAsyncBufferAccessor kinematicPhysics = null!;
    private CollisionAsyncBufferAccessor collisionChecker = null!;
    private MultimeshAsyncBufferReader multimeshManager = null!;
    
    private readonly SyncedBuffer<uint> projectileTicksLeft = new();
    private readonly SyncedBuffer<Vector4> positions = new();
    private readonly SyncedBuffer<Vector4> velocities = new();
    
    public override void _Ready()
    {
        kinematicPhysics = new(positions, velocities);
        collisionChecker = new(positions, velocities);
        multimeshManager = new(positions, velocities);
    }

    public override void _Process(double _)
    {
        multimeshManager.Render();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("Fire"))
        {
            Debug.Log("Fired!");
            int count = 100;
            float anglePerProjectile = Mathf.Tau / count;
            for (int i = 0; i < count; ++i)
            {
                CreateProjectile(AssetId.Base("basic_shell"), Vector2.Zero, (Vector2.One * 1f).Rotated(anglePerProjectile * i));
            }
            Debug.Log($"Total = {indexToId.Length}");
        }
    }
    

    public override void _PhysicsProcess(double delta)
    {
        var deltaTimeVector = new Vector4((float) delta);

        this.KillExpiredProjectiles();
        
        kinematicPhysics.Update(ref deltaTimeVector);
        collisionChecker.Update(ref deltaTimeVector);
        multimeshManager.Update(ref deltaTimeVector);
    }

    private void KillExpiredProjectiles()
    {
        var projectilesToKill = new List<ProjectileIndex>();
        for (nuint i = 0; i < projectileTicksLeft.Length; ++i)
        {
            
            if (--projectileTicksLeft[i] <= 0)
            {
                projectilesToKill.Add(new ProjectileIndex(i));
            }
        }
        
        for (int i = 0; i < projectilesToKill.Count; ++i)
        {
            DestroyProjectileInternal(projectilesToKill[i]);
        }
    }

    public ProjectileId CreateProjectile(AssetId projectileId, Vector2 position, Vector2 velocity)
    {
        ProjectileId.Unique(out var newId);
        ProjectileIndex.Unique(out var newIndex);
        
        this.idToIndex[newId] = newIndex;
        
        var len = (int)newIndex.Index + 1;
        
        this.indexToId.SetLength(len);
        this.indexToId.EnsureCapacity(len);
        this.indexToId[newIndex.Index] = newId;
        
        this.projectileTicksLeft.SetLength(len);
        this.projectileTicksLeft.EnsureCapacity(len);
        this.projectileTicksLeft[newIndex.Index] = DEFAULT_PROJECTILE_TTL;
        
        this.kinematicPhysics.AddProjectile(newIndex, new(position, velocity));
        this.multimeshManager.AddProjectile(newIndex, ProjectileRegistry.Instance.GetAsset(projectileId)!);
        this.collisionChecker.AddProjectile(newIndex, new());

        return newId;
    }

    private void DestroyProjectileInternal(ProjectileIndex projectileIndex)
    {
        var projectileId = indexToId[projectileIndex.Index];
        
        this.kinematicPhysics.RemoveProjectile(projectileIndex);
        this.multimeshManager.RemoveProjectile(projectileIndex);
        this.collisionChecker.RemoveProjectile(projectileIndex);
        
        idToIndex.Remove(projectileId);
        
        // the projectile we're swapping to fill the now-vacant position
        var tailIndex = ProjectileIndex.LastIndex;
        var tailId = indexToId[tailIndex.Index];

        ref ProjectileIndex vacantProjectileIndex = ref projectileIndex;

        if (projectileIndex.Index != indexToId.Length)
        {
            idToIndex[tailId] = vacantProjectileIndex;
        }
        
        indexToId.SwapRemoveFast(vacantProjectileIndex);
        projectileTicksLeft.SwapRemoveFast(vacantProjectileIndex);
        
        projectileIndex.Free();
        projectileId.Free();
    }

    public void DestroyProjectile(ProjectileId projectileId)
    {
        var index = idToIndex[projectileId];
        DestroyProjectileInternal(index);
    }
}