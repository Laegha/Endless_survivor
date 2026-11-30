using System;
using System.Collections.Generic;
using System.IO.Pipes;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Test : MonoBehaviour
{
    [SerializeField] Sprite sprite;
    [SerializeField] Material material;
    [SerializeField] GameObject test;
    private void Start()
    {
        var tileObj = new GameObject("LineTile ");
        tileObj.transform.position = transform.position;
        tileObj.transform.rotation = Quaternion.Euler(0, 0, 0);

        tileObj.transform.localScale = Vector3.one;
        tileObj.transform.parent = transform;

        var tileRenderer = tileObj.AddComponent<SpriteRenderer>();
        tileRenderer.sprite = sprite;

        Material newTileMaterial = new(material);
        tileRenderer.material = newTileMaterial;
        newTileMaterial.SetFloat("_Angle", 0);
        newTileMaterial.SetFloat("_Threshold", 0);
    }
}