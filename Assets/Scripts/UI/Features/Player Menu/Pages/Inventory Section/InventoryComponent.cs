using System;
using GameLogic;
using GameLogic.Inventory;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class InventoryComponent : VisualElement, IDisposable
    {
        [SerializeField] private ItemSlotComponent _leftWeaponSlotView;
        [SerializeField] private ItemSlotComponent _rightWeaponSlotView;
        [SerializeField] private ItemSlotComponent _hatSlotView;
        [SerializeField] private ItemSlotComponent _raincoatSlotView;
        [SerializeField] private ItemSlotComponent _bootsSlotView;
        [SerializeField] private ItemSlotComponent _glovesSlotView;
        [SerializeField] private ItemSlotComponent _medallionSlotView;
        [SerializeField] private ItemSlotComponent[] _quickAccessSlotViews;
        [SerializeField] private ListView _itemSlotsContainer;

        private readonly PlayerMenuService _playerMenuService;
        private readonly InventoryService _inventoryService;

        public InventoryComponent(PlayerMenuService playerMenuService, InventoryService inventoryService)
        {
            _playerMenuService = playerMenuService;
            _inventoryService = inventoryService;
        }

        public void Dispose()
        {

        }

        public void Show()
        {
            //_mainInventoryView.SetActive(true);
        }

        public void Hide()
        {
            //_mainInventoryView.SetActive(false);
        }

        















        private int currentQuickAccessCellNumber;

        public int CurrentQuickAccessCellNumber
        {
            get => currentQuickAccessCellNumber;
            private set
            {
                /*if (value < 1)
                {
                    currentQuickAccessCellNumber = hudQuickAccessCellsContainer.transform.childCount;
                }
                else if (value > hudQuickAccessCellsContainer.transform.childCount)
                {
                    currentQuickAccessCellNumber = 1;
                }
                else
                {
                    currentQuickAccessCellNumber = value;
                }
                CurrentQuickAccessCell = hudQuickAccessCellsContainer.transform.GetChild(currentQuickAccessCellNumber - 1).GetComponent<ItemSlotView>();*/
            }
        }

        private void SelectQuickAccessCell(InputAction.CallbackContext context)
        {
            if (int.TryParse(context.control.name, out int cellNumber))
            {
                CurrentQuickAccessCellNumber = cellNumber - 3;
            }
        }

        private void SelectNeighboringQuickAccessCell(InputAction.CallbackContext context)
        {
            var inputValue = context.ReadValue<Vector2>().x;
            if (Mathf.Abs(inputValue) == 1)
            {
                CurrentQuickAccessCellNumber += (int)inputValue;
            }
        }


        public void SetItemSlotsContainerScrollRectVerticalPosition(float position) { }//=> _itemSlotsContainerScrollRect.verticalNormalizedPosition = position;
    }
}