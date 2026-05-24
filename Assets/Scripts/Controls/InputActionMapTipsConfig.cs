using System;
using UnityEngine;

namespace Controls
{
    [Serializable]
    public class InputActionMapTipsConfig 
    {
        [field: SerializeField]
        public string ActionMapName { get; private set; }
        [field: SerializeField]
        public InputActionTipConfig[] ActionTipConfigs { get; private set; } 
    }
}
