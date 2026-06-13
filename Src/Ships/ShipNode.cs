using System.Threading;
using Godot;
using Godot.Collections;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Assets.Registry;
using SpaceRoguelike.Weapons;

namespace SpaceRoguelike.Ships;

public partial class ShipNode: MeshInstance3D, IGameAssetNode<ShipPreset>
{
	public WeaponNode?[] Weapons { get; private set; } = { };
	public ShipGameState shipState;

	protected float roll = 0;
	
	private ShaderMaterial shaderMaterial;
	
	private float health;
	private float turnSpeed;
	private float acceleration;
	private Vector3 moveTarget = new();
	
	public ShipPreset AssetPreset { get; set; }

	public override void _Ready()
	{
		var parallaxMaterial = (ShaderMaterial) this.MaterialOverride.Duplicate();
		shaderMaterial = parallaxMaterial;
		this.MaterialOverride = parallaxMaterial;
		
		moveTarget = this.GlobalPosition;
		
		var shipTex = AssetPreset.TextureArray;
			
		shaderMaterial.SetShaderParameter("layerCount", shipTex.GetLayers());

	}
	
	public void Initialize(ShipPreset shipPreset) 
	{
		this.AssetPreset = shipPreset;
		
		
		shipState = new ShipGameState(shipPreset);
		
		var slots = shipPreset.weaponSlots;
		
		var weaponCount = slots.Length;
		Weapons = new WeaponNode?[weaponCount];
	}

	public void AddWeapon(WeaponNode weaponNode, int slotIndex)
	{
		this.Weapons[slotIndex] = weaponNode;
		this.AddChild(weaponNode);
	}

	
	
	public override void _Process(double delta)
	{
		const float maxRotationSpeed = 2f;
		const float maxRollValue = 0.5f;
		
		// speed at which the ship accelerates to the max rotation speed
		const float rotationAccelerationMult = 2f;
		// speed at which the ship leans into a turn
		const float rollSensitivity = 5f;

		float deltaTime = (float) delta;

		moveTarget = ShipDisplay.Instance.MousePos;

		var vectorToTarget = (this.moveTarget - this.GlobalPosition).Normalized();
		var angleDelta = ToGlobal(Vector3.Up).SignedAngleTo(vectorToTarget, Vector3.Back);
		
		var rotationSpeed = Mathf.Sqrt(Mathf.Abs(angleDelta)) * Mathf.Sign(angleDelta) * rotationAccelerationMult;
		var clampedRotationSpeed = rotationSpeed.ClampMagnitude(maxRotationSpeed);
		var rotationStep = deltaTime * clampedRotationSpeed;
		this.GlobalRotation = new Vector3(
			this.GlobalRotation.X,
			this.GlobalRotation.Y,
			this.GlobalRotation.Z + rotationStep
		);

		var targetRoll = -(clampedRotationSpeed / maxRotationSpeed) * maxRollValue;
		var rollDelta = targetRoll + this.roll;
		this.roll = (roll - rollDelta * deltaTime * rollSensitivity).ClampMagnitude(maxRollValue);

		foreach (var weaponNode in Weapons)
		{
			weaponNode?.Update(moveTarget, this.roll, deltaTime);
		}
		
		shaderMaterial.SetShaderParameter("roll", roll);
	}
}
