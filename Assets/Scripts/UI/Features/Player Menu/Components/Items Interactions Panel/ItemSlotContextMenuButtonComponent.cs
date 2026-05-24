using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ItemSlotContextMenuButtonComponent : VisualElement
    {
        public readonly Image InteractionIcon;
        public readonly Label InteractionTitle;

        public ItemSlotContextMenuButtonComponent()
        {
            InteractionIcon = this.Q<Image>(className: "item-slot-context-menu-button__interaction-icon");
            InteractionTitle = this.Q<Label>(className: "item-slot-context-menu-button__interaction-title");
        }
    }
}