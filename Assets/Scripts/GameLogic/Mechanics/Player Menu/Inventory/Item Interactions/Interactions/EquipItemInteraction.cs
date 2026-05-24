using GameLogic.Inventory;
using GameLogic.LootSystem;

namespace GameLogic.PlayerMenu.Inventory
{
    public class EquipItemInteraction : ItemsInteraction
    {
        private InventoryService inventoryManager;

        public override bool CheckAvailability()
        {
            throw new System.NotImplementedException();
        }

        public override void Activate(ItemSlot<Item> selectedItemSlot)
        {
            inventoryManager.TryAddItem(selectedItemSlot.ContainedItem.CurrentValue);
        }
    }
}