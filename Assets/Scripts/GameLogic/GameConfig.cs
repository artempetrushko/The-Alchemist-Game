using Assets.Scripts.GameLogic;
using GameLogic.PlayerMenu.Craft;
using GameLogic.QuestSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace GameLogic
{
    [CreateAssetMenu(fileName = "Game Config", menuName = "Game Configs/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [SerializeField] private LocalizedString _locationName;
        [SerializeField] private Quest _startQuest;
        [Space]
        [SerializeField] private int _inventorySlotsCount;
        [Space]
        [SerializeField] private RecipesCategory[] _availableCraftRecipeCategories;
        [SerializeField] private CraftingAvailabilityStatusTextsConfig[] _craftingAvailabilityStatusTextsConfigs;
        [SerializeField] private float _craftingTimeInSeconds;
        [SerializeField] private float _craftingStepTimeInSeconds;
        [SerializeField] private LocalizedString _energyCounterLabelText;
        [SerializeField] private Color _craftingAvailabilityColor;
        [SerializeField] private Color _craftingUnavailabilityColor;
        [Space]
        [SerializeField] private HealthBarState[] _healthBarStates;
        [Space]
        [SerializeField] private RunEndingStatusData[] _statusDatas;

        public LocalizedString LocationName => _locationName;
        public Quest StartQuest => _startQuest;
        public int InventorySlotsCount => _inventorySlotsCount;
        public RecipesCategory[] AvailableCraftRecipeCategories => _availableCraftRecipeCategories;
        public CraftingAvailabilityStatusTextsConfig[] CraftingAvailabilityStatusTextsConfigs => _craftingAvailabilityStatusTextsConfigs;
        public float CraftingTimeInSeconds => _craftingTimeInSeconds;
        public float CraftingStepTimeInSeconds => _craftingStepTimeInSeconds;
        public LocalizedString EnergyCounterLabelText => _energyCounterLabelText;
        public Color CraftingAvailabilityColor => _craftingAvailabilityColor;
        public Color CraftingUnavailabilityColor => _craftingUnavailabilityColor;
        public HealthBarState[] HealthBarStates => _healthBarStates;
        public RunEndingStatusData[] StatusDatas => _statusDatas;
    }
}