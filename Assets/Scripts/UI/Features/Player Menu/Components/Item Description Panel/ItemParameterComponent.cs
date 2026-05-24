using UnityEngine.UIElements;

namespace Scripts.UI
{
   public class ItemParameterComponent : VisualElement
   {
        public readonly Label ParameterTitleText;
        public readonly Label ParameterValueText;

        public ItemParameterComponent()
        {
            ParameterTitleText = this.Q<Label>(className: "item-parameter__title");
            ParameterValueText = this.Q<Label>(className: "item-parameter__value");
        }
    }
}
