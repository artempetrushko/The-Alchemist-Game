using GameLogic.LootSystem;

namespace GameLogic.PlayerMenu
{
    public class SelectIngredientInteraction : ItemsInteraction, IInteractionExecutable, IInteractionCancelable
    {
        public override void Activate(ItemSlot<Item> selectedItemSlot)
        {
            throw new System.NotImplementedException();
        }

        public void Execute()
        {
            throw new System.NotImplementedException();
        }

        public void CancelInteraction()
        {
            throw new System.NotImplementedException();
        }

        public override bool CheckAvailability()
        {
            throw new System.NotImplementedException();
        }
    }
}