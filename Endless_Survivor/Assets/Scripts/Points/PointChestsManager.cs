using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PointChestsManager : MonoBehaviour
{
    GameObject _currentWeaponChest;
    GameObject _currentItemChest;

    private void Start()
    {
        IntensityManager.im.OnLevelIncrease += TryToMoveChests;
        CreateChestOnRandomPos(out _currentWeaponChest, GameManager.gm.WorldConfig.WeaponPointChest);
        CreateChestOnRandomPos(out _currentItemChest, GameManager.gm.WorldConfig.ItemPointChest);
    }
    void TryToMoveChests()
    {
        if (GameManager.gm.WorldConfig.ChanceToMoveChestsEachIntensityLevel == 0)
            return;
        int weaponRand = Random.Range(0, 101);
        int itemRand = Random.Range(0, 101);
        if (weaponRand <= GameManager.gm.WorldConfig.ChanceToMoveChestsEachIntensityLevel)
            MoveWeaponChest();
        if (itemRand <= GameManager.gm.WorldConfig.ChanceToMoveChestsEachIntensityLevel)
            MoveItemChest();
    }
    void MoveWeaponChest()
    {
        DestroyWeaponChest();
        CreateChestOnRandomPos(out _currentWeaponChest, GameManager.gm.WorldConfig.WeaponPointChest);
    }
    void MoveItemChest()
    {
        DestroyItemChest();
        CreateChestOnRandomPos(out _currentItemChest, GameManager.gm.WorldConfig.ItemPointChest);
    }
    void DestroyWeaponChest()
    {
        Destroy(_currentWeaponChest);
    }
    void DestroyItemChest()
    {
        Destroy(_currentItemChest);
    }
    void CreateChestOnRandomPos(out GameObject currChest, GameObject chestPrefab)
    {
        List<Tile> availableTiles = new(MapManager.mm.LoadedAvailableTiles);
        Vector2 chestPos = availableTiles[Random.Range(0, availableTiles.Count)].transform.position;

        currChest = Instantiate(chestPrefab, chestPos, Quaternion.identity);
    }
}
