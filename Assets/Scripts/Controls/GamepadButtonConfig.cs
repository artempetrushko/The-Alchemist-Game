using System;
using UnityEngine;

namespace Assets.Scripts.Controls
{
    [Serializable]
    public class GamepadButtonConfig
    {
        [SerializeField] private Sprite _icon;
        [SerializeField] private string[] _displayNames;

        public Sprite Icon => _icon;
        public string[] DisplayNames => _displayNames;
    }
}