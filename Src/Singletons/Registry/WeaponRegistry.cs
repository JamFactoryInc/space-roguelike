using SpaceRoguelike.Projectiles;
using SpaceRoguelike.Weapons;

namespace SpaceRoguelike.Assets.Registry;

public class WeaponRegistry: AssetRegistry<WeaponPreset>
{
    public static WeaponRegistry Instance { get; } = new();
    
    protected override WeaponPreset[] InternalAssets { get; set; } =
    {
        new WeaponPreset("gun",
            slotSize: WeaponSlotSize.Medium,
            chargeSeconds: 0f,
            reloadSeconds: 1f,
            projectileType: ProjectileType.Shell
        )
    };
}