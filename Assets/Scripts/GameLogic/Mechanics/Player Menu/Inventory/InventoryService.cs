using System.Linq;
using GameLogic.LootSystem;
using GameLogic.PlayerMenu;
using GameLogic.PlayerMenu.Inventory;
using R3;

namespace GameLogic.Inventory
{
    public class InventoryService
    {
        private ItemSlot<Item>[] _mainItemSlots = new ItemSlot<Item>[20];
        private ItemSlot<Equipment>[] _equipmentSlot = new ItemSlot<Equipment>[]
        {
            //new ItemSlot<Weapon>(),
            //new ItemSlot<Weapon>(),
            //new ItemSlot<Clothes>(),
            //new ItemSlot<Clothes>(),
            //new ItemSlot<Clothes>(),
            //new ItemSlot<Clothes>(),
            //new ItemSlot<Clothes>()
        };
        private ItemSlot<Item>[] _quickAccessItemSlots;

        private Subject<Item> _itemAdded = new();
        private Subject<Item> _itemDropped = new();

        public Observable<Item> ItemAdded => _itemAdded;
        public Observable<Item> ItemDropped => _itemDropped;

        public bool TryAddItem(Item item)
        {
            return item switch
            {
                StackableItem stackableItem => TryAddStackableItem(stackableItem),
                Equipment equipment => TryEquipOrAddItem(equipment),
                _ => TryPlaceItemToFreeSlot(item)
            };
        }

        public void DropItem(ItemSlot<Item> slot)
        {
            _itemDropped.OnNext(slot.ContainedItem.CurrentValue);

            slot.Clear();
        }

        public void DropItem(ItemSlot<Item> slot, int itemsCount)
        {
            if (slot.ContainedItem.CurrentValue is StackableItem stackableItem)
            {
                if (stackableItem.Count.Value == stackableItem.Count.MaxValue)
                {
                    DropItem(slot);
                    return;
                }

                var droppingItem = stackableItem.Clone();
                droppingItem.Count.Value = itemsCount;
            }
        }

        public void ChangeWeaponHandPosition(ItemSlot<Item> currentWeaponSlot, WeaponHandPosition newWeaponPosition)
        {
            //TODO: переделать
            /*var newWeaponSlot = weaponSlots.FirstOrDefault(weaponSlot => weaponSlot.WeaponHandPosition == newWeaponPosition);
            newWeaponSlot?.TryPlaceOrSwapItem(currentWeaponSlot);*/
        }

        public void TakeEquipmentOff(Equipment equipment) => TryPlaceItemToFreeSlot(equipment);

        private bool TryAddStackableItem(StackableItem stackableItem)
        {
            var partialFreeSlots = _mainItemSlots
                .Concat(_quickAccessItemSlots)
                .Where(slot => slot.ContainedItem.CurrentValue is StackableItem containedStackableItem
                        && stackableItem.Id == containedStackableItem.Id
                        && containedStackableItem.Count.Value > 0
                        && containedStackableItem.Count.Value < containedStackableItem.Count.MaxValue);
            if (partialFreeSlots.Count() > 0)
            {
                foreach (var containedStackableItem in partialFreeSlots.Select(slot => slot.ContainedItem.CurrentValue as StackableItem).OrderByDescending(item => item.Count))
                {
                    var itemsCountToFillStack = containedStackableItem.Count.MaxValue - containedStackableItem.Count.Value;
                    if (stackableItem.Count.Value > itemsCountToFillStack)
                    {
                        containedStackableItem.Count.Value = containedStackableItem.Count.MaxValue;
                        stackableItem.Count.Value -= itemsCountToFillStack;
                    }
                    else
                    {
                        containedStackableItem.Count.Value += stackableItem.Count.Value;
                        return true;
                    }
                }
            }
            while (stackableItem.Count.Value > 0)
            {
                if (stackableItem.Count.Value <= stackableItem.Count.MaxValue)
                {
                    return TryPlaceItemToFreeSlot(stackableItem);
                }
                var newItemState = stackableItem.Clone();
                newItemState.Count.Value = stackableItem.Count.MaxValue;
                if (TryPlaceItemToFreeSlot(newItemState))
                {
                    stackableItem.Count.Value -= stackableItem.Count.MaxValue;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private bool TryEquipOrAddItem(Equipment equipment) => true;// EquipmentSlots.TryPlaceItem(equipment) || TryPlaceItemToFreeSlot(equipment);

        private bool TryPlaceItemToFreeSlot(Item item) => true;//MainInventorySlots.TryPlaceItem(item) || QuickAccessSlots.TryPlaceItem(item);

        private bool TryPlaceItem(Item item, ItemSlot<Item>[] slotGroup) => slotGroup.Any(slot => slot.TryPlaceNewItem(item));
    }
}
