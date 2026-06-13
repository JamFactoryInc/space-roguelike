using System.Collections.Generic;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Ships;

namespace SpaceRoguelike;



public class RunState
{
    private int money;
    private int level;
    
    private ShipGameState playerShipGameState;

    public void InitDefault()
    {
        var defaultShipPreset = ShipRegistry.Instance.GetAsset(AssetId.Base("corvette"))!;
        this.playerShipGameState = new ShipGameState(defaultShipPreset);

        money = 100;
        level = 1;
    }
}