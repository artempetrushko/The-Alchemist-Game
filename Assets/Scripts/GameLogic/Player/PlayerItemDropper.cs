using System;
using System.Collections.Generic;
using GameLogic.Inventory;
using R3;
using UnityEngine;
using Zenject;

namespace GameLogic.Player
{
    public class PlayerItemDropper : MonoBehaviour, IDisposable
    {
        [SerializeField] private Transform _droppedItemsSpawnPoint;

        private InventoryService _inventoryService;
        private List<IDisposable> _disposables = new();

        [Inject]
        public void Construct(InventoryService inventoryService)
        {
            _inventoryService = inventoryService;

            _inventoryService.ItemDropped
                .Subscribe(item =>
                {
                    var droppedItem = Instantiate(item.PhysicalRepresentation, _droppedItemsSpawnPoint.transform);
                    droppedItem.ItemState = item;
                })
                .AddTo(_disposables);
        }

        public void Dispose()
        {
            foreach (var disposable in _disposables)
            {
                disposable.Dispose();
            }
        }
    }
}