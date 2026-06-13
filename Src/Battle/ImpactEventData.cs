using SpaceRoguelike.Projectiles;
using SpaceRoguelike.Ships;

namespace SpaceRoguelike;

public record struct ImpactEventData(
    ProjectileEventData Projectile,
    ShipNode ImpactedShip
);