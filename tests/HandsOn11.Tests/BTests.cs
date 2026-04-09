using Moq;
using Xunit;

namespace HandsOn11.Tests;

public class BTests
{
    [Fact]
    public void g1_WhenInputIs5_UsesValueServiceAndReturnsExpectedValue()
    {
        var valueService = new Mock<IValueService>();
        valueService.Setup(service => service.f8(It.IsAny<int>())).Returns<int>(x => x + 100);

        var sut = new B(valueService.Object);

        var result = sut.g1(5);

        Assert.Equal(105, result);
        valueService.Verify(service => service.f8(5), Times.Once);
    }

    [Fact]
    public void g1_WhenInputIs12_UsesValueServiceAndReturnsExpectedValue()
    {
        var valueService = new Mock<IValueService>();
        valueService.Setup(service => service.f8(It.IsAny<int>())).Returns<int>(x => x + 100);

        var sut = new B(valueService.Object);

        var result = sut.g1(12);

        Assert.Equal(112, result);
        valueService.Verify(service => service.f8(12), Times.Once);
    }

    [Fact]
    public void B_constructor_WhenDependencyIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<System.ArgumentNullException>(() => new B(null!));
    }

    [Fact]
    public void B_constructor_WhenDependencyIsProvided_DoesNotThrow()
    {
        var valueService = new Mock<IValueService>();

        var ex = Record.Exception(() => new B(valueService.Object));

        Assert.Null(ex);
    }
}