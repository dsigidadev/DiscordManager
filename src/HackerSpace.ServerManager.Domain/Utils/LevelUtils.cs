using System.Diagnostics.Metrics;

namespace HackerSpace.ServerManager.Domain.Utils;

public class LevelUtils
{
    private static int[] _expTable = new int[]
        {
            0, 100, 230, 490, 880, 1400, 3400, 4180, 5090, 6130,
            7300, 11300, 12730, 14050, 15480, 17020, 23020, 25100,
            27310, 29650, 32120, 40120, 42850, 45710, 48700, 51820,
            61820, 64680, 67650, 70730, 73920
        };

    private const int MAX_LEVEL = 30;
    private const int XP_AFTER_LEVEL_30 = 10000;

    public static int GetLevelFromExperience(uint experience)
    {
        int level = 0;
        int currentExp = 0;

        if(experience > _expTable[MAX_LEVEL])
        {
            var expression = (experience - _expTable[MAX_LEVEL] + (XP_AFTER_LEVEL_30 * MAX_LEVEL)) / XP_AFTER_LEVEL_30;
            return (int)expression;
        }

        while (currentExp <= experience)
        {
            currentExp = GetMinExperienceFromLevel(level);
            if (currentExp <= experience)
                level++;
            else
                break;
        }
        return level - 1;
    }

    public static int GetMinExperienceFromLevel(int level)
    {
        int exp = 0;

        if (level >= 0 && level <= MAX_LEVEL)
            exp = _expTable[level];
        else if (level > MAX_LEVEL)
            exp = _expTable[MAX_LEVEL] + (XP_AFTER_LEVEL_30 * (level - MAX_LEVEL));

        return exp;
    }

    public static int GetMaxExperienceForLevel(uint level)
    {
        var isBoss = level % 5 == 0;

        var minExp = GetMinExperienceFromLevel((int)level);
        if (level == 0)
        {
            return minExp + 100;
        }
        if (isBoss)
        {
            return (int)(minExp + 100 * (level * 4));
        }
        return (int)(minExp + 100 * (level * 1.3));
    }
}
