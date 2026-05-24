using System;
using System.Collections.Generic;
using Controls;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GameLogic;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

namespace Scripts.UI
{
    public class RunEndingPanelComponent : VisualElement, IDisposable
    {
        private readonly GameManager _gameManager;
        private readonly InputService _inputService;
        private readonly List<IDisposable> _disposables = new();

        [SerializeField] private CanvasGroup _actionButtonsContainer;
        [SerializeField] private ActionButtonComponent _returnToHubButton;
        [SerializeField] private ActionButtonComponent _exitToMainMenuButton;
        [SerializeField] private Image _background;

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image _messageIcon;
        [SerializeField] private TMP_Text _messageText;

        public RunEndingPanelComponent(GameManager gameManager, InputService inputService)
        {
            _gameManager = gameManager;
            _inputService = inputService;

            _gameManager.RunStatus
                .Subscribe(status =>
                {
                    if (status == null)
                    {
                        return;
                    }

                    _messageIcon.sprite = status.StatusIcon;
                    _messageText.text = status.StatusDescription.GetLocalizedString();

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

        private void OnReturnToHubButtonPressed() { }

        private void OnExitToMainMenuButtonPressed() { }

        public async UniTask ShowAsync()
        {
            //await _background.DOFade(0.75f, 1f).AsyncWaitForCompletion();
            await UniTask.WaitForSeconds(0.75f);
            await _canvasGroup.DOFade(1f, 1f).AsyncWaitForCompletion();
            await UniTask.WaitForSeconds(0.5f);
            await _actionButtonsContainer.DOFade(1f, 1f).AsyncWaitForCompletion();
        }
    }
}