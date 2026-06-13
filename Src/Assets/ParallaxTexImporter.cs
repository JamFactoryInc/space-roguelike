using System;
using Godot;
using Godot.Collections;

namespace SpaceRoguelike.Assets;

public class ParallaxTexImporter
{
    public Texture2DArray Import(CompressedTexture2D spriteSheet)
    {
        var image = spriteSheet.GetImage();
        var dimensions = image.GetSize();
        var (frames, rem) = Math.DivRem(dimensions.Y, dimensions.X);
        if (rem != 0)
        {
            Debug.Err($"Texture {spriteSheet.GetLoadPath()} does not have a height divisible by its width, and will appear cropped");
        }

        var frameDimensions = new Vector2I(dimensions.X, dimensions.X);
        var imageArray = new Array<Image>();
        var atlasTexture = new AtlasTexture();
        
        var imageTex = ImageTexture.CreateFromImage(image); 
        
        for (int i = 0; i < frames; ++i)
        {
            var sprite = spriteSheet.GetImage();
            

        }
        
        
        
        var tex2d = new Texture2DArray();
        tex2d._Images = imageArray;

        return tex2d;
    }
}