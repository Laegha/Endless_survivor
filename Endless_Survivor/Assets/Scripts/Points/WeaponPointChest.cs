using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static CustomFlags;

public class WeaponPointChest : PointChest
{
    [SerializeField] IWeaponPool _shownWeaponSpritesPool;
    public override List<Sprite> GetSpinningRewardSprites(int spritesCount)
    {
        List<Sprite> result = new List<Sprite>(spritesCount);
        var availableWeapons = new List<ElementIsNewInfo<WeaponData>>(GameManager.gm.UnlockedElementHelper.UnlockedWeapons);
        if (_shownWeaponSpritesPool != CustomFlags.IWeaponPool.None)
        {
            availableWeapons = availableWeapons.Where(x => (x.element.WeaponPools & _shownWeaponSpritesPool) != CustomFlags.IWeaponPool.None).ToList();
        }
        for (int i = 0; i < spritesCount; i++)
        {
            int randWeaponId = UnityEngine.Random.Range(0, availableWeapons.Count);
            var randWeapon = availableWeapons[randWeaponId];
            availableWeapons.RemoveAt(randWeaponId);
            result.Add(randWeapon.element.WeaponDisplaySprite);
        }
        return result;
    }
}
