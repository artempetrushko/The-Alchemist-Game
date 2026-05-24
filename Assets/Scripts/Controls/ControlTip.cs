using UnityEngine;

namespace Assets.Scripts.Controls
{
    public class ControlTip
    {
        public readonly string KeyName;
        public readonly Sprite KeyIcon;
        public readonly string ActionTitle;

        public ControlTip(string keyName)
        {
            KeyName = keyName;
        }

        public ControlTip(Sprite keyIcon)
        {
            KeyIcon = keyIcon;
        }
    }
}