using SpaceRoguelike.Projectiles;
using SpaceRoguelike.Weapons;

namespace SpaceRoguelike;

public record struct FireEventData(
    ProjectileEventData Projectile,
    int WeaponIndex
)
{
    public WeaponNode? Weapon => this.Projectile.Origin.Weapons[this.WeaponIndex];
}
