using System;
using AwesomeAssertions;
using Soenneker.Extensions.Decimal;
using Soenneker.Tests.Unit;
using System.Collections.Generic;


namespace Soenneker.Utils.Math.Tests;

public class MathUtilTests : UnitTest
{
    public MathUtilTests() : base()
    {
    }

    [Test]
    public void GetMean_should_return_mean()
    {
        const int value1 = 10;
        const int value2 = 20;

        MathUtil.GetMean(value1, value2).Should().Be(15);
    }

    [Test]
    public void GetWeightedMean_should_return_mean()
    {
        const int value1 = 100;
        const int value2 = 10;

        const decimal weight1 = 100;
        const decimal weight2 = 10;

        int result = MathUtil.GetWeightedMean(value1, value2, weight1, weight2).ToInt();
        result.Should().Be(92);
    }

    [Test]
    public void GetWeightedMean_with_tuples_should_return_mean()
    {
        var values = new List<Tuple<decimal, decimal>>
        {
            new(100, 100),
            new (10, 10)
        };

        int result = MathUtil.GetWeightedMean(values).ToInt();
        result.Should().Be(92);
    }

    [Test]
    [Arguments(.50, .25, .40, .05)]
    [Arguments(.50, .25, .30, .10)]
    [Arguments(.50, .25, .20, .15)]
    [Arguments(.50, .25, .10, .20)]
    [Arguments(0, .25, .25, 0)]
    [Arguments(.50, 0, .25, 0)]
    [Arguments(.50, .25, 0, .25)]
    [Arguments(.40, .50, .60, 0)]
    public void GetLinearSlopeValue_should_not_throw(decimal first, decimal second, decimal point, decimal expected)
    {
        decimal result = MathUtil.GetLinearSlopeValue(first, second, point);

        result.Should().Be(expected);
    }

    [Test]
    public void ReferenceTupleMeansPreserveScaleAndRoundingAcrossCollections()
    {
        Tuple<decimal, decimal>[] pairs = [Tuple.Create(-1.25m, 0.50m), Tuple.Create(3.00m, 1.50m)];
        var list = new List<Tuple<decimal, decimal>>(pairs);
        var wrapper = Array.AsReadOnly(pairs);
        decimal expected = MathUtil.GetWeightedMean(wrapper);

        expected.Should().Be(1.9375m);
        decimal.GetBits(MathUtil.GetWeightedMean(pairs)).Should().Equal(decimal.GetBits(expected));
        decimal.GetBits(MathUtil.GetWeightedMean(list)).Should().Equal(decimal.GetBits(expected));
        MathUtil.GetWeightedMean(list, 2).Should().Be(1.94m);
        MathUtil.GetWeightedMean(Array.Empty<Tuple<decimal, decimal>>()).Should().Be(0m);
    }
}
