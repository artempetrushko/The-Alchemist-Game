using GameLogic.EnvironmentExploration;
using R3;
using UnityEngine;

namespace GameLogic.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        private readonly ReactiveProperty<InteractiveObject> _currentInteractiveObject = new();

        public ReadOnlyReactiveProperty<InteractiveObject> CurrentInteractiveObject => _currentInteractiveObject;

        private void OnTriggerStay(Collider other)
        {
            if (other.TryGetComponent<InteractiveObject>(out var potentialInteractiveObject))
            {
                _currentInteractiveObject.Value = potentialInteractiveObject;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<InteractiveObject>() != null)
            {
                _currentInteractiveObject.Value = null;
            }
        }
    }
}