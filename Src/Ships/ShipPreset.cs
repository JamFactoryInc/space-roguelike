using System;
using System.Collections.Generic;
using Godot;
using Godot.NativeInterop;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Weapons;

namespace SpaceRoguelike.Ships;

public record ShipPreset: AssetPreset
{
    public readonly WeaponSlotPreset[] weaponSlots;

    public override string AssetType => "Ship";

    public override PackedScene NodePrefab { get; } =
        ResourceLoader.Load<PackedScene>("res://Scenes/ship_node.tscn");

    private event Action<FireEventData> onFire;
    private event Action<ImpactEventData> onHitTarget;
    private event Action<ImpactEventData> onHitReceived;
    
    public ShipPreset
    (
        string id,
        WeaponSlotPreset[] weaponSlots
    ): base(AssetId.Base(id))
    {
        this.weaponSlots = weaponSlots;
    }

    public ShipPreset OnFire(Action<FireEventData> action)
    {
        onFire += action;
        return this;
    }
    
    public ShipPreset OnHitTarget(Action<ImpactEventData> action)
    {
        onHitTarget += action;
        return this;
    }
    
    public ShipPreset OnHitReceived(Action<ImpactEventData> action)
    {
        onHitReceived += action;
        return this;
    }
}