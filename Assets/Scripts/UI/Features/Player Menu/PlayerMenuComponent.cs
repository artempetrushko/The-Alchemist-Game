using System;
using System.Collections.Generic;
using Controls;
using R3;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace GameLogic.PlayerMenu
{
    public class PlayerMenuComponent : VisualElement, IDisposable
    {
        private readonly ListView _sectionButtonsContainer;
        private readonly ControlTipComponent _leftSwitchSectionTipView;
        private readonly ControlTipComponent _rightSwitchSectionTipView;
        private readonly ListView _controlTipsContainer;
        private readonly Image _movingItemIcon;

        private readonly PlayerMenuService _playerMenuService;

        public PlayerMenuComponent(PlayerMenuService playerMenuService)
        {
            _playerMenuService = playerMenuService;

            _playerMenuService.OpenedSection.Subscribe(openedSection =>
            {

            });
        }

        public void Dispose()
        {

        }

        private void OnNavigatePlayerMenuActionPerformed(InputAction.CallbackContext context)
        {
            var inputValue = context.ReadValue<Vector2>().x;
            //CurrentSectionButtonNumber = Mathf.Clamp(CurrentSectionButtonNumber + (int)inputValue, 1, playerMenuNavigationSectionView.SectionButtonsCount);
        }

        private void OnNavigateSectionActionPerformed(InputAction.CallbackContext context)
        {
            var inputValue = context.ReadValue<Vector2>();
        }

        private void CreateSectionButtons()
        {
            var sectionButtonDatas = new List<(Sprite sectionIcon, UnityAction buttonAction)>();
            /*for (var i = 1; i <= playerMenuMechanicsDatas.Length; i++)
            {
                var sectionNumber = i;
                sectionButtonDatas.Add((playerMenuMechanicsDatas[i - 1].SectionIcon, () => CurrentSectionButtonNumber = sectionNumber));
            }*/
            
        }

        /*public void UpdateControlTipViews(DetailedControlTip[] controlTips)
        {
            _controlsTipsSectionView.DetailedControlTipViewsContainer.transform.DeleteAllChildren();

            foreach (var controlTip in controlTips)
            {
                var controlTipView = Object.Instantiate(_detailedControlTipViewPrefab, _controlsTipsSectionView.DetailedControlTipViewsContainer.transform);
                controlTipView.SetInfo(controlTip);
            }
        }*/




        //public static ItemSlot ItemMovingStartSlot;

        //private const float MOVING_ITEM_VIEW_SCALE = 1.15f;

        //private MovingItemView _movingItemView;

        //public ItemSlotService(MovingItemView movingItemView)
        //{
        //    _movingItemView = movingItemView;

        //    _movingItemView.DraggingStarted += OnDraggingStarted;
        //    _movingItemView.DraggingStay += OnDraggingStay;
        //    _movingItemView.DraggingFinished += OnDraggingFinished;
        //}

        //public void Dispose()
        //{
        //    _movingItemView.DraggingStarted -= OnDraggingStarted;
        //    _movingItemView.DraggingStay -= OnDraggingStay;
        //    _movingItemView.DraggingFinished -= OnDraggingFinished;

        //}

        //private void SetCursorActive(bool isActive)
        //{
        //    Cursor.lockState = isActive ? CursorLockMode.None : CursorLockMode.Locked;
        //    Cursor.visible = isActive;
        //}

        //private void OnItemDraggingRequested()
        //{
        //    if (signal.SelectedSlot.ContainedItem != null)
        //    {
        //        ItemMovingStartSlot = signal.SelectedSlot;

        //        _movingItemView.SetActive(true);
        //        _movingItemView.SetPosition(ItemMovingStartSlot.View.ItemIconPosition);
        //        _movingItemView.SetItemIcon(ItemMovingStartSlot.ContainedItem.Icon);
        //    }
        //}

        //private void OnDraggingStarted(PointerEventData eventData) => _movingItemView.SetActive(true);

        //private void OnDraggingStay(PointerEventData eventData) => _movingItemView.SetPosition(Input.mousePosition);

        //private void OnDraggingFinished(PointerEventData eventData)
        //{
        //    _movingItemView.SetActive(false);
        //    ItemMovingStartSlot = null;
        //}

        //private void OnItemMovingStarted()
        //{
        //    ItemMovingStartSlot = signal.StartItemSlot;
        //    ItemMovingStartSlot.SetContentVisible(false);

        //    SetCursorActive(false);
        //    _movingItemView.SetActive(true);
        //    _movingItemView.SetPosition(ItemMovingStartSlot.View.ItemIconPosition);
        //    _movingItemView.SetLocalScale(new Vector3(MOVING_ITEM_VIEW_SCALE, MOVING_ITEM_VIEW_SCALE, 1));
        //    _movingItemView.SetItemIcon(ItemMovingStartSlot.ContainedItem.Icon);
        //}

        //private void OnSelectedItemSlotChanged() => _movingItemView.transform.position = signal.SelectedItemSlot.View.ItemIconPosition;

        //private void OnItemMovingFinished()
        //{
        //    signal.DestinationItemSlot.TryPlaceItemFromOtherSlot(ItemMovingStartSlot);

        //    _movingItemView.SetActive(false);

        //    ItemMovingStartSlot = null;
        //    SetCursorActive(true);

        //}
    }
}