using System;
using GameLogic.Inventory;
using GameLogic.LootSystem;

namespace GameLogic.PlayerMenu
{
    public class DropItemsInteraction : ItemsInteraction
    {
        private InventoryService _inventoryManager;

        public override void Activate(ItemSlot<Item> selectedItemSlot)
        {
            if (selectedItemSlot.ContainedItem.CurrentValue is StackableItem stackableItem)
            {
                StartItemSlot = selectedItemSlot;

                SubscribeItemsCountSelectPanelEvents();
            }
            else
            {
                _inventoryManager.DropItem(selectedItemSlot);
            }
        }

        public override bool CheckAvailability()
        {
            throw new NotImplementedException();
        }

        private void SubscribeItemsCountSelectPanelEvents()
        {

        }


        private void OnItemsCountSelected(int itemsCount)
        {
            _inventoryManager.DropItem(StartItemSlot, itemsCount);
        }

        private void OnAllItemsSelected()
        {
            _inventoryManager.DropItem(StartItemSlot);
        }

        private void OnItemsCountSelectionCanceled()
        {
            
        }
    }
}