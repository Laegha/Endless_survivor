using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class PointChest : MonoBehaviour
{
    [SerializeReference] PickupChances _pickupChances = new();
    [SerializeField] int _chestPrice;
    [SerializeField] TextMeshPro _priceText;
    [SerializeField] SpriteRenderer _rewardPreview;
    [SerializeField] CustomAnimator _chestAnimator;
    [SerializeField] CustomAnimation _chestClosedAnim;
    [SerializeField] CustomAnimation _chestOpeningAnim;
    [SerializeField] CustomAnimation _chestOpenAnim;
    List<Sprite> _rewardSpinningSprites;
    float _currShowRewardTimer;
    float _spinTimer;
    int _currShowingReward = 0;

    float _timeBetweenShownRewards => GameManager.gm.WorldConfig.TimeBetweenShownRewardsOnChestOpen;
    float _rewardSpinDuration => GameManager.gm.WorldConfig.OnChestOpenRewardsSpinDuration;
    string _priceStr => _chestPrice == 0 ? "FREE" : "$" + _chestPrice;
    Vector2 _rewardPosition { get { return _rewardPreview.transform.position; } }
    private void Start()
    {
        _chestClosedAnim = new(_chestAnimator, _chestClosedAnim);
        _chestOpeningAnim = new(_chestAnimator, _chestOpeningAnim);
        _chestOpeningAnim.Events.Add(new(null, _chestOpeningAnim.Frames.Length - 1, StartRewardSpinning));
        _chestOpenAnim = new(_chestAnimator, _chestOpenAnim);
        _chestAnimator.AddAnimations(new() { _chestClosedAnim, _chestOpeningAnim, _chestOpenAnim });
        _chestAnimator.ChangeAnim(_chestClosedAnim.AnimationName);
        DisplayChestPrice();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.root != PlayerControl.pc.transform || PointsManager.pm.GatheredPoints < _chestPrice || _chestAnimator.CurrAnim.AnimationName != _chestClosedAnim.AnimationName)
            return;
        OpenChest();
    }
    private void Update()
    {
        if (_spinTimer <= 0)
            return;
        _spinTimer -= Time.deltaTime;
        _currShowRewardTimer -= Time.deltaTime;
        if (_currShowRewardTimer <= 0)
        {
            _currShowRewardTimer = _timeBetweenShownRewards;
            _rewardPreview.sprite = _rewardSpinningSprites[_currShowingReward];
            _currShowingReward = _currShowingReward == _rewardSpinningSprites.Count - 1 ? 0 : _currShowingReward + 1;
        }
        if (_spinTimer <= 0)
        {
            _rewardPreview.sprite = null;
            SpawnReward();
        }
    }
    void OpenChest()
    {
        _chestAnimator.ChangeAnim(_chestOpeningAnim.AnimationName);
    }
    void StartRewardSpinning()
    {
        _chestAnimator.ChangeAnim(_chestOpenAnim.AnimationName);
        _rewardSpinningSprites = GetSpinningRewardSprites(GameManager.gm.WorldConfig.ShownRewardsOnChestOpen);
        _spinTimer = _rewardSpinDuration;
        _currShowRewardTimer = 0;
    }
    public virtual List<Sprite> GetSpinningRewardSprites(int spritesCount)
    {
        return default;
    }
    public virtual void SpawnReward()
    {
        var dropedPickup = Utility.GetRouletteElement(_pickupChances.DropablePickupChances);
        var pickup = Utility.GeneratePickup(dropedPickup, _rewardPosition);
        pickup.Pickup.OnPickup += RewardTaken;
    }
    public void RewardTaken(Pickup _)
    {
        _chestAnimator.ChangeAnim(_chestClosedAnim.AnimationName);
    }
    void DisplayChestPrice() => _priceText.text = _priceStr;
}
