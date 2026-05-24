using Cysharp.Threading.Tasks;
using GameLogic.Player;
using UnityEngine;
using Zenject;

namespace GameLogic.LootSystem
{
    [CreateAssetMenu(fileName = "Protection Potion Effect", menuName = "Game Configs/Items/Potions/Effect/Protection")]
    public class ProtectionEffect : PotionEffect
    {
        [SerializeField] private int _power;
        [SerializeField] private int _durationInSeconds;

        private PlayerState _playerState;

        [Inject]
        public void Construct(PlayerState playerState)
        {
            _playerState = playerState;
        }

        public override void Apply()
        {
            if (_durationInSeconds > 0)
            {
                ApplyAsync().Forget();
            }
            else
            {
                _playerState.StateManager.AdjustMeleeDamageMitigationPercentage(_power);
            }
        }

        private async UniTask ApplyAsync()
        {
            _playerState.StateManager.AdjustMeleeDamageMitigationPercentage(_power);

            var timer = _durationInSeconds;
            while (timer > 0)
            {
                await UniTask.WaitForSeconds(1);
                timer--;
            }

            _playerState.StateManager.AdjustMeleeDamageMitigationPercentage(-_power);
        }
    }
}