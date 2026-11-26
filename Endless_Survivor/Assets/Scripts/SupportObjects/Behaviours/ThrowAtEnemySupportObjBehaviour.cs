using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

[Serializable]
public class ThrowAtEnemySupportObjBehaviour : SupportObjectBehaviour
{
    new public static int maxStacks => 1;
    [SerializeField] CustomAnimation _thrownAnimation;
    [SerializeField] float _throwSpeed = 10;
    [SerializeField] float _collisionCheckRadius = .2f;
    [SerializeField] LayerMask _collidedLayers;
    [SerializeField] SFXInfo _onCollisionSFX; 
    //[SerializeField CustomAnimation _windupAnimation;
    [SerializeField] AnimationCurve _verticalMovementCurve;
    [SerializeField] CustomLineData _trayectoryPreviewLineData;
    [SerializeField] float _distBetweenPreviewVertices;
    float _curveMultiplier = 1;//this could be serialized if it also applied to the movement vector and not only the preview
    Vector2 _initialPos;
    Vector2 _throwDirection;
    Vector2 _verticalDirection;
    float _totalDistance;
    float _lapsedDistance;

    bool _endedThrow = false;

    public override void Initiate(SupportObjectControl control, SupportObjectBehaviour original)
    {
        base.Initiate(control, original);
        var throwOriginal = original as ThrowAtEnemySupportObjBehaviour;
        _thrownAnimation = throwOriginal._thrownAnimation;
        _throwSpeed = throwOriginal._throwSpeed;
        _collisionCheckRadius = throwOriginal._collisionCheckRadius;
        _collidedLayers = throwOriginal._collidedLayers;
        _onCollisionSFX = throwOriginal._onCollisionSFX;
        _verticalMovementCurve = throwOriginal._verticalMovementCurve;
        _trayectoryPreviewLineData = throwOriginal._trayectoryPreviewLineData;
        _distBetweenPreviewVertices = throwOriginal._distBetweenPreviewVertices;

        ObjControl.Animator.AddAnimations(new(){_thrownAnimation});
        _initialPos = control.transform.position;
        OnStart += CalculateDirection;
        OnStart += () => ObjControl.Animator.ChangeAnim(_thrownAnimation.AnimationName);
        OnUpdate += MoveTowardsEnemy;
    }
    void CalculateDirection()
    {
        var closestEnemy = Utility.GetClosestTo(EnemySpawnManager.esm.Enemies, PlayerControl.pc.transform)[0];
        var throwVector = closestEnemy.transform.position - ObjControl.transform.position;
        _throwDirection = throwVector.normalized;
        _totalDistance = throwVector.magnitude;

        _verticalDirection = Utility.GetPerpendicularVector(_throwDirection);
        if (_throwDirection.x < 0)
            _verticalDirection *= -1;

        if (_trayectoryPreviewLineData == null)
            return;
        CustomLineConfig previewLineConfig = new(_trayectoryPreviewLineData, _verticalMovementCurve, _curveMultiplier, _distBetweenPreviewVertices, ObjControl.transform.position, _throwDirection, _totalDistance, () => ObjControl == null);
        var previewLineInfo = CustomLineManager.lm.DrawLine(previewLineConfig);
        var lineDissapearModifier = previewLineInfo.GetModifierByType<DissapearOverTimeLineModifier>();
        if (lineDissapearModifier != null)
        {
            lineDissapearModifier.LineDissapearSpeed = () => _throwSpeed;
            lineDissapearModifier.StartLineDissapear();
        }
    }
    void MoveTowardsEnemy()
    {
        if (_endedThrow)
            return;
        Vector2 xMovement = _throwDirection * _lapsedDistance;
        Vector2 yMovement = _verticalDirection * _verticalMovementCurve.Evaluate(Mathf.Clamp01(_lapsedDistance / _totalDistance));
        ObjControl.transform.position = _initialPos + xMovement + yMovement;

        float distanceDelta = Time.deltaTime * _throwSpeed;
        _lapsedDistance += distanceDelta;

        var collidingObjs = Physics2D.OverlapCircleAll(ObjControl.transform.position, _collisionCheckRadius, _collidedLayers);
        if (collidingObjs.Length > 0)
        {
            _endedThrow = true;
            SoundFXManager.sm.PlaySfx(_onCollisionSFX, ObjControl.transform.position);
            DestroyObj();
            return;
        }
        if (_lapsedDistance < _totalDistance)
            return;
        _endedThrow = true;
        Debug.Log("DESTROYYNG FROM THOR");
        ObjControl.transform.position = _initialPos + _throwDirection * _totalDistance;
        SoundFXManager.sm.PlaySfx(_onCollisionSFX, ObjControl.transform.position);
        DestroyObj();
    }
}
