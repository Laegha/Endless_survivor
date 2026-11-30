using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class CustomLineModifierBase
{
    public static int maxStacks => 0;
    CustomLineInfo _lineInfo;
    Action _onStart;
    Action _onUpdate;

    public CustomLineInfo LineInfo { get { return _lineInfo; } }
    public Action OnStart { get { return _onStart; } set { _onStart = value; } }
    public Action OnUpdate { get { return _onUpdate; } set { _onUpdate = value; } }
    public virtual void CopyValues(CustomLineModifierBase original, CustomLineInfo lineXInfo)
    {
        _lineInfo = lineXInfo;
    }
}
