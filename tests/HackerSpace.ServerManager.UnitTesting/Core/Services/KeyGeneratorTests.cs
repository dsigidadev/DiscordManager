using FluentAssertions;
using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Core.Services;
using HackerSpace.ServerManager.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.UnitTesting.Core.Services;

public class KeyGeneratorTests
{
    private IKeyGenerator _keyGenerator;

    [SetUp]
    public void Setup()
    {
        _keyGenerator = new KeyGenerator();
    }

    [Test]
    public void Generate_ShouldReturn_ValidKey()
    {
        var result = _keyGenerator.Generate();

        result.Should().HaveLength(64);
    }
}
