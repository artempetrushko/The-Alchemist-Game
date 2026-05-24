using GameLogic.Inventory;
using GameLogic.LootSystem;

namespace GameLogic.PlayerMenu
{
    public class SplitItemsInteraction : ItemsInteraction
    {
        private InventoryService _inventoryManager;

        public override void Activate(ItemSlot<Item> selectedItemSlot)
        {
            StartItemSlot = selectedItemSlot;

            SubscribeItemsCountSelectPanelEvents();
        }

        public override bool CheckAvailability()
        {
            throw new System.NotImplementedException();
        }

        private void SubscribeItemsCountSelectPanelEvents()
        {

        }

        private void UnsubscribeItemsCountSelectPanelEvents()
        {

        }

        private void OnItemsCountSelected(int itemsCount)
        {
            var selectedStackableItem = (StartItemSlot.ContainedItem.CurrentValue as StackableItem);
            var newStackableItem = selectedStackableItem.Clone();
            newStackableItem.Count.Value = itemsCount;
            selectedStackableItem.Count.Value -= itemsCount;

            _inventoryManager.TryAddItem(newStackableItem);

            UnsubscribeItemsCountSelectPanelEvents();
        }

        private void OnItemsCountSelectionCanceled()
        {
            UnsubscribeItemsCountSelectPanelEvents();
        }
    }
}