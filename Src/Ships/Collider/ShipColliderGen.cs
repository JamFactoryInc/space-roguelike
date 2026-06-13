using System;
using System.Collections;
using Godot;

namespace SpaceRoguelike.Ships.Collider;

/// <summary>
/// Creates a ShipCollider from a squashed image array
/// </summary>
public class ShipColliderGen
{
    public void Generate(Texture2DArray texLayers)
    {
        var images = texLayers._Images;
        var imageCount = texLayers.GetLayers();
        if (imageCount == 0)
        {
            throw new Exception($"Cannot generate collider from empty image");
        }

        var imageDimensions = images[0].GetSize();
        var imageFormat = images[0].GetFormat();

        if (imageFormat != Image.Format.Rgba8)
        {
            throw new Exception($"Illegal image format {imageFormat}");
        }

        var silhouette = new byte[imageDimensions.X * imageDimensions.Y];
        
        foreach (var image in images)
        {
            var imageData = image.GetData();
            for (int y = 0; y < imageDimensions.Y; ++y)
            {
                for (int x = 0; x < imageDimensions.X; ++x)
                {
                    var index = y * imageDimensions.X + x;
                    var alphaChannelIndex = y * imageDimensions.X * 4 + x * 4;
                    silhouette[index] = (byte)(imageData[alphaChannelIndex] == 0 ? 0 : 1);
                }
            }
        }
        
        
        
    }
}