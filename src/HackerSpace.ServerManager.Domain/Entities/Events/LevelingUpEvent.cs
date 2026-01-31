namespace HackerSpace.ServerManager.Domain.Events;

public class LevelingUpEvent : DomainEvent
{
    public LevelingUpEvent(ulong statisticsId, uint level)
    {
        StatisticsId = statisticsId;
        Level = level;
    }

    public ulong StatisticsId { get; set; }
    public uint Level { get; set; }
}
