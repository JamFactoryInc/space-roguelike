
using System.Collections.Generic;
using System.Linq;
using SpaceRoguelike.Assets.Registry;
using SpaceRoguelike.Ships;

namespace SpaceRoguelike.Assets;

public static class AssetRegistrar
{
    public static void InitRegistries()
    {
        ShipRegistry.Instance.Register(new ());
        ShipRegistry.Instance.PostRegister();
        
        WeaponRegistry.Instance.Register(new ());
        WeaponRegistry.Instance.PostRegister();
        
        ProjectileRegistry.Instance.Register(new ());
        ProjectileRegistry.Instance.PostRegister();
    }
}

public abstract class AssetRegistry<AssetType> where AssetType: AssetPreset
{
    protected Dictionary<AssetId, AssetType> assets = null!;
    private string registryName = "";
    
    public void Register(List<AssetType> externalAssets)
    {
        this.registryName = this.GetType().Name;
        Debug.Log($"Initializing {registryName}");
        assets = new IEnumerable<AssetType>[] {InternalAssets, externalAssets }
            .SelectMany(x => x)
            .Select(asset =>
            {
                TextureRegistry.Instance.PreloadTexture(asset);
                return asset;
            })
            .ToDictionary(
                asset => asset.Id,
                asset => asset
            );
    }

    public virtual void PostRegister()
    {
        
    }

    public AssetType? GetAsset(AssetId id)
    {
        if (assets.TryGetValue(id, out var asset))
        {
            return asset;
        }
        Debug.Err($"{registryName}: Unregistered asset was fetched: {id}");
        return null;
    }

    protected abstract AssetType[] InternalAssets { get; set; }

    protected AssetType? Find(AssetId assetId) => this.assets.GetValueOrDefault(assetId);
}