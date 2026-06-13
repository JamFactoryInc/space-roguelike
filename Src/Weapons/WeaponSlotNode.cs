using Godot;
using SpaceRoguelike.Assets;

namespace SpaceRoguelike.Weapons;

public partial class WeaponSlotNode: Node2D
{
    public WeaponNode Weapon { get; private set; } = null!;
    
    public WeaponSlotPreset WeaponSlot { get; private set; } = null!;
    
    public void RotateTowards(Node2D target, double delta)
    {
        // var angleToTarget = this.GlobalPosition.AngleToPoint(target.GlobalPosition);
        // var angleToRotate = angleToTarget / (this.weaponSlot.rotationSpeed * (float) delta);
        // var effectiveAngleRange = this.weaponSlot.EffectiveAngleRange();
        // var cappedAngleToRotate = Mathf.Clamp(
        //     this.Rotation + angleToRotate,
        //     this.weaponSlot.localRotation - effectiveAngleRange,
        //     this.weaponSlot.localRotation + effectiveAngleRange
        // );
        // this.GlobalRotation += cappedAngleToRotate;
    }
}