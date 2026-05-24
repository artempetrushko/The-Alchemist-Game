using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.PlayerMenu.Craft
{
    public class RecipeCategoryCardComponent : MonoBehaviour
    {
        [SerializeField] private TMP_Text _categoryTitleText;
        [SerializeField] private Button _buttonComponent;       
        [SerializeField] private GameObject _recipeCardViewsContainer;

        public void SetTitleText(string text) => _categoryTitleText.text = text;
    }
}