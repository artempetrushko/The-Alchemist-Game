using System;
using GameLogic;
using GameLogic.LootSystem;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ItemsCountSelectPanelComponent : IDisposable
    {
        private readonly Image _itemIcon;
        private readonly Label _itemsCounterText;
        private readonly Label _itemsMinCountText;
        private readonly Label _itemsMaxCountText;
        private readonly Slider _itemsCounterSlider;
        private readonly ActionButtonComponent _selectItemsCountActionButton;
        private readonly ActionButtonComponent _selectAllItemsActionButton;
        private readonly ActionButtonComponent _cancelActionButton;

        private readonly PlayerMenuService _playerMenuService;

        private Item _selectedItem;
        private int _selectedItemsCount;

        public ItemsCountSelectPanelComponent(PlayerMenuService playerMenuService)
        {
            
        }

        public void Dispose()
        {

        }

        public void Bind(Item item)
        {
            
        }

        private void OnItemsCounterSliderValueChanged(float value)
        {
            _selectedItemsCount = (int)value;
            _itemsCounterText.text = _selectedItemsCount.ToString();
        }

        private void OnSelectItemsCountButtonPressed(InputAction.CallbackContext context) => _playerMenuService.SelectItemsCount(_selectedItemsCount);

        private void OnSelectAllItemsButtonPressed(InputAction.CallbackContext context) => _playerMenuService.SelectItemsCount((_selectedItem as StackableItem).Count.Value);

        private void OnCancelButtonPressed(InputAction.CallbackContext context) => _playerMenuService.CancelInteraction();

        private void OnChangeItemsCountActionPerformed(InputAction.CallbackContext context)
        {
            //var inputValue = signal.Context.ReadValue<Vector2>().x;
            //if (Mathf.Abs(inputValue) == 1)
            //{
            //    _view.ItemsCounterSlider.value += (int)inputValue;
            //}
        }
    }
}