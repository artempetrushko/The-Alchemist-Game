using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using GameLogic.LootSystem;
using R3;
using Scripts.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace GameLogic.PlayerMenu.Craft
{
    public class CraftComponent : IDisposable
    {
        [SerializeField] private TMP_Text _energyCounterText;
        [SerializeField] private TMP_Text _craftingAvailabilityText;
        [SerializeField] private Image _craftProgressBar;
        [SerializeField] private ItemSlotComponent[] _energySlotViews;
        [SerializeField] private Image _craftingItemIcon;
        [SerializeField] private GameObject _ingredientSlotsTemplatesContainer;

        //Шаблон для рецепта
        [SerializeField] private ItemSlotComponent[] _ingredientSlotViews;

        [SerializeField] private TreeView _recipesCategoriesContainer;

        private GameConfig _gameConfig;
        private bool _isCraftingStarted = false;

        private Subject<Item> _itemCrafted;

        public CraftComponent()
        {
            //ItemCraftingSectionView.ItemCraftingPlaceView.PointerDown += OnItemCraftingPlacePointerDown;
            //ItemCraftingSectionView.ItemCraftingPlaceView.PointerUp += OnItemCraftingPlacePointerUp;
        }

        public void Dispose()
        {
            //ItemCraftingSectionView.ItemCraftingPlaceView.PointerDown -= OnItemCraftingPlacePointerDown;
            //ItemCraftingSectionView.ItemCraftingPlaceView.PointerUp -= OnItemCraftingPlacePointerUp;
        }

        private void StartCraftingProcess()
        {
            //if (CraftingAvailabilityStatus == CraftingAvailabilityStatus.Available && !_isCraftingStarted)
            //{
            //    _isCraftingStarted = true;
            //    CraftNewItemAsync().Forget();
            //}
        }

        private void StopCraftingProcess()
        {
            //_isCraftingStarted = false;
            //ItemCraftingSectionView.SetCraftProgressBarFillAmount(0f);
            //ItemCraftingSectionView.SetCraftProgressBarActive(false);
        }

        private async UniTask CraftNewItemAsync()
        {
            //var craftProgressBarFillAmount = 0f;
            //var craftProgressFillStep = 1f / _craftConfig.CraftingTimeInSeconds * _craftConfig.CraftingStepTimeInSeconds;

            //ItemCraftingSectionView.SetCraftProgressBarActive(true);
            //while (_isCraftingStarted && craftProgressBarFillAmount < 1)
            //{
            //    craftProgressBarFillAmount += craftProgressFillStep;
            //    ItemCraftingSectionView.SetCraftProgressBarFillAmount(craftProgressBarFillAmount);
            //    await UniTask.WaitForSeconds(_craftConfig.CraftingStepTimeInSeconds);
            //}

            //if (_isCraftingStarted)
            //{
            //    var craftedItem = GetSelectedRecipeResultItem();
            //    //TODO: вызвать событие, что предмет создан

            //    SpendIngredients();
            //    SpendEnergyContainingItems();

            //    _isCraftingStarted = false;
            //}
        }

        

        private void OnRecipeSelected(Recipe selectedRecipe)
        {
            //if (CurrentRecipe != selectedRecipe)
            //{
            //    if (CurrentRecipe != null)
            //    {
            //        RecipeInfos.First(recipeInfo => recipeInfo.recipe == CurrentRecipe).ingredientSlotsTemplate.SetActive(false);
            //    }
            //    CurrentRecipe = selectedRecipe;
            //    if (CurrentRecipe != null)
            //    {
            //        ItemCraftingSectionView.ItemCraftingPlaceView.CreateIngredientSlotsTemplate(CurrentRecipe.IngredientCellsTemplate);
            //        ItemCraftingSectionView.ItemCraftingPlaceView.SetCraftingItemIconActive(true);
            //        ItemCraftingSectionView.ItemCraftingPlaceView.SetCraftingItemIcon(CurrentRecipe.Icon);

            //        var ingredientSlotViews = RecipeInfos.First(recipeInfo => recipeInfo.recipe == selectedRecipe).ingredientSlotsTemplate.IngredientSlotViews;
            //    }
            //}
        }

        private void OnEnergySlotItemChanged() { }//=> UpdateExtractedEnergyCount();

        private void OnIngredientSlotItemChanged()
        {

        }

        private void OnItemCraftingPlacePointerDown(PointerEventData eventData) => StartCraftingProcess();

        private void OnItemCraftingPlacePointerUp(PointerEventData eventData) => StopCraftingProcess();

        private void OnCreateItemActionPerformed(InputAction.CallbackContext context) => StartCraftingProcess();

        private void OnCreateItemActionCanceled(InputAction.CallbackContext context) => StopCraftingProcess();








        


       // public IngredientSlotsTemplateView CreateIngredientSlotsTemplate(IngredientSlotsTemplateView ingredientCellsTemplatePrefab) => Instantiate(ingredientCellsTemplatePrefab, _ingredientSlotsTemplatesContainer.transform);



        


        /*public bool IsOpened => _recipesSectionView.RecipesCategoriesContainer.activeInHierarchy;
        public RecipeButton[] RecipeButtons => _recipeButtonsContainer.GetComponentsInChildren<RecipeButton>();

        public void SetInfo(string categoryTitle, RecipeData[] recipes, Action<RecipeData> recipeButtonsAction)
        {
            _title.text = categoryTitle;
            _buttonComponent.onClick.AddListener(() => _recipeButtonsContainer.SetActive(!_recipeButtonsContainer.activeInHierarchy));
            foreach (var recipe in recipes)
            {
                var recipeButton = Instantiate(recipeButtonPrefab, _recipeButtonsContainer.transform);
                recipeButton.SetTitleText(recipe.Title);
                recipeButton.SetRecipeDescriptionText(recipe.Description);
                recipeButton.SetRecipeResultItemIcon(recipe.ResultItemIcon);
                recipeButton.ButtonComponent.onClick.AddListener(() => recipeButtonsAction(recipe));
            }
        }

        public void SetRecipeButtonsActive(bool isActive) => _recipeButtonsContainer.SetActive(isActive);*/
    }
}