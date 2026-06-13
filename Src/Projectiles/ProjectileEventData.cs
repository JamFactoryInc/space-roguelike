using SpaceRoguelike.Assets;
using SpaceRoguelike.Ships;

namespace SpaceRoguelike.Projectiles;

public record ProjectileEventData (
    ShipNode Origin,
    ShipNode Target,
    AssetId ProjectilePresetId
    ) {}