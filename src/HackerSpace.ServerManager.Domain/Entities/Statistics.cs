using HackerSpace.ServerManager.Domain.Events;
using HackerSpace.ServerManager.Domain.Utils;

namespace HackerSpace.ServerManager.Domain.Entities;

public class Statistics : Identity, IHasDomainEvent
{
    public Statistics() { }
    public Statistics(ulong statisticsId)
    {
        Id = statisticsId;
        CountOfExperience = 1;
        Level = 0;
        MaxLevel = 0;
        MessageCount = 0;
        LastUpdated = DateTimeOffset.UtcNow;
    }
    public uint CountOfExperience { get; set; }
    public uint Level { get; set; }
    public uint MaxLevel { get; set; }
    public uint MessageCount { get; set; }
    public DateTimeOffset LastUpdated { get; set; }
    public List<DomainEvent> DomainEvents { get; set; } = new();

    public bool UpdateExperience(uint amount)
    {
        CountOfExperience += amount;
        MessageCount += 1;
        LastUpdated = DateTimeOffset.UtcNow;
        var newLevel = GetNewValueForLevel(CountOfExperience);
        if (newLevel == Level) return false;

        Level = newLevel;
        if (newLevel > MaxLevel) MaxLevel = newLevel;
        DomainEvents.Add(new LevelingUpEvent(Id, Level));
        return true;
    }
    private uint GetNewValueForLevel(uint xp)
       => (uint)LevelUtils.GetLevelFromExperience(xp);
}
