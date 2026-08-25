namespace MartianRobots.Tests;

public sealed class DirectionTests
{
    [Theory]
    [InlineData(Direction.N, Direction.W)]
    [InlineData(Direction.W, Direction.S)]
    [InlineData(Direction.S, Direction.E)]
    [InlineData(Direction.E, Direction.N)]
    public void TurnLeft_ReturnsExpectedDirection(Direction start, Direction expected)
    {
        Assert.Equal(expected, start.TurnLeft());
    }

    [Theory]
    [InlineData(Direction.N, Direction.E)]
    [InlineData(Direction.E, Direction.S)]
    [InlineData(Direction.S, Direction.W)]
    [InlineData(Direction.W, Direction.N)]
    public void TurnRight_ReturnsExpectedDirection(Direction start, Direction expected)
    {
        Assert.Equal(expected, start.TurnRight());
    }

    [Theory]
    [InlineData(Direction.N, 0, 1)]
    [InlineData(Direction.E, 1, 0)]
    [InlineData(Direction.S, 0, -1)]
    [InlineData(Direction.W, -1, 0)]
    public void Delta_ReturnsExpectedMovement(Direction direction, int expectedX, int expectedY)
    {
        Assert.Equal((expectedX, expectedY), direction.Delta());
    }
}
