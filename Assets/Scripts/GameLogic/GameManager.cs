using System.Linq;
using Assets.Scripts.GameLogic;
using Cysharp.Threading.Tasks;
using GameLogic.QuestSystem;
using R3;

namespace GameLogic
{
    public class GameManager
    {
        public ReactiveProperty<Quest> CurrentQuest { get; private set; }

        private readonly GameConfig _gameConfig;
        private readonly GameProgress _gameProgress;
        private readonly QuestService _questService;

        private ReactiveProperty<RunEndingStatusData> _runStatus = new(null);

        public ReadOnlyReactiveProperty<RunEndingStatusData> RunStatus => _runStatus;

        public GameManager(GameConfig gameConfig, QuestService questService)
        {
            _gameConfig = gameConfig;
            _gameProgress = new GameProgress();
        }

        public async UniTask StartGameAsync()
        {
            _questService.StartFirstQuest(_gameConfig.StartQuest, _gameProgress);
        }

        public void FinishRun()
        {
            _runStatus.Value = _gameConfig.StatusDatas.First(statusData => statusData.Status == RunEndingStatus.Completion);
        }
    }
}