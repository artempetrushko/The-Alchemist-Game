using System;
using GameLogic;
using R3;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ItemSlotContextMenuComponent : VisualElement, IDisposable
    {
        public int SelectedInteractionNumber;

        private readonly ListView _interactionButtonsContainer;

        private readonly PlayerMenuService _playerMenuService;

        public ItemSlotContextMenuComponent(PlayerMenuService playerMenuService)
        {
            _playerMenuService = playerMenuService;

            _playerMenuService.SelectedSlot.Subscribe();
        }

        public void Dispose()
        {

        }
    }
}