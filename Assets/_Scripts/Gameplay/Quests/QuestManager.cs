using UnityEngine;
using System.Collections.Generic;
using System;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    #region Active Quests
    [Header("Active Quests")]
    [SerializeField] private List<ProceduralQuest> activeQuests = new List<ProceduralQuest>();
    [SerializeField] private int maxActiveQuests = 3;

    public List<ProceduralQuest> ActiveQuests => activeQuests;
    #endregion

    #region Completed Quests
    private HashSet<string> completedQuestIds = new HashSet<string>();
    public int TotalCompletedQuests => completedQuestIds.Count;
    #endregion

    #region Events
    public event Action<ProceduralQuest> OnQuestAdded;
    public event Action<ProceduralQuest> OnQuestCompleted;
    public event Action<ProceduralQuest> OnQuestProgressUpdated;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Generate initial quests
        GenerateInitialQuests();
    }

    private void GenerateInitialQuests()
    {
        if (UniverseManager.Instance == null)
            return;

        // Generate starting quests
        for (int i = 0; i < 2; i++)
        {
            ProceduralQuest quest = QuestGenerator.GenerateQuest(
                UniverseManager.Instance.SeedHash + i,
                GameManager.Instance.CurrentPlanet
            );

            AddQuest(quest);
        }
    }

    #region Quest Management
    public void AddQuest(ProceduralQuest quest)
    {
        if (activeQuests.Count >= maxActiveQuests)
        {
            Debug.LogWarning("Maximum active quests reached!");
            return;
        }

        activeQuests.Add(quest);
        OnQuestAdded?.Invoke(quest);

        Debug.Log($"Quest added: {quest.questTitle}");
    }

    public void UpdateQuestProgress(string questId, int progress)
    {
        ProceduralQuest quest = activeQuests.Find(q => q.questId == questId);

        if (quest != null)
        {
            quest.currentProgress = Mathf.Min(progress, quest.targetAmount);
            OnQuestProgressUpdated?.Invoke(quest);

            // Check if completed
            if (quest.currentProgress >= quest.targetAmount && !quest.isCompleted)
            {
                CompleteQuest(quest);
            }
        }
    }

    public void IncrementQuestProgress(string questId, int amount = 1)
    {
        ProceduralQuest quest = activeQuests.Find(q => q.questId == questId);

        if (quest != null)
        {
            UpdateQuestProgress(questId, quest.currentProgress + amount);
        }
    }

    public void CompleteQuest(ProceduralQuest quest)
    {
        quest.isCompleted = true;
        completedQuestIds.Add(quest.questId);

        // Give rewards
        GiveQuestRewards(quest);

        OnQuestCompleted?.Invoke(quest);

        // Remove from active quests
        activeQuests.Remove(quest);

        Debug.Log($"Quest completed: {quest.questTitle}");

        // Generate new quest
        GenerateNewQuest();
    }

    private void GiveQuestRewards(ProceduralQuest quest)
    {
        // TODO: Implement reward system
        Debug.Log($"Giving rewards: XP={quest.rewardXP}, Items={quest.rewardItems?.Count ?? 0}");
    }

    private void GenerateNewQuest()
    {
        if (activeQuests.Count < maxActiveQuests && UniverseManager.Instance != null)
        {
            ProceduralQuest newQuest = QuestGenerator.GenerateQuest(
                UniverseManager.Instance.SeedHash + UnityEngine.Random.Range(1000, 9999),
                GameManager.Instance.CurrentPlanet
            );

            AddQuest(newQuest);
        }
    }
    #endregion

    #region Quest Triggers
    public void OnResourceMined(string resourceType)
    {
        foreach (var quest in activeQuests)
        {
            if (quest.questType == QuestType.Gather && quest.targetResource == resourceType)
            {
                IncrementQuestProgress(quest.questId);
            }
        }
    }

    public void OnEnemyKilled(string enemyType)
    {
        foreach (var quest in activeQuests)
        {
            if (quest.questType == QuestType.Kill && quest.targetEnemy == enemyType)
            {
                IncrementQuestProgress(quest.questId);
            }
        }
    }

    public void OnPlanetExplored(PlanetType planetType)
    {
        foreach (var quest in activeQuests)
        {
            if (quest.questType == QuestType.Explore && quest.targetPlanetType == planetType)
            {
                IncrementQuestProgress(quest.questId);
            }
        }
    }
    #endregion

    #region Save/Load
    public List<QuestData> GetSaveData()
    {
        List<QuestData> questData = new List<QuestData>();

        foreach (var quest in activeQuests)
        {
            questData.Add(new QuestData
            {
                questId = quest.questId,
                progress = quest.currentProgress,
                isCompleted = quest.isCompleted
            });
        }

        return questData;
    }

    public void LoadQuests(List<QuestData> questData)
    {
        // TODO: Implement quest loading from save data
        Debug.Log($"Loading {questData.Count} quests");
    }
    #endregion
}