using Assets.Scripts.Controls;
using UnityEngine;
using UnityEngine.UIElements;

namespace Controls
{
    public class ControlTipComponent : VisualElement
    {
        private readonly Label _keyName;
        private readonly Image _gamepadKeyIcon;
        private readonly Label _actionTitleText;

        private readonly InputService _inputService;

        private ControlTip _controlTip;

        public ControlTipComponent(InputService inputService)
        {
            _inputService = inputService;
        }

        public void Bind(ControlTip tip)
        {

        }

        private void UpdateKeyIcon()
        {

        }
    }
}