using System.Threading;
using Godot;
using Godot.Collections;

namespace SpaceRoguelike.Assets;

public class TextureRegistry
{
    public static TextureRegistry Instance { get; } = new();

    private readonly System.Collections.Generic.Dictionary<AssetId, Texture> textureCache = new();

    public readonly Texture2D ERROR_TEX;
    public readonly TextureLayered ERROR_TEX_ARRAY;

    TextureRegistry()
    {
        ERROR_TEX = ResourceLoader.Load<CompressedTexture2D>("res://Assets/Sprites/tex_err.png");
        
        var errorTex2d = new Texture2DArray();
        var textures = new Array<Image>();
        textures.Add(ERROR_TEX.GetImage());
        errorTex2d._Images = textures;
        ERROR_TEX_ARRAY = errorTex2d;
    }

    public void PreloadTexture(AssetPreset assetPreset)
    {
        Debug.Log($"Preloading Texture {assetPreset.Id}");
        ResourceLoader.LoadThreadedRequest(assetPreset.ImagePath);
    }

    public Texture GetTexture(AssetPreset assetPreset)
    {
        if (textureCache.TryGetValue(assetPreset.Id, out Texture? texture))
        {
            return texture;
        }
        
        var path = assetPreset.ImagePath;
        var status = ResourceLoader.LoadThreadedGetStatus(path);
        while (status != ResourceLoader.ThreadLoadStatus.Loaded)
        {
            switch (status)
            {
                case ResourceLoader.ThreadLoadStatus.Failed:
                    Debug.Err($"Failed to load texture at {path}");
                    return ERROR_TEX;
                case ResourceLoader.ThreadLoadStatus.InvalidResource:
                    Debug.Err($"Attempted to load invalid texture at {path}");
                    return ERROR_TEX;
            }
            Thread.Sleep(1); 
            status = ResourceLoader.LoadThreadedGetStatus(path);
        }
        
        texture = (Texture) ResourceLoader.LoadThreadedGet(path);
        if (texture == null)
        {
            Debug.Err($"Failed to load texture at {path}");
            return ERROR_TEX;
        }
        Debug.Log($"Successfully loaded texture {path}");
        textureCache.Add(assetPreset.Id, texture);
        return texture;
    }
}