using Godot;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Projectiles;
using SpaceRoguelike.Ships;

namespace SpaceRoguelike.Weapons;

public partial class WeaponNode: MeshInstance3D, IGameAssetNode<WeaponPreset>
{
    public WeaponPreset AssetPreset { get; set; }
    private WeaponSlotPreset slotPreset;
    private ProjectilePreset projectilePreset;
    
    private ShaderMaterial shaderMaterial = null!;
    
    private Vector3 globalFiringVector = Vector3.Up;
    private float rotation2d = 0f;
    
    private long lastFiredTick = 0;
    private int volleyCount = 0;

    public override void _Ready()
    {
        this.MaterialOverride = (ShaderMaterial) this.MaterialOverride.Duplicate();
        this.shaderMaterial = (ShaderMaterial) this.MaterialOverride;

        var weaponTex = AssetPreset.TextureArray;
        shaderMaterial.SetShaderParameter("layerCount", weaponTex.GetLayers());
        shaderMaterial.SetShaderParameter("textureLayers", weaponTex);
        shaderMaterial.SetShaderParameter("lateralOffset", 0.1f);
        this.Position = new Vector3(0.1f, 0f, 0f);
    }
    
    public void Initialize(WeaponPreset weaponPreset, WeaponSlotPreset weaponSlotPreset)
    {
        this.slotPreset = weaponSlotPreset;
        AssetPreset = weaponPreset;
    }
    
    public void Update(Vector3 targetGlobalPos, float roll, float deltaTime)
    {
        const float maxRotationSpeed = 10f;
        const float rotationAccelerationMult = 4f;
        
        var vectorToTarget = (targetGlobalPos - this.GlobalPosition).Normalized();
        var angleDelta = this.globalFiringVector.SignedAngleTo(vectorToTarget, Vector3.Back);
		
        var rotationSpeed = Mathf.Sqrt(Mathf.Abs(angleDelta)) * Mathf.Sign(angleDelta) * rotationAccelerationMult;
        var clampedRotationSpeed = rotationSpeed.ClampMagnitude(maxRotationSpeed);
        var rotationStep = deltaTime * clampedRotationSpeed;

        this.rotation2d += rotationStep;
        this.globalFiringVector = ToGlobal(Vector3.Up).Rotated(Vector3.Back, this.rotation2d);
        
        shaderMaterial.SetShaderParameter("rotation", this.rotation2d);
        shaderMaterial.SetShaderParameter("roll", roll);
    }
}