using GameLogic.LootSystem;
using GameLogic.PlayerMenu;
using R3;

namespace GameLogic
{
    public class PlayerMenuService
    {
        private readonly ReactiveProperty<PlayerMenuSection?> _openedSection = new(null);
        private readonly ReactiveProperty<ItemSlot<Item>> _selectedSlot = new();
        private readonly ReactiveProperty<ItemsInteraction> _activeInteraction = new();

        public ReadOnlyReactiveProperty<PlayerMenuSection?> OpenedSection => _openedSection;
        public ReadOnlyReactiveProperty<ItemSlot<Item>> SelectedSlot => _selectedSlot;
        public ReadOnlyReactiveProperty<ItemsInteraction> ActiveInteraction => _activeInteraction;

        public void SelectInteraction(ItemsInteraction interaction)
        {

        }

        public void CancelInteraction()
        {

        }

        public void SelectItemsCount(int itemsCount)
        {

        }
    }
}
