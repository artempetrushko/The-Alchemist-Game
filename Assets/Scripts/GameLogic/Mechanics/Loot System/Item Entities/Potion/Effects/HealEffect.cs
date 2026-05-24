using Cysharp.Threading.Tasks;
using GameLogic.Player;
using UnityEngine;
using Zenject;

namespace GameLogic.LootSystem
{
    [CreateAssetMenu(fileName = "Heal Potion Effect", menuName = "Game Configs/Items/Potions/Effect/Heal")]
    public class HealEffect : PotionEffect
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
                ApplyEffect();
            }
        }

        private async UniTask ApplyAsync()
        {
            var timer = _durationInSeconds;
            while (timer > 0)
            {
                ApplyEffect();

                await UniTask.WaitForSeconds(1);
                timer--;
            }
        }

        private void ApplyEffect() => _playerState.StateManager.AdjustHealth(_power);
    }
}