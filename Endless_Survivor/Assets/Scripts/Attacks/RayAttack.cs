using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditorInternal;
using UnityEngine;

public class RayAttack : Attack
{
    Vector2 _startPosition;
    Vector2 _endPosition;
    Vector2 _lineDirection;
    CustomLineInfo _rayLineInfo;
    DissapearOverTimeLineModifier _rayDissapearModifier;
    new public LineAttackGfxInterface AttackGfxInterface => new LineAttackGfxInterface();
    public override AttackEffectArea AttackEffectArea
    {
        get
        {
            return new AttackEffectArea(AttackEffectArea.IAttackEffectAreaType.Vector, _startPosition, _endPosition, false);
        }
    }
    public void Attack(int damage, float knockback, RayData rayData, Vector2 position, Vector2 direction, List<Collider2D> ignoreColliders = null)
    {
        AttackDamage = damage;
        AttackKnockback = knockback;
        _startPosition = position;
        _lineDirection = direction;

        var hitObjs = Physics2D.RaycastAll(position, direction, Mathf.Infinity, Utility.GetCollidableLayers("PlayerAttack"));
        if (hitObjs.Length == 0)
        {

            CustomLineConfig failedRayConfig = new(rayData.RayLineConfig, position, direction, 100, null);
            _rayLineInfo = CustomLineManager.lm.DrawLine(failedRayConfig);
            return;

        }
        List<RaycastHit2D> filteredHitObjs = new (hitObjs.ToList());
        if(ignoreColliders != null)
            foreach (var hitObj in hitObjs)
            {
                if(!ignoreColliders.Contains(hitObj.collider))
                    continue;
                filteredHitObjs.Remove(hitObj);
            }

        int hitObjsAmmount = Mathf.Min(AttackPiercing, filteredHitObjs.Count - 1);
        RaycastHit2D lastHit = filteredHitObjs[hitObjsAmmount];

        _endPosition = lastHit.transform.position;
        float rayDist = (_endPosition - _startPosition).magnitude;

        EffectsHandler.TryEffects(this);

        CustomLineConfig rayConfig = new(rayData.RayLineConfig, position, direction, rayDist, null);
        _rayLineInfo = CustomLineManager.lm.DrawLine(rayConfig);
        _rayDissapearModifier = _rayLineInfo.GetModifierByType<DissapearOverTimeLineModifier>();
        if (_rayDissapearModifier != null)
        {
            _rayDissapearModifier.LineDissapearSpeed = () => rayData.LineDissapearSpeed.rand;
            _rayDissapearModifier.StartLineDissapear();
            _rayDissapearModifier.OnLineDissapearEnd += () => ObjectDestroyingManager.odm.DestroyObj(gameObject);
        }
        else
        {
            ObjectDestroyingManager.odm.DestroyObj(gameObject, null, rayDist / Mathf.Clamp(rayData.LineDissapearSpeed.rand, 0.1f, Mathf.Infinity));
        }

        for (int i = 0; i <= hitObjsAmmount; i++)
        {
            var hit = filteredHitObjs[i];
            EnemyControl enemyControl = Utility.FindFirstComponentInParent<EnemyControl>(hit.collider.gameObject);
            if (enemyControl != null)
            {
                enemyControl.EnemyHP.TakeDamage(AttackDamage, direction, AttackKnockback);
                EffectsHandler.EnemyHit(enemyControl);
                continue;
            }
            HP objHP = Utility.FindFirstComponentInParent<HP>(hit.collider.gameObject);
            if (objHP != null)
                objHP.TakeDamage(AttackDamage);
        }

    }
    public override void ChangeGfx(AttackGfxInterface gfxInterface)
    {
        LineAttackGfxInterface lineAttackGfxInterface = gfxInterface as LineAttackGfxInterface;
        Vector2 newLineStartPoint = _rayDissapearModifier != null ? _rayLineInfo.LineTiles[_rayDissapearModifier.CurrDissapearingTile].transform.position : _startPosition;
        float newLineDist = (newLineStartPoint - _endPosition).magnitude;
        lineAttackGfxInterface.ApplyGfx(newLineStartPoint, _lineDirection, newLineDist);
    }
}
