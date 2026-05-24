using System;
using System.Linq;
using Assets.Scripts.Controls;
using UnityEngine.InputSystem;
using Zenject;

namespace Controls
{
    public class InputService
    {
        private readonly InputConfig _inputConfig;
        private readonly PlayerInput _playerInput;
        public readonly PlayerInputActions playerActions;

        private string _currentActionMap;
        private string _previousActionMap;

        //TODO: добавить конфиги подсказок для всех раскладок
        public InputService(PlayerInput playerInput, InputConfig inputConfig)
        {
            _playerInput = playerInput;
            _inputConfig = inputConfig;

            playerActions = new PlayerInputActions();
            //_currentActionMap = _inputConfig.DefaultActionMap;

            _playerInput.controlsChangedEvent.AddListener(OnControlsChanged);       
        }

        //public void SetActionMap(PlayerInputActionMap actionMap)
        //{
        //    _previousActionMap = _currentActionMap;

        //    _currentActionMap = actionMap;
        //    _playerInput.SwitchCurrentActionMap(_currentActionMap.Name); 
        //}

        //public void SetPreviousActionMap()
        //{
        //    //TODO: паттерн Memento
        //    //_currentActionMap = _previousActionMap;

        //    _playerInput.SwitchCurrentActionMap(_currentActionMap.Name);

        //    _previousActionMap = null;
        //}

        //public DetailedControlTip[] GetCurrentControlTips() => GetControlTips(_currentActionMap.GetActionInfos());

        public ControlTip[] GetControlTips((string name, InputAction inputAction)[] actionInfos)
        {
            var controlTips = new ControlTip[actionInfos.Length];
            for (var i = 0; i < controlTips.Length; i++)
            {
                if (_playerInput.currentControlScheme == _inputConfig.KeyboardMouseSchemeName)
                {
                    //controlTips[i] = new ControlTip(actionInfos[i].name, actionInfos[i].inputAction.controls[0].displayName);
                }
                else if (_playerInput.currentControlScheme == _inputConfig.GamepadSchemeName)
                {
                    var actionControl = actionInfos[i].inputAction.controls.First(x => x.device.name.Contains("Gamepad"));
                    var keyIcon = _inputConfig.GamepadButtonConfigs.First(config => config.DisplayNames.Contains(actionControl.displayName)).Icon;
                    //controlTips[i] = new ControlTip(actionInfos[i].name, actionInfos[i].inputAction.controls[0].displayName);
                }
            }
            return controlTips;
        }

        private void OnControlsChanged(PlayerInput playerInput) { }
    }
}