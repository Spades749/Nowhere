using UnityEngine;
using System.Collections.Generic;

public static class QuestGenerator
{
    private static readonly string[] gatherVerbs = { "Collect", "Gather", "Mine", "Harvest" };
    private static readonly string[] killVerbs = { "Defeat", "Eliminate", "Hunt", "Destroy" };
    private static readonly string[] exploreVerbs = { "Visit", "Explore", "Discover", "Scout" };

    public static ProceduralQuest GenerateQuest(int seed, PlanetData currentPlanet)
    {
        System.Random random = new System.Random(seed);

        QuestType type = ChooseQuestType(random, currentPlanet);

        ProceduralQuest quest = new ProceduralQuest
        {
            questId = GenerateQuestId(seed),
            questType = type,
            seed = seed
        };

        switch (type)
        {
            case QuestType.Gather:
                GenerateGatherQuest(quest, random, currentPlanet);
                break;

            case QuestType.Kill:
                GenerateKillQuest(quest, random, currentPlanet);
                break;

            case QuestType.Explore:
                GenerateExploreQuest(quest, random);
                break;

            case QuestType.Craft:
                GenerateCraftQuest(quest, random);
                break;
        }

        return quest;
    }

    private static QuestType ChooseQuestType(System.Random random, PlanetData currentPlanet)
    {
        if (currentPlanet == null)
        {
            return random.NextDouble() < 0.7 ? QuestType.Explore : QuestType.Craft;
        }
        else
        {
            float roll = (float)random.NextDouble();

            if (roll < 0.4f)
                return QuestType.Gather;
            else if (roll < 0.7f)
                return QuestType.Kill;
            else if (roll < 0.9f)
                return QuestType.Explore;
            else
                return QuestType.Craft;
        }
    }

    private static void GenerateGatherQuest(ProceduralQuest quest, System.Random random, PlanetData planet)
    {
        string resource = ChooseResourceForPlanet(random, planet?.planetType ?? PlanetType.Rocky);
        int amount = random.Next(5, 20);

        quest.targetResource = resource;
        quest.targetAmount = amount;
        quest.currentProgress = 0;

        string verb = gatherVerbs[random.Next(gatherVerbs.Length)];
        quest.questTitle = $"{verb} {amount} {resource}";
        quest.questDescription = $"Collect {amount} units of {resource} from {planet?.planetName ?? "any planet"}.";

        quest.rewardXP = amount * 10;
        quest.rewardItems = new List<string> { "Credits" };
    }

    private static void GenerateKillQuest(ProceduralQuest quest, System.Random random, PlanetData planet)
    {
        string[] enemies = { "Hostile Creature", "Robot", "Alien", "Monster" };
        string enemy = enemies[random.Next(enemies.Length)];
        int amount = random.Next(3, 10);

        quest.targetEnemy = enemy;
        quest.targetAmount = amount;
        quest.currentProgress = 0;

        string verb = killVerbs[random.Next(killVerbs.Length)];
        quest.questTitle = $"{verb} {amount} {enemy}s";
        quest.questDescription = $"Eliminate {amount} {enemy}s on {planet?.planetName ?? "any planet"}.";

        quest.rewardXP = amount * 20;
        quest.rewardItems = new List<string> { "Weapon Upgrade" };
    }

    private static void GenerateExploreQuest(ProceduralQuest quest, System.Random random)
    {
        PlanetType targetType = (PlanetType)random.Next(4);
        int amount = random.Next(1, 3);

        quest.targetPlanetType = targetType;
        quest.targetAmount = amount;
        quest.currentProgress = 0;

        string verb = exploreVerbs[random.Next(exploreVerbs.Length)];
        quest.questTitle = $"{verb} {amount} {targetType} Planet{(amount > 1 ? "s" : "")}";
        quest.questDescription = $"Travel to and explore {amount} {targetType.ToString().ToLower()} planet{(amount > 1 ? "s" : "")}.";

        quest.rewardXP = amount * 50;
        quest.rewardItems = new List<string> { "Star Map Data" };
    }

    private static void GenerateCraftQuest(ProceduralQuest quest, System.Random random)
    {
        string[] items = { "Engine Part", "Shield Generator", "Weapon Module", "Scanner Upgrade" };
        string item = items[random.Next(items.Length)];

        quest.targetItem = item;
        quest.targetAmount = 1;
        quest.currentProgress = 0;

        quest.questTitle = $"Craft a {item}";
        quest.questDescription = $"Use collected resources to craft a {item}.";

        quest.rewardXP = 100;
        quest.rewardItems = new List<string> { "Rare Material" };
    }

    private static string ChooseResourceForPlanet(System.Random random, PlanetType planetType)
    {
        return planetType switch
        {
            PlanetType.Aquatic => random.NextDouble() < 0.5 ? "Coral" : "Deep Sea Crystal",
            PlanetType.Desert => random.NextDouble() < 0.5 ? "Sand Glass" : "Desert Stone",
            PlanetType.Rocky => random.NextDouble() < 0.5 ? "Iron Ore" : "Gold Ore",
            PlanetType.Forest => random.NextDouble() < 0.5 ? "Wood" : "Medicinal Herb",
            _ => "Generic Resource"
        };
    }

    private static string GenerateQuestId(int seed)
    {
        return $"QUEST_{seed}_{System.DateTime.Now.Ticks}";
    }
}