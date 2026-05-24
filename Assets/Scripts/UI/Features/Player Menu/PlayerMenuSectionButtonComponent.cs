using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class PlayerMenuSectionButtonComponent : VisualElement
    {
        public readonly Image SectionIcon;

        public PlayerMenuSectionButtonComponent()
        {
            SectionIcon = this.Q<Image>(className: "player-menu-section-button__icon");
        }
    }
}
