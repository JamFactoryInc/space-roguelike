using Godot;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Weapons;

namespace SpaceRoguelike.Ships;

public class ShipRegistry: AssetRegistry<ShipPreset>
{
    public static ShipRegistry Instance { get; } = new();
    
    protected override ShipPreset[] InternalAssets { get; set; } =
    {
        new ShipPreset("star_glider",
            weaponSlots: new []
            {
                new WeaponSlotPreset(WeaponSlotSize.Light, new(0f, 0f), layer: 0),
            }
        ).OnFire(data => Debug.Log($"Fired! {data}")),
        new ShipPreset("corvette",
            weaponSlots: new []
            { 
                new WeaponSlotPreset(WeaponSlotSize.Medium, new(0.1f, -0.1f), layer: 0),
            }
        ).OnFire(data => Debug.Log($"Fired! {data}"))
    };
}