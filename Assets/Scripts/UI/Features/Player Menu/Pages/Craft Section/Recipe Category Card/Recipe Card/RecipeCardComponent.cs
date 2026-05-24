using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class RecipeCardComponent : VisualElement
    {
        public readonly Label recipeTitleText;
        public readonly Label recipeDescriptionText;
        public readonly Image recipeResultItemIcon;    

        public RecipeCardComponent()
        {
            recipeTitleText = this.Q<Label>(className: "recipe-card__title");
            recipeDescriptionText = this.Q<Label>(className: "recipe-card__description");
            recipeResultItemIcon = this.Q<Image>(className: "recipe-card__icon");
        }
    }
}