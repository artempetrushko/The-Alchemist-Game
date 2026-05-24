using R3;

namespace GameLogic.QuestSystem
{
    public class QuestService
    {
        private ReactiveProperty<Quest> _currentQuest = new();

        public ReadOnlyReactiveProperty<Quest> CurrentQuest => _currentQuest;

        public void StartFirstQuest(Quest quest, GameProgress gameProgress)
        {
            _currentQuest.Value = quest;
            UpdateCurrentQuestInfo(gameProgress);
        }

        public void UpdateCurrentQuestInfo(GameProgress gameProgress)
        {
            if (_currentQuest.Value.IsCompleted(gameProgress))
            {
                _currentQuest.Value = _currentQuest.Value.NextQuest;
            }
        }
    }
}