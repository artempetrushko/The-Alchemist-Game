using GameLogic.LootSystem;
using R3;

namespace GameLogic.PlayerMenu
{
    public class ItemSlot<T> where T : Item
    {
        private readonly ReactiveProperty<Item> _containedItem = new();

        public ReadOnlyReactiveProperty<Item> ContainedItem => _containedItem;

        public ItemSlot()
        {
            
        }

        public bool TryPlaceNewItem(Item item)
        {
            if (_containedItem != null)
            {
                return false;
            }

            _containedItem.Value = item;
            return true;
        }

        public virtual void PlaceNewItem(Item item)
        {
            _containedItem.Value = item;
        }

        public virtual bool TryPlaceItemFromOtherSlot(ItemSlot<Item> otherSlot)
        {
            if (ContainedItem == null)
            {
                PlaceNewItem(otherSlot.ContainedItem.CurrentValue);
                otherSlot.Clear();
                return true;
            }
            if (otherSlot.ContainedItem.CurrentValue is not StackableItem || ContainedItem.CurrentValue.Id != otherSlot.ContainedItem.CurrentValue.Id)
            {
                return TrySwapItems(otherSlot);
            }
            
            var containedStackableItem = ContainedItem.CurrentValue as StackableItem;
            var otherStackableItem = otherSlot.ContainedItem.CurrentValue as StackableItem;
            if (containedStackableItem.Count.Value == containedStackableItem.Count.MaxValue)
            {
                return false;
            }
            containedStackableItem.Count.Value += otherStackableItem.Count.Value;
            if (containedStackableItem.Count.Value <= containedStackableItem.Count.MaxValue)
            {
                otherSlot.Clear();
            }
            else
            {
                otherStackableItem.Count.Value = containedStackableItem.Count.Value - containedStackableItem.Count.MaxValue;
                containedStackableItem.Count.Value = containedStackableItem.Count.MaxValue;
            }
            return true;
        }

        public bool TrySwapItems(ItemSlot<Item> otherSlot)
        {
            //if (otherSlot is ISpecialItemSlot specialSlot && !specialSlot.CheckItemRequirementsCompliance(ContainedItem))
            //{
            //    return false;
            //}

            var otherSlotItem = otherSlot.ContainedItem.CurrentValue;
            otherSlot.PlaceNewItem(ContainedItem.CurrentValue);
            PlaceNewItem(otherSlotItem);

            return true;
        }  

        public void Clear()
        {
            _containedItem.Value = null;
        } 
    }
}