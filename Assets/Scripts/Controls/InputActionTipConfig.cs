using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Controls
{
    [Serializable]
    public class InputActionTipConfig
    {
        [field: SerializeField]
        public string ActionName { get; private set; }
        [field: SerializeField]
        public LocalizedString Tip { get; private set; }
    }
}
