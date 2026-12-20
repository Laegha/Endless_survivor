using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static CustomFlags;

public class ItemPointChest : PointChest
{
    [SerializeField] IPassiveItemPool _shownWeaponSpritesPool;
    public override List<Sprite> GetSpinningRewardSprites(int spritesCount)
    {
        List<Sprite> result = new List<Sprite>(spritesCount);
        var availableWeapons = new List<ElementIsNewInfo<PassiveItemData>>(GameManager.gm.UnlockedElementHelper.UnlockedPassiveItems);
        if (_shownWeaponSpritesPool != CustomFlags.IPassiveItemPool.None)
        {
            availableWeapons = availableWeapons.Where(x => (x.element.ItemPools & _shownWeaponSpritesPool) != CustomFlags.IPassiveItemPool.None).ToList();
        }
        for (int i = 0; i < spritesCount; i++)
        {
            int randWeaponId = UnityEngine.Random.Range(0, availableWeapons.Count);
            var randWeapon = availableWeapons[randWeaponId];
            availableWeapons.RemoveAt(randWeaponId);
            result.Add(randWeapon.element.ItemSprite);
        }
        return result;
    }
}
