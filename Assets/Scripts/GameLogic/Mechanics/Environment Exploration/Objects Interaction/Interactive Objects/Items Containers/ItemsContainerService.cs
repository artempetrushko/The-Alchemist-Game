using System.Collections.Generic;
using GameLogic.LootSystem;
using R3;

namespace GameLogic.EnvironmentExploration
{
    public class ItemsContainerService
    {
        public readonly ReactiveProperty<List<Item>> OpenedContainerItems = new(new List<Item>());
        public readonly ReactiveProperty<Item> FocusedItem;
    }
}