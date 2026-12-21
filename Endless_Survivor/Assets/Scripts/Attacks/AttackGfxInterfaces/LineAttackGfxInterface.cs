using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LineAttackGfxInterface : AttackGfxInterface
{
    [SerializeField] CustomLineConfig rayConfig;
    [SerializeField] RandomBetweenTwoConstants _lineDissapearSpeed;
    public void ApplyGfx(Vector2 lineStartPoint, Vector2 lineDir, float lineDist)
    {

    }
}
