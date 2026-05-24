using System;
using System.Collections.Generic;
using Controls;
using GameLogic.EnvironmentExploration;
using GameLogic.Inventory;
using R3;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace GameLogic.Player
{
    public class PlayerItemPicker : MonoBehaviour
    {
        private readonly ReactiveProperty<List<PickableItem>> _availablePickableItems = new(new List<PickableItem>());
        private readonly List<IDisposable> _disposables = new();
        private InventoryService _inventoryService;
        private InputService _inputService; 

        public ReadOnlyReactiveProperty<List<PickableItem>> AvailablePickableItems => _availablePickableItems;

        [Inject]
        public void Construct(InventoryService inventoryService, InputService inputService)
        {
            _inventoryService = inventoryService;
            _inputService = inputService;

            _inputService.playerActions.Player.PickItem.performed += OnPickItemActionPerformed;
            _inventoryService.ItemAdded
                .Subscribe(item =>
                {
                    //TODO
                })
                .AddTo(_disposables);
            
        }

        private void OnDestroy()
        {
            _inputService.playerActions.Player.PickItem.performed -= OnPickItemActionPerformed;

            foreach (var disposable in _disposables)
            {
                disposable.Dispose();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<PickableItem>(out var pickableItem))
            {
                _availablePickableItems.Value.Add(pickableItem);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent<PickableItem>(out var pickableItem))
            {
                _availablePickableItems.Value.Remove(pickableItem);
            }
        }

        private void OnPickItemActionPerformed(InputAction.CallbackContext context)
        {
            if (_availablePickableItems.Value.Count > 0)
            {
                foreach (var pickableItem in _availablePickableItems.Value)
                {
                    _inventoryService.TryAddItem(pickableItem.ItemState);
                }
            }
        }
    }
}