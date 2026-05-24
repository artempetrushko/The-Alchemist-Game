using System.Linq;
using GameLogic.LootSystem;
using GameLogic.PlayerMenu;
using GameLogic.PlayerMenu.Craft;
using ModestTree;
using UnityEngine;

namespace Assets.Scripts.Game_Logic.Mechanics.Craft
{
    public class CraftService
    {
        public ItemSlot<Item>[] IngredientSlots;
        public ItemSlot<Item>[] EnergySlots;

        public Recipe CurrentRecipe;
        public RecipeVariant CurrentRecipeVariant;
        public CraftingAvailabilityStatus CraftingAvailabilityStatus;
        public int CurrentExtractedEnergyCount;
        public bool IsAllIngredientsPlaced;


        public void UpdateRequiredItemsProgress()
        {
            var containedItemStates = IngredientSlots
                .Select(ingredient => ingredient.ContainedItem.CurrentValue)
                .ToArray();
            CurrentRecipeVariant = TryGetMatchingRecipeVariant(containedItemStates);
            if (CurrentRecipeVariant != null)
            {
                IsAllIngredientsPlaced = CheckCraftingAvailability(CurrentRecipeVariant, containedItemStates);
                for (var i = 0; i < IngredientSlots.Length; i++)
                {
                    //IngredientSlots[i].UpdateRequiredItemsCounter(CurrentRecipeVariant.Ingredients[i].Count);
                }
            }
            else
            {
                for (var i = 0; i < IngredientSlots.Length; i++)
                {
                    //IngredientSlots[i].UpdateRequiredItemsCounter(null);
                }
            }
        }

        private void UpdateCraftAvailabilityStatus()
        {
            var newCraftingAvailabilityStatus = CraftingAvailabilityStatus.Available;
            if (!IsAllIngredientsPlaced)
            {
                newCraftingAvailabilityStatus = CraftingAvailabilityStatus.NoIngredientsEnough;
            }
            else if (CurrentExtractedEnergyCount < CurrentRecipe.RequiredEnergyCount)
            {
                newCraftingAvailabilityStatus = CraftingAvailabilityStatus.NoEnergyEnough;
            }

            if (CraftingAvailabilityStatus != newCraftingAvailabilityStatus)
            {
                CraftingAvailabilityStatus = newCraftingAvailabilityStatus;
                //var craftingAvailabilityStatusTextConfig = _itemCraftingStatusPanelConfig.CraftingAvailabilityStatusTextsConfigs.FirstOrDefault(config => config.Status == CraftingAvailabilityStatus);
                //if (craftingAvailabilityStatusTextConfig != null)
                //{
                //    ItemCraftingStatusPanelView.SetCraftingAvailabilityText(craftingAvailabilityStatusTextConfig.Text.GetLocalizedString());
                //    ItemCraftingStatusPanelView.SetCraftingAvailabilityTextColor(CraftingAvailabilityStatus == CraftingAvailabilityStatus.Available
                //        ? _itemCraftingStatusPanelConfig.CraftingAvailabilityColor
                //        : _itemCraftingStatusPanelConfig.CraftingUnavailabilityColor);
                //}
            }
        }

        private void SpendIngredients()
        {
            for (var i = 0; i < IngredientSlots.Length; i++)
            {
                var ingredientSlot = IngredientSlots[i];
                switch (ingredientSlot.ContainedItem.CurrentValue)
                {
                    case StackableItem stackableItem:
                        var spentItemsCount = CurrentRecipeVariant.Ingredients[i].Count;
                        if (stackableItem.Count.Value > spentItemsCount)
                        {
                            stackableItem.Count.Value -= spentItemsCount;
                            break;
                        }
                        goto default;

                    default:
                        ingredientSlot.Clear();
                        break;
                }
            }
            UpdateRequiredItemsProgress();
        }

        private void SpendEnergyContainingItems()
        {
            var requiredEnergyCount = CurrentRecipe.RequiredEnergyCount;
            foreach (var energySlot in EnergySlots)
            {
                switch (energySlot.ContainedItem.CurrentValue)
                {
                    case StackableItem stackableItem:
                        if (stackableItem.TotalContainedEnergyCount <= requiredEnergyCount)
                        {
                            requiredEnergyCount -= stackableItem.TotalContainedEnergyCount;
                            energySlot.Clear();
                        }
                        else
                        {
                            stackableItem.Count.Value -= (int)Mathf.Ceil((float)requiredEnergyCount / stackableItem.ContainedEnergyCount.Value);
                            if (stackableItem.Count.Value == 0)
                            {
                                energySlot.Clear();
                            }
                            requiredEnergyCount = 0;
                        }
                        break;

                    default:
                        requiredEnergyCount -= energySlot.ContainedItem.CurrentValue.ContainedEnergyCount.Value;
                        energySlot.Clear();
                        break;
                }
                if (requiredEnergyCount <= 0)
                {
                    break;
                }
            }
            UpdateExtractedEnergyCount();
        }

        private void UpdateExtractedEnergyCount()
        {
            CurrentExtractedEnergyCount = EnergySlots
                .Sum(energyHolder => energyHolder.ContainedItem.CurrentValue switch
                {
                    StackableItem stackableItem => stackableItem.TotalContainedEnergyCount,
                    _ => energyHolder.ContainedItem.CurrentValue.ContainedEnergyCount.Value
                });
            //ItemCraftingStatusPanelView.SetEnergyCounterText($"{_itemCraftingStatusPanelConfig.EnergyCounterLabelText.GetLocalizedString()}: {CurrentExtractedEnergyCount}/{CurrentRecipe.RequiredEnergyCount}");

            UpdateCraftAvailabilityStatus();
        }







        public RecipeVariant TryGetMatchingRecipeVariant(Item[] selectedItems)
        {
            return CurrentRecipe.RecipeVariants.FirstOrDefault(variant => CheckIngredientsRequirements(variant, selectedItems));
        }

        public bool CheckCraftingAvailability(RecipeVariant recipeVariant, Item[] selectedIngredients) => CheckIngredientsRequirements(recipeVariant, selectedIngredients, true);

        private bool CheckIngredientsRequirements(RecipeVariant recipeVariant, Item[] selectedIngredients, bool isCountMatchingRequired = false)
        {
            return selectedIngredients.All(item =>
            {
                if (item == null)
                {
                    return false;
                }
                var accordingIngredient = recipeVariant.Ingredients[selectedIngredients.IndexOf(item)];
                return CheckSelectedItemMatching(accordingIngredient, item, isCountMatchingRequired);
            });
        }

        private bool CheckSelectedItemMatching(RecipeItem requiredIngredient, Item selectedIngredient, bool isCountMatchingRequired = false)
        {
            if (isCountMatchingRequired && selectedIngredient is StackableItem stackableIngredient)
            {
                return stackableIngredient.Id == requiredIngredient.ItemConfig.Id && stackableIngredient.Count.Value >= requiredIngredient.Count;
            }
            return selectedIngredient.Id == requiredIngredient.ItemConfig.Id;
        }

        public Item GetSelectedRecipeResultItem()
        {
            var selectedRecipeResultItemConfig = CurrentRecipeVariant.ResultItem;
            var resultItem = selectedRecipeResultItemConfig.ItemConfig.CreateItem();
            if (resultItem is StackableItem stackableItem)
            {
                stackableItem.Count.Value = selectedRecipeResultItemConfig.Count;
            }
            return resultItem;
        }
    }
}
