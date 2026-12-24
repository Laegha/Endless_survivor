using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Force Item Pickup", menuName = "ScriptableObjects/Pickups/ForcePassiveItem", order = 12)]
public class ForcePassiveItemPickupData : PickupData
{
    [SerializeField] PassiveItemData _item;
    static readonly string _itemVariableKey = "pickupNonRandomItem";
    public override void TransferData(PickupControl pickupControl)
    {
        base.TransferData(pickupControl);
        pickupControl.Pickup.AddVariable(_itemVariableKey, _item);
        pickupControl.Renderer.sprite = _item.ItemSprite;
    }
    public override void PickUp(PickupControl pickupControl)
    {
        base.PickUp(pickupControl);
        var itemElementInfo = pickupControl.Pickup.GetVariable<PassiveItemData>(_itemVariableKey);
        PlayerControl.pc.PassiveItemManager.AddPassiveItem(itemElementInfo);
    }
}
