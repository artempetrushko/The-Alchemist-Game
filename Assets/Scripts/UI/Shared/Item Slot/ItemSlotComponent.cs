using System;
using GameLogic.LootSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ItemSlotComponent : VisualElement
    {
        private readonly Image _itemIcon;
        private readonly Label _energyCounter;
        private readonly Label _itemsCounter;
        private readonly Image _fillingArea;
        //private readonly EnduranceBarConfig _enduranceBarConfig;
        //private readonly Label _itemsCounter;
        private readonly Image _progressBarFillingArea;
        private readonly Color _progressBarNormalColor;
        private readonly Color _progressBarFilledColor;
        //private readonly EnduranceBarState[] _states;

        private Item _item;

        public ItemSlotComponent()
        {

        }

        public void Bind(Item item)
        {
            _item = item;
        }

        //public override void UpdateDisplayedInfo(Item item)
        //{
        //    _energyCounter.text = item switch
        //    {
        //        StackableItem stackableItem => stackableItem.TotalContainedEnergyCount.ToString(),
        //        _ => item.ContainedEnergyCount.ToString()
        //    };

        //    if (item is StackableItem stackableItem)
        //    {
        //        SetVisible(true);
        //        _itemsCounter.text = $"x{stackableItem.Count.Value}";
        //    }
        //    else
        //    {
        //        SetVisible(false);
        //    }

        //    if (item is Equipment equipment)
        //    {
        //        SetVisible(true);
        //        _fillingArea.fillAmount = (float)equipment.Endurance.Value / equipment.Endurance.MaxValue;
        //        _fillingArea.color = GetCurrentState(_fillingArea.fillAmount * 100).Color;
        //    }
        //    else
        //    {
        //        SetVisible(false);
        //    }
        //}

        //private EnduranceBarState GetCurrentState(float endurancePercentage)
        //{
        //    foreach (var state in _enduranceBarConfig.States)
        //    {
        //        if (state.MinEndurancePercentage <= endurancePercentage && endurancePercentage <= state.MaxEndurancePercentage)
        //        {
        //            return state;
        //        }
        //    }
        //    return _enduranceBarConfig.States[0];
        //}
    }
}