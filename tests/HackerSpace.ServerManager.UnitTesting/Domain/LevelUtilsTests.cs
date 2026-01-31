using FluentAssertions;
using HackerSpace.ServerManager.Domain.Utils;

namespace HackerSpace.ServerManager.UnitTesting.Domain;

public class LevelUtilsTests
{
    [TestCase(0, 100)]
    [TestCase(1, 230)]
    [TestCase(6, 4180)]
    [TestCase(30, 85920)]
    public void GetMaxExperienceForLevel_ShouldReturn_ValidMaxExpForLevel(int level, int expectedMaxXP)
    {
        var result = LevelUtils.GetMaxExperienceForLevel((uint)level);

        result.Should().Be(expectedMaxXP);
    }

    [TestCase(1, 100)]
    [TestCase(2, 230)]
    [TestCase(5, 1400)]
    [TestCase(30, 73920)]
    public void GetMaxExperienceForLevel_ShouldReturn_ValidMinExpForLevel(int level, int expectedMaxXP)
    {
        var result = LevelUtils.GetMinExperienceFromLevel(level);

        result.Should().Be(expectedMaxXP);
    }

    [TestCase(100, 1)]
    [TestCase(230, 2)]
    [TestCase(490, 3)]
    [TestCase(73920, 30)]
    public void GetLevelFromExperience_ShouldReturn_ValidExpForLevel(int exp, int level)
    {
        var result = LevelUtils.GetLevelFromExperience((uint)exp);

        result.Should().Be(level);
    }

    [TestCase(31, 83920)]
    [TestCase(47, 243920)]
    public void GetMinExperienceFromLevel_ShouldReturn_ValidExpForLevelAfter30LVL(int level, int exp)
    {
        var result = LevelUtils.GetMinExperienceFromLevel(level);
        result.Should().Be(exp);
    }

    [TestCase(83920, 31)]
    [TestCase(243920, 47)]
    public void GetLevelFromExperience_ShouldReturn_ValidExpForLevelAfter30LVL(int exp, int level)
    {
        var result = LevelUtils.GetLevelFromExperience((uint)exp);

        result.Should().Be(level);
    }


}
