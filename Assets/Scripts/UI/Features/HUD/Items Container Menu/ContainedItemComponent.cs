using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ContainedItemComponent : VisualElement
    {
        public readonly Label ItemName;
        public readonly Label ItemDescription;
        public readonly Label ItemCounter;
        public readonly Image ItemIcon;

        public ContainedItemComponent()
        {
            ItemName = this.Q<Label>(className: "contained-item__name");
            ItemDescription = this.Q<Label>(className: "container-item__description");
            ItemCounter = this.Q<Label>(className: "contained-item__counter");
            ItemIcon = this.Q<Image>(className: "contained-item__icon");
        }
    }
}
