using Xunit;

namespace HandsOn11.Tests;

public class ATests
{
    [Fact]
    public void f1_WhenInputIs1_Returns2()
    {
        var result = A.f1(1);

        Assert.Equal(2, result);
    }

    [Fact]
    public void f1_WhenInputIs10_Returns11()
    {
        var result = A.f1(10);

        Assert.Equal(11, result);
    }

    [Fact]
    public void f2_WhenInputIs3_Returns5()
    {
        var method = typeof(A).GetMethod("f2", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (int)method!.Invoke(null, new object[] { 3 })!;

        Assert.Equal(5, result);
    }

    [Fact]
    public void f2_WhenInputIs20_Returns22()
    {
        var method = typeof(A).GetMethod("f2", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (int)method!.Invoke(null, new object[] { 20 })!;

        Assert.Equal(22, result);
    }

    [Fact]
    public void f3_WhenInputIs4_Returns7()
    {
        var result = TestableA.CallF3(4);

        Assert.Equal(7, result);
    }

    [Fact]
    public void f3_WhenInputIs30_Returns33()
    {
        var result = TestableA.CallF3(30);

        Assert.Equal(33, result);
    }

    [Fact]
    public void f4_WhenInputIs6_Returns10()
    {
        var method = typeof(A).GetMethod("f4", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (int)method!.Invoke(null, new object[] { 6 })!;

        Assert.Equal(10, result);
    }

    [Fact]
    public void f4_WhenInputIs40_Returns44()
    {
        var method = typeof(A).GetMethod("f4", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var result = (int)method!.Invoke(null, new object[] { 40 })!;

        Assert.Equal(44, result);
    }

    [Fact]
    public void f5_WhenInputIs5And2_Returns2Point5()
    {
        var result = A.f5(5, 2);

        Assert.Equal(2.5, result);
    }

    [Fact]
    public void f5_WhenInputIs9And3_Returns3()
    {
        var result = A.f5(9, 3);

        Assert.Equal(3, result);
    }

    [Fact]
    public void f6_WhenInputIs0_Returns5()
    {
        var result = A.f6(0);

        Assert.Equal(5, result);
    }

    [Fact]
    public void f6_WhenInputIs7_Returns12()
    {
        var result = A.f6(7);

        Assert.Equal(12, result);
    }

    [Fact]
    public void f6_WhenInputIsMinus1_ThrowsException()
    {
        var exception = Assert.Throws<System.Exception>(() => A.f6(-1));

        Assert.Equal("x can't be negative", exception.Message);
    }

    [Fact]
    public void f7_WhenInputIsHello_AppendsSuffix()
    {
        var result = A.f7("hello");

        Assert.Equal("hello more stuff", result);
    }

    [Fact]
    public void f7_WhenInputIsHi_AppendsSuffix()
    {
        var result = A.f7("hi");

        Assert.Equal("hi more stuff", result);
    }

    [Fact]
    public void f8_WhenInputIs2_Returns10()
    {
        var sut = new A();

        var result = sut.f8(2);

        Assert.Equal(10, result);
    }

    [Fact]
    public void f8_WhenInputIsMinus2_Returns6()
    {
        var sut = new A();

        var result = sut.f8(-2);

        Assert.Equal(6, result);
    }

    [Fact]
    public void Main_WhenArgsAreEmpty_DoesNotThrow()
    {
        var ex = Record.Exception(() => HelloWorld.Main(System.Array.Empty<string>()));

        Assert.Null(ex);
    }

    [Fact]
    public void Main_WhenArgsContainOneValue_DoesNotThrow()
    {
        var ex = Record.Exception(() => HelloWorld.Main(new[] { "1" }));

        Assert.Null(ex);
    }

    private sealed class TestableA : A
    {
        public static int CallF3(int x) => f3(x);
    }
}