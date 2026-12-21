using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RayData
{
    [SerializeField] CustomLineConfig _rayLineConfig;
    [SerializeField] RandomBetweenTwoConstants _lineDissapearSpeed;
    public CustomLineConfig RayLineConfig { get { return _rayLineConfig; } }
    public RandomBetweenTwoConstants LineDissapearSpeed { get { return _lineDissapearSpeed; } }

    public RayData(RayData original)
    {
        _rayLineConfig = original._rayLineConfig;
        _lineDissapearSpeed = original._lineDissapearSpeed;
    }
}
