using Assets.Scripts.UI.Pages.HUD;
using Controls;
using GameLogic.PlayerMenu;
using Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace GameLogic
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private GameConfig _gameConfig;
        [Space]
        [SerializeField] private InputConfig _inputConfig;
        [SerializeField] private PlayerInput _playerInput;

        public override void InstallBindings()
        {
            AddGameplayServices();
            AddInputSystem();
            AddUiComponents();
        }

        private void AddGameplayServices()
        {
            Container.Bind<GameManager>().AsSingle().NonLazy();
            Container.Bind<GameConfig>().FromScriptableObject(_gameConfig).AsSingle().NonLazy();
        }

        private void AddUiComponents()
        {
            Container.Bind<ItemsContainerMenuComponent>().AsSingle().NonLazy();
            Container.Bind<EnvironmentInteractionPanelComponent>().AsSingle().NonLazy();
            Container.Bind<HudComponent>().AsSingle().NonLazy();
            Container.Bind<ItemDescriptionPanelComponent>().AsSingle().NonLazy();
            Container.Bind<ItemSlotContextMenuComponent>().AsSingle().NonLazy();
            Container.Bind<ItemsCountSelectPanelComponent>().AsSingle().NonLazy();
            Container.Bind<PlayerMenuComponent>().AsSingle().NonLazy();
            Container.Bind<RunEndingPanelComponent>().AsSingle().NonLazy();
            Container.Bind<InventoryComponent>().AsSingle().NonLazy();
        }

        private void AddInputSystem()
        {
            Container.Bind<InputService>().AsSingle().NonLazy();
            Container.Bind<InputConfig>().FromScriptableObject(_inputConfig).AsSingle().NonLazy();
            Container.Bind<PlayerInput>().FromInstance(_playerInput).AsSingle().NonLazy();
        }
    }
}