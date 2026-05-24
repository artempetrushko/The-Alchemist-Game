using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using GameLogic;
using GameLogic.LootSystem;
using GameLogic.PlayerMenu;
using R3;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class ItemDescriptionPanelComponent : VisualElement, IDisposable
    {
        private const float PANEL_APPEARANCE_LATENCY_IN_SECONDS = 1f;
        private const float PANEL_POSITION_OFFSET_COEF_X = 0.15f;
        private const float PANEL_POSITION_OFFSET_COEF_Y = 0.3f;

        private readonly Label _itemTitleText;
        private readonly Label _itemDescriptionText;
        private readonly ListView _itemParameters;

        private PlayerMenuService _playerMenuService;

        public ItemDescriptionPanelComponent(PlayerMenuService playerMenuService)
        {
            _playerMenuService = playerMenuService;

            _playerMenuService.SelectedSlot.Subscribe(itemSlot =>
            {
                ShowPanelAsync(itemSlot).Forget();
            });
        }

        public void Dispose()
        {
        }

        private async UniTask ShowPanelAsync(ItemSlot<Item> selectedItemSlot)
        {
            //SetActive(true);

            //transform.position = selectedItemSlot.GetAdditionalPanelPosition(Rect);

            //SetPanelContent(selectedItemSlot.ContainedItem);

            //await UniTask.WaitForSeconds(PANEL_APPEARANCE_LATENCY_IN_SECONDS);

            //SetVisible(true);
        }

        private void SetPanelContent(Item item)
        {
            _itemTitleText.text = item.Title.GetLocalizedString();
            _itemDescriptionText.text = item.Description.GetLocalizedString();

            var namedItemParams = item.GetType().GetProperties()
                .Where(property => typeof(IFormattedItemParameter).IsAssignableFrom(property.PropertyType))
                .Select(property => property.GetValue(item) as IFormattedItemParameter)
                .ToList();
            for (var i = 0; i < namedItemParams.Count; i++)
            {
                var (paramName, formattedParamValue) = namedItemParams[i].GetFormattedParamInfo();

                //var parameterView = GetOrCreateParameterViewByIndex(i);
                //parameterView.SetActive(true);
                //parameterView.SetParameterTitleText(paramName);
                //parameterView.SetParameterValueText(formattedParamValue);
                //TODO: доделать
            }
        }



        //public Vector3 GetAdditionalPanelPosition(Rect additionalPanelRect)
        //{
        //    var itemSlotPosition = View.transform.position;
        //    var itemSlotRect = View.GetComponent<RectTransform>().rect;

        //    Vector2 offsetVector;
        //    if (Screen.width - (itemSlotPosition.x + itemSlotRect.width / 2) > additionalPanelRect.width + PANEL_POSITION_OFFSET_COEF_X)
        //    {
        //        offsetVector = new Vector2(PANEL_POSITION_OFFSET_COEF_X, itemSlotRect.height);
        //    }
        //    else if (itemSlotPosition.x - itemSlotRect.width / 2 > additionalPanelRect.width + PANEL_POSITION_OFFSET_COEF_X)
        //    {
        //        offsetVector = new Vector2(-PANEL_POSITION_OFFSET_COEF_X, itemSlotRect.height);
        //    }
        //    else if (Screen.height - (itemSlotPosition.y + itemSlotRect.height / 2) > additionalPanelRect.height + PANEL_POSITION_OFFSET_COEF_Y)
        //    {
        //        offsetVector = new Vector2(0, PANEL_POSITION_OFFSET_COEF_Y);
        //    }
        //    else
        //    {
        //        offsetVector = new Vector2(0, -PANEL_POSITION_OFFSET_COEF_Y);
        //    }

        //    return itemSlotPosition + (Vector3)offsetVector;
        //}
    }
}