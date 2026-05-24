using System;
using GameLogic.EnvironmentExploration;
using R3;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ItemsContainerMenuComponent : IDisposable
    {
        private readonly Label _containerTitle;
        private readonly ListView _containedItemViewsContainer;
        private readonly ListView _controlsTipsSectionView;

        private readonly ItemsContainerService _itemsContainerService;

        public ItemsContainerMenuComponent(ItemsContainerService itemsContainerService)
        {
            _itemsContainerService = itemsContainerService;

            _itemsContainerService.OpenedContainerItems.Subscribe(items =>
            {

            });
        }

        public void Dispose()
        {

        }
    }
}