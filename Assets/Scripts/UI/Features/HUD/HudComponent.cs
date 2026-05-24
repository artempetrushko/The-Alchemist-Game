using System;
using Assets.Scripts.GameLogic;
using Controls;
using Cysharp.Threading.Tasks;
using GameLogic;
using GameLogic.Inventory;
using GameLogic.LootSystem;
using GameLogic.Player;
using GameLogic.QuestSystem;
using R3;
using UnityEngine;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class HudComponent : VisualElement, IDisposable
    {
        [SerializeField] private int _maxMessagesCount;
        [SerializeField] private int _messagesShowingTimeInSeconds;
        [SerializeField] private Label _locationTitle;
        [SerializeField] private Image _startBlackScreen;
        [SerializeField] private Label _locationTitleText;
        [SerializeField] private Label _questDescriptionText;

        [SerializeField] private Label _healthCounter;
        [SerializeField] private Image _healthBar;
        [SerializeField] private Image _healthBarFillingArea;

        [SerializeField] private ItemSlotComponent _leftWeaponSlotView;
        [SerializeField] private ItemSlotComponent _rightWeaponSlotView;
        [SerializeField] private ListView _quickAccessSlotViewsContainer;

        [SerializeField] private Image _progressBar;
        [SerializeField] private Image _progressBarFillingArea;

        private bool _isShowingStarted = false;
        private int _currentShowingTime = 0;

        private const int QUEST_SHOWING_TIME_IN_SECONDS = 5;

        private GameManager _gameManager;

        
        private bool _isQuestShown;

        //private HealthCounterConfig _healthCounterConfig;
        private HealthBarState _currentHealthBarState;
        private readonly PlayerState _playerState;
        private readonly InventoryService _inventoryService;
        private readonly QuestService _questService;
        private readonly InputService _inputService;

        public HudComponent(PlayerState playerState, InventoryService inventoryService, QuestService questService, InputService inputService)
        {
            _playerState = playerState;
            _inventoryService = inventoryService;
            _questService = questService;
            _inputService = inputService;

            _playerState.Health.Subscribe(health =>
            {

            });

            _gameManager.CurrentQuest.Subscribe(quest =>
            {

            });

            _inventoryService.ItemAdded.Subscribe(item =>
            {

            });
        }

        public async UniTask ShowLocationNameAsync(string locationTitle)
        {
            await ShowLocationTitleAsync(locationTitle, 1f);
            await UniTask.WaitForSeconds(5f);
            await HideLocationTitleAsync(0.5f);
        }

        public async UniTask HideStartBlackScreenAsync() => await PlayHideBlackScreenAnimationAsync(2f);



        

        public async UniTask PlayHideBlackScreenAnimationAsync(float duration)
        {
            //_startBlackScreen.gameObject.SetActive(true);
            //await _startBlackScreen
            //    .DOFade(0f, duration)
            //    .AsyncWaitForCompletion();
            //_startBlackScreen.gameObject.SetActive(false);
        }



        

        public async UniTask ShowLocationTitleAsync(string locationTitle, float duration)
        {
            _locationTitleText.text = "";

            var textAppearanceLatency = duration / locationTitle.Length;
            for (var i = 0; i < locationTitle.Length; i++)
            {
                _locationTitleText.text += locationTitle[i];
                await UniTask.WaitForSeconds(textAppearanceLatency);
            }
        }

        public async UniTask HideLocationTitleAsync(float duration)
        {
            var textHidingLatency = duration / _locationTitleText.text.Length;
            while (_locationTitleText.text.Length > 0)
            {
                _locationTitleText.text = _locationTitleText.text.Remove(_locationTitleText.text.Length - 1);
                await UniTask.WaitForSeconds(textHidingLatency);
            }
        }




        

        private async UniTask ShowQuestProgressAsync()
        {
            if (!_isQuestShown)
            {
                _isQuestShown = true;

                //_questProgressView.SetActive(true);
                //await _questProgressView.PlayFadeAnimation(1f, 1.5f);
                //await UniTask.WaitForSeconds(QUEST_SHOWING_TIME_IN_SECONDS);
                //await _questProgressView.PlayFadeAnimation(0f, 1.5f);
                //_questProgressView.SetActive(false);

                _isQuestShown = false;
            }
        }

        private void OnShowQuestProgressActionPerformed() => ShowQuestProgressAsync().Forget();




        


        public void SetQuestDescriptionText(string text) => _questDescriptionText.text = text;

        public async UniTask PlayFadeAnimation(float endValue, float duration) {}

















        



        private void ShowNewMessage(Item pickedItem)
        {
            //var availableItemPickingMessageView = _view.GetInactiveItemPickingMessageView();
            //if (availableItemPickingMessageView != null)
            //{
            //    availableItemPickingMessageView.SetActive(true);
            //}
            //else
            //{
            //    availableItemPickingMessageView = _view.GetItemPickingMessageViewByIndex(_config.MaxMessagesCount - 1);
            //    availableItemPickingMessageView.SetAsFirstSibling();
            //}

            //availableItemPickingMessageView.SetItemIcon(pickedItem.Icon);

            //var itemsCount = pickedItem is StackableItem stackableItem
            //    ? stackableItem.Count.Value
            //    : 1;
            //availableItemPickingMessageView.SetItemsCountText($"+{itemsCount}");
        }

        private async UniTask StartMessagesShowingTimerAsync()
        {
            _isShowingStarted = true;

            //while (_currentShowingTime < _config.MessagesShowingTimeInSeconds)
            //{
            //    await UniTask.WaitForSeconds(1f);
            //    _currentShowingTime++;
            //}

            //_view.DisableAllItemPickingMessageViews();
            _isShowingStarted = false;
        }

        private void OnItemPicked()
        {
            //ShowNewMessage(signal.Item);

            //_currentShowingTime = 0;
            //if (!_isShowingStarted)
            //{
            //    StartMessagesShowingTimerAsync().Forget();
            //}
        }



        

        private void SetCurrentHealthBarState(int health)
        {
            //foreach (var healthBarState in _healthCounterConfig.HealthBarStates)
            //{
            //    if (health >= healthBarState.MinHealthPercentage && health <= healthBarState.MaxHealthPercentage)
            //    {
            //        _currentHealthBarState = healthBarState;
            //        break;
            //    }
            //}
        }

        private void OnPlayerHealthChanged()
        {
            //_healthCounter.text = $"{signal.Health}/{signal.MaxHealth}";

            //if (signal.Health < _currentHealthBarState.MinHealthPercentage || signal.Health > _currentHealthBarState.MaxHealthPercentage)
            //{
            //    SetCurrentHealthBarState(signal.Health);
            //}
            //_healthBar.sprite = _currentHealthBarState.HealthBarSprite;
            //_healthBarFillingArea.sprite = _currentHealthBarState.HealthBarFillingAreaSprite;
            //_healthBarFillingArea.fillAmount = (float)signal.Health / signal.MaxHealth;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}