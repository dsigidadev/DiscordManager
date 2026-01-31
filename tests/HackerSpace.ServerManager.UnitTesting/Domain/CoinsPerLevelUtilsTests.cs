using FluentAssertions;
using HackerSpace.ServerManager.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.UnitTesting.Domain;

public class CoinsPerLevelUtilsTests
{
    [TestCase(1, 32)]
    [TestCase(31, 1000)]
    [TestCase(30, 1000)]
    [TestCase(6, 192)]
    [TestCase(25, 75)]
    [TestCase(26, 832)]
    [TestCase(10, 30)]
    [TestCase(11, 352)]
    public void GetMaxExperienceForLevel_ShouldReturn_ValidMaxExpForLevel(int level, int expectedCoins)
    {
        var result = CoinsPerLevelUtils.GetCoinsFromLevel((uint)level);

        result.Should().Be(expectedCoins);
    }
}
