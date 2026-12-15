using LabCI.Library;
using Xunit;
namespace LabCI.Tests;

public class CalculatorTests
{
    private readonly Calculator _calc = new();

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    public void Add_ReturnsSum(int a, int b, int expected)
    {
        Assert.Equal(expected, _calc.Add(a, b));
    }

    [Fact]
    public void Subtract_ReturnsDifference()
    {
        Assert.Equal(6, _calc.Subtract(10, 4));
    }

    [Fact]
    public void Multiply_ReturnsProduct()
    {
        Assert.Equal(42, _calc.Multiply(6, 7));
    }

    [Fact]
    public void Divide_ReturnsQuotient()
    {
        Assert.Equal(3, _calc.Divide(9, 3));
    }

    [Fact]
    public void Divide_ByZero_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => _calc.Divide(1, 0));
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(17, true)]
    [InlineData(1, false)]
    [InlineData(0, false)]
    [InlineData(-5, false)]
    [InlineData(21, false)]
    public void IsPrime_ReturnsExpected(int n, bool expected)
    {
        Assert.Equal(expected, _calc.IsPrime(n));
    }
}
