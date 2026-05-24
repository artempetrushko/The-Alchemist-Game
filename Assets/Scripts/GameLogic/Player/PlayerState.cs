using R3;
using UnityEngine;
using Zenject;

namespace GameLogic.Player
{
    public class PlayerState : MonoBehaviour
    {
        [SerializeField] private ABC_StateManager _stateManager;
        public ABC_StateManager StateManager => _stateManager;

        private readonly ReactiveProperty<int> _health = new();
        private readonly ReactiveProperty<int> _maxHealth = new();

        public ReadOnlyReactiveProperty<int> Health => _health;
        public ReadOnlyReactiveProperty<int> MaxHealth => _maxHealth;

        private void Update()
        {
            _health.Value = (int)_stateManager.currentHealth;
            _maxHealth.Value = (int)_stateManager.currentMaxHealth;
        }





        public readonly ABC_Controller PlayerController;
        private ABC_Controller.Weapon _currentWeaponEntity;

        //private void OnWeaponChanged(WeaponChangedSignal signal)
        //{
        //    PlayerController.DisableWeapon(_currentWeaponEntity.weaponID);
        //    if (signal.Weapon == null)
        //    {
        //        _currentWeaponEntity = null;
        //        return;
        //    }

        //    _currentWeaponEntity = signal.Weapon.LinkedABCWeapon;
        //    PlayerController.EnableWeapon(_currentWeaponEntity.weaponID);

        //    _currentWeaponEntity.weaponGraphics[0].weaponObjMainGraphic.GameObject = signal.Weapon.PhysicalRepresentation.gameObject;
        //    _currentWeaponEntity.weaponGraphics[0].CreateGraphicObject();
        //    _currentWeaponEntity.CreateObjectPools();
        //}
    }
}