using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New LineData", menuName = "ScriptableObjects/LineData", order = 3)]
public class CustomLineData : ScriptableObject
{
    [SerializeField] CustomLineTileInfo _tileInfo;
    [SerializeField] Material _lineMaterial;
    [SerializeField] AnimationCurve _lineWidth;
    [SerializeField] float _lineWidthMultiplier;
    [SerializeField] int _lineRenderOffset;
    [SerializeField] CustomAnimation _lineStartPointAnimation;
    [SerializeField] CustomAnimation _lineEndPointAnimation;
    [SerializeReference] List<CustomLineModifierBase> _lineModifiers = new();

    public CustomLineTileInfo TileInfo { get { return _tileInfo; } }
    public Material LineMaterial { get { return _lineMaterial; } }
    public AnimationCurve LineWidth { get { return _lineWidth; } }
    public float LineWidthMultiplier { get { return _lineWidthMultiplier; } }
    public int LineRenderOffset {  get { return _lineRenderOffset; } }
    public CustomAnimation LineStartPointAnimation { get { return _lineStartPointAnimation; } }
    public CustomAnimation LineEndPointAnimation { get { return _lineEndPointAnimation; } }
    public List<CustomLineModifierBase> LineModifiers { get { return _lineModifiers; } set { _lineModifiers = value; } }
}
