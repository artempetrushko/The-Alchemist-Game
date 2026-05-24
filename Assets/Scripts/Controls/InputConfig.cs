using Assets.Scripts.Controls;
using UnityEngine;

namespace Controls
{
    [CreateAssetMenu(fileName = "Input Config", menuName = "Game Configs/Input/Input Config")]
    public class InputConfig : ScriptableObject
    {
        [SerializeField] private string _gamepadSchemeName;
        [SerializeField] private string _keyboardMouseSchemeName;
        [SerializeField] private GamepadButtonConfig[] _gamepadButtonConfigs;
        [SerializeField] private InputActionMapTipsConfig[] _inputActionMapTipsConfigs;

        public string GamepadSchemeName => _gamepadSchemeName;
        public string KeyboardMouseSchemeName => _keyboardMouseSchemeName;
        public GamepadButtonConfig[] GamepadButtonConfigs => _gamepadButtonConfigs;
        public InputActionMapTipsConfig[] InputActionMapTipsConfigs => _inputActionMapTipsConfigs;
    }
}