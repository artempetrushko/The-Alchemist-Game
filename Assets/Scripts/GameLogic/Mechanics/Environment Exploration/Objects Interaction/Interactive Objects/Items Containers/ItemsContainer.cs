using System.Collections.Generic;
using GameLogic.LootSystem;
using UnityEngine;
using Zenject;

namespace GameLogic.EnvironmentExploration
{
    public class ItemsContainer : InteractiveObject
    {
        [SerializeField] private ItemsSpawnChancesTable _spawnChancesTable;
        [SerializeField] private GameObject _filledContainerEffect; //

        private ItemsContainerService _itemsContainerService;
        private List<Item> _containedItems = new();

        public List<Item> ContainedItems
        {
            get
            {
                if (_containedItems.Count == 0)
                {
                    _containedItems = ItemsSpawnManager.SpawnItems(_spawnChancesTable);
                }
                return _containedItems;
            }
        }

        [Inject]
        public void Construct(ItemsContainerService itemsContainerService)
        {
            _itemsContainerService = itemsContainerService;
        }

        public override void Interact() { }//=> _itemsContainerService.Show(this);

        public void SetFilledContainerEffectActive(bool isActive)
        {
            if (_filledContainerEffect != null)
            {
                _filledContainerEffect.SetActive(isActive);
            }
        }

        private void OnEnable()
        {
            SetFilledContainerEffectActive(true);
        }
    }
}