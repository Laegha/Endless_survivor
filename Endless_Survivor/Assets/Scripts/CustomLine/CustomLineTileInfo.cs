using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CustomLineTileInfo
{
    public Sprite tileSprite;
    public Color tileColor = Color.white;
    [Header("The size of the tile's transform")]
    [SerializeField] Vector2 tileSize = Vector2.one;
    [Header("Defines the orientation of the tiles based on the provided size")]
    [SerializeField] bool isVertical;
    public Vector2 tileSpriteSize
    {
        get
        {
            float height = tileSprite.texture.height;
            float width = tileSprite.texture.width;
            return new Vector2(width, height);
        }
    }
    public Vector2 tilePixelSize
    {
        get
        {
            return new(tileSpriteSize.x * tileSize.x, tileSpriteSize.y * tileSize.y);
        }
    }
    public Vector2 tileUnitSize
    {
        get
        {
            return new Vector2(tileSprite.texture.width, tileSprite.texture.height) / tileSprite.pixelsPerUnit;
        }
    }
    public Vector2 tileTransformSize
    {
        get
        {
            return tileSize;
        }
    }
    public float tileSpriteLength
    {
        get
        {
            return isVertical ? tileSpriteSize.x : tileSpriteSize.y;

        }
    }
    public float tileUnitLength
    {
        get
        {
            return isVertical ? tileUnitSize.x : tileUnitSize.y;

        }
    }
}
