using System;
using Godot;
using SpaceRoguelike.Assets;

namespace SpaceRoguelike.Weapons;

public enum WeaponSlotSize
{
    // Small arms for non-combat cruisers and personal craft
    Light,
    Medium,
    Heavy,
    // Fixed main guns on a capital cruiser or heavy combat vessel like a dreadnought or 
    Capital,
}

public class WeaponSlotPreset
{
    public readonly WeaponSlotSize slotSize;
    public readonly Vector2 position;
    public readonly int layer;


    // angle off forward axis in radians
    public readonly float localRotation;
    public readonly float rotationSpeed;

    public WeaponSlotPreset(
        WeaponSlotSize slotSize,
        Vector2 position,
        int layer,
        float localRotation = 0f,
        float rotationSpeed = 1f
    ) {
        this.slotSize = slotSize;
        this.position = position;
        this.layer = layer;
        this.localRotation = localRotation;
        this.rotationSpeed = rotationSpeed;
    }
}