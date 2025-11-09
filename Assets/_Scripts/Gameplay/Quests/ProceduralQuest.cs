using System.Collections.Generic;

[System.Serializable]
public class ProceduralQuest
{
    public string questId;
    public string questTitle;
    public string questDescription;
    public QuestType questType;
    public int seed;

    // Progress
    public int targetAmount;
    public int currentProgress;
    public bool isCompleted;

    // Quest specific data
    public string targetResource;
    public string targetEnemy;
    public string targetItem;
    public PlanetType targetPlanetType;

    // Rewards
    public int rewardXP;
    public List<string> rewardItems;
}

public enum QuestType
{
    Gather,  // Collect X resources
    Kill,    // Defeat X enemies
    Explore, // Visit X planets
    Craft    // Create X items
}