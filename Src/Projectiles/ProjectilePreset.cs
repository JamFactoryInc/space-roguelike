using Godot;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Weapons;

namespace SpaceRoguelike.Projectiles;

public record ProjectilePreset: AssetPreset
{
    public override string AssetType => "Projectile";
    public override PackedScene NodePrefab { get; }

    public int textureArrayIndex;
    
    // 0.0 - 1.0
    public float homingStrength;
    
    // 0.0 - 1.0
    public float acceleration;
    public ProjectileType projectileType;

    public ProjectilePreset(
        string id,
        float homingStrength,
        float acceleration
    ) : base(AssetId.Base(id))
    {
        this.homingStrength = homingStrength;
        this.acceleration = acceleration;
    }
}