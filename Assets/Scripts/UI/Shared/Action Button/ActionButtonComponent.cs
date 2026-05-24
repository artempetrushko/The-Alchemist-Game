using Controls;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ActionButtonComponent : VisualElement
    {
        public readonly ControlTipComponent controlTipComponent;

        public ActionButtonComponent()
        {
            controlTipComponent = this.Q<ControlTipComponent>();
        }
    }
}