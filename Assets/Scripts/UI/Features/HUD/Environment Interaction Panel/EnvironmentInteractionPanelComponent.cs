using System;
using Controls;
using GameLogic.EnvironmentExploration;
using GameLogic.Player;
using R3;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace Scripts.UI
{
    public class EnvironmentInteractionPanelComponent : VisualElement, IDisposable, ITickable
    {
        private const float VIEW_OFFSET_MULTIPLIER = 3f;

        private readonly Label _interactiveObjectName;

        private readonly PlayerInteractor _playerInteractor;
        private readonly InputService _inputService;

        private Vector3 _worldPosition;

        public EnvironmentInteractionPanelComponent(PlayerInteractor playerInteractor, InputService inputService)
        {
            _playerInteractor = playerInteractor;
            _inputService = inputService;

            _playerInteractor.CurrentInteractiveObject.Subscribe(interactiveObject =>
            {
                //TODO: включать, когда есть объект

                _worldPosition = GetViewWorldPosition(interactiveObject);

                ShowCurrentInteractiveObjectControlsTips();
            });
        }

        public void Dispose()
        {
            
        }

        public void Tick()
        {
            if (enabledInHierarchy)
            {
                var cameraRelativeViewPosition = (Vector2)Camera.main.WorldToScreenPoint(_worldPosition);

                style.left = cameraRelativeViewPosition.x;
                style.top = cameraRelativeViewPosition.y;
            }
        }

        private void ShowCurrentInteractiveObjectControlsTips()
        {
            /*var controlsTips = _inputManager.GetControlTips(new[]
            {
                (InteractionDescription.GetLocalizedString(), _inputManager.PlayerActions.Player.Interact)
            });*/

            //TODO: реализовать подсказки по управлению
            //_view.ControlsTipsSectionView
        }

        private Vector3 GetViewWorldPosition(InteractiveObject interactiveObject)
        {
            var viewOffset = Vector3.zero;
            if (interactiveObject.TryGetComponent<MeshRenderer>(out var interactiveObjectMesh))
            {
                viewOffset.y = interactiveObjectMesh.bounds.size.y * VIEW_OFFSET_MULTIPLIER;
            }
            return interactiveObject.transform.position + viewOffset;
        }

        private void OnControlsChanged()
        {

        }
    }
}