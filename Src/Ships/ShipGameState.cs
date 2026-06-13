using Godot;
using SpaceRoguelike.Weapons;

namespace SpaceRoguelike.Ships;

public class ShipGameState
{
    private ShipNode? shipNode = null;

    public readonly ShipPreset shipPreset;
    public readonly WeaponPreset?[] weaponPresets;

    public ShipGameState(ShipPreset shipPreset)
    {
        this.shipPreset = shipPreset;
        weaponPresets = new WeaponPreset[shipPreset.weaponSlots.Length];
    }

    private WeaponNode CreateAndInitializeWeapon(WeaponPreset weaponPreset, WeaponSlotPreset slotPreset)
    {
        var weaponNode = weaponPreset.NodePrefab.Instantiate<WeaponNode>()!;
        weaponNode.Initialize(weaponPreset, slotPreset);
        return weaponNode;
    }

    public void AddWeapon(WeaponPreset weaponPreset, int slotIndex)
    {
        if (shipNode == null) return;
        
        this.weaponPresets[slotIndex] = weaponPreset;
        var slotPreset = this.shipPreset.weaponSlots[slotIndex];
        
        var weaponNode = CreateAndInitializeWeapon(weaponPreset, slotPreset);
        
        shipNode?.AddWeapon(weaponNode, slotIndex);
    }

    public void Spawn(Node parentNode)
    {
        if (shipNode != null)
        {
            return;
        }

        shipNode = shipPreset.NodePrefab.Instantiate<ShipNode>()!;
        shipNode.Initialize(shipPreset);

        for (var i = 0; i < weaponPresets.Length; ++i)
        {
            var weaponPreset = weaponPresets[i];
            if (weaponPreset == null) continue;
            
            this.AddWeapon(weaponPreset, i);
        }
        
        parentNode.AddChild(shipNode);
    }

}