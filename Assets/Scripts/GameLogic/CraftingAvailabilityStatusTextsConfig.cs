using System;
using GameLogic.PlayerMenu.Craft;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.GameLogic
{
    [Serializable]
    public class CraftingAvailabilityStatusTextsConfig
    {
        [SerializeField] private CraftingAvailabilityStatus _status;
        [SerializeField] private LocalizedString _statusText;

        public CraftingAvailabilityStatus Status => _status;
        public LocalizedString Text => _statusText;
    }
}