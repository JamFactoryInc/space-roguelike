using System;
using Godot;

namespace SpaceRoguelike.Assets;

public abstract record AssetPreset(AssetId Id)
{

    public abstract string AssetType { get; }
    public abstract PackedScene NodePrefab { get; }

    public string ImagePath => Id.IsBase
        ? $"res://Assets/Sprites/{AssetType}/{Id.Id}.png"
        : $"user://mods/{Id.Domain}/Sprites/{AssetType}/{Id.Id}.png";

    public TextureLayered TextureArray => (TextureLayered) TextureRegistry.Instance.GetTexture(this);
    public Texture2D Texture2d
    {
        get
        {
            var tex = TextureRegistry.Instance.GetTexture(this);
            if (tex is Texture2D tex2d)
            {
                return tex2d;
            }

            if (tex.GetInstanceId() == TextureRegistry.Instance.ERROR_TEX_ARRAY.GetInstanceId())
            {
                return TextureRegistry.Instance.ERROR_TEX;
            }

            throw new InvalidCastException();
        }
    }

    public static AssetPreset LoadAsset(AssetId id)
    {
        throw new NotImplementedException();
    }

    public IGameAssetNode GetWrapperNodeInstance()
    {
        var node = NodePrefab.Instantiate() as IGameAssetNode;
        var initialisedNode = node!.Init(this);
        return initialisedNode;
    }

}