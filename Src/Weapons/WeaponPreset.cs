using Godot;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Projectiles;

namespace SpaceRoguelike.Weapons;

public record WeaponPreset: AssetPreset
{
    public override string AssetType => "Weapon";
    public override PackedScene NodePrefab { get; } = ResourceLoader.Load<PackedScene>("res://Scenes/weapon.tscn");

    public readonly WeaponSlotSize slotSize;
    public readonly float chargeSeconds;
    public readonly float reloadSeconds;
    public readonly int volleyCount;
    public readonly ProjectileType projectileType;

    public WeaponPreset(
        string id,
        WeaponSlotSize slotSize,
        float chargeSeconds,
        float reloadSeconds,
        ProjectileType projectileType,
        int volleyCount = 1
    ) : base(AssetId.Base(id))
    {
        this.slotSize = slotSize;
        this.chargeSeconds = chargeSeconds;
        this.reloadSeconds = reloadSeconds;
        this.projectileType = projectileType;
        this.volleyCount = volleyCount;
    }
}