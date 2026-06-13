using Godot;
using SpaceRoguelike.Assets;
using SpaceRoguelike.Assets.Registry;
using SpaceRoguelike.Ships;

namespace SpaceRoguelike;

public partial class ShipDisplay: SubViewport
{
	public static ShipDisplay Instance { get; private set; } = null!;

	private Window window = null!;
	private Viewport windowViewport = null!;
	
	public TextureRect RenderTex { get; private set; } = null!;
	
	public Vector3 MousePos { get; private set; }

	private Vector2 localMousePos = new();
	
	public override void _Ready()
	{

		var shipPreset = ShipRegistry.Instance.GetAsset(AssetId.Base("corvette"))!;
		var shipGameState = new ShipGameState(shipPreset);

		var weaponPreset = WeaponRegistry.Instance.GetAsset(AssetId.Base("gun"))!;
		
		Debug.Log("Spawning ship in subviewport");
		shipGameState.Spawn(this);
		
		shipGameState.AddWeapon(weaponPreset, 0);

		window = GetWindow();
		windowViewport = GetParent().GetViewport();
		RenderTex = (TextureRect) GetParent().FindChild("ShipDisplay");
		RenderTex.GuiInput += inputEvent =>
		{
			if (inputEvent is InputEventMouseMotion mouseEvent)
			{
				localMousePos = mouseEvent.GetPosition();
			}
		};

		Instance = this;
	}

	public override void _Process(double delta)
	{
		var scaleRatio = window.Size / windowViewport.GetVisibleRect().Size;
		this.Size = (Vector2I) (RenderTex.Size * scaleRatio);
		
		var camera = GetCamera3D();
		var renderTex = RenderTex;
		var mousePos = (localMousePos / renderTex.Size);
		var aspect = renderTex.Size.Y / renderTex.Size.X;
		mousePos -= new Vector2(0.5f, 0.5f);
		mousePos *= new Vector2(camera.Size, -camera.Size * aspect);
		MousePos = new Vector3(mousePos.X, mousePos.Y, 0f);
	}
}
