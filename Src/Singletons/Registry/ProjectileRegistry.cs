using Godot;
using Godot.Collections;
using SpaceRoguelike.Projectiles;

namespace SpaceRoguelike.Assets.Registry;

public class ProjectileRegistry: AssetRegistry<ProjectilePreset>
{
    public static ProjectileRegistry Instance { get; } = new();
    
    protected override ProjectilePreset[] InternalAssets { get; set; } =
    {
        new ProjectilePreset("basic_shell",
            homingStrength: 0.0f,
            acceleration: 0.0f
        )
    };

    public override void PostRegister()
    {
        var images = new Array<Image>();

        foreach (var asset in this.assets.Values)
        {
            asset.textureArrayIndex = images.Count;
            images.Add(asset.Texture2d.GetImage());
        }
        
        var projectileLookup = new Texture2DArray();
        projectileLookup._Images = images;
        
        
    }
}