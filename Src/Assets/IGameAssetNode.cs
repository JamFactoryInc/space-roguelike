namespace SpaceRoguelike.Assets;

public interface IGameAssetNode
{
    IGameAssetNode<AssetType> Init<AssetType>(AssetType assetInstance) where AssetType : AssetPreset
    {
        var node = (IGameAssetNode<AssetType>) this;
        node.Initialize(assetInstance);
        return node;
    }
}

public interface IGameAssetNode<AssetType>: IGameAssetNode where AssetType: AssetPreset
{
    AssetType AssetPreset { get; set; }

    void Initialize(AssetType gameAsset)
    {
        this.AssetPreset = gameAsset;
    }
}