using Cysharp.Threading.Tasks;
using GameLogic.Player;
using UnityEngine;
using Zenject;

namespace GameLogic.LootSystem
{
    [CreateAssetMenu(fileName = "Invul Potion Effect", menuName = "Game Configs/Items/Potions/Effect/Invul")]
    public class InvulEffect : PotionEffect
    {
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
        }

        private async UniTask ApplyAsync()
        {
            _playerState.StateManager.ToggleEffectProtection(true);

            var timer = _durationInSeconds;
            while (timer > 0)
            {
                await UniTask.WaitForSeconds(1);
                timer--;
            }

            _playerState.StateManager.ToggleEffectProtection(false);
        }
    }
}