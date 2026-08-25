namespace MartianRobots.Tests;

public sealed class GridAndMovementTests
{
    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(5, 3, true)]
    [InlineData(-1, 0, false)]
    [InlineData(0, -1, false)]
    [InlineData(6, 3, false)]
    [InlineData(5, 4, false)]
    public void IsWithinBounds_ChecksInclusiveGridEdges(int x, int y, bool expected)
    {
        var grid = new Grid(5, 3);
        Assert.Equal(expected, grid.IsWithinBounds(x, y));
    }

    [Fact]
    public void MoveForward_MovesRobotInItsDirection()
    {
        var robot = new Robot(1, 1, Direction.E);
        Commands.MoveForward(robot, new Grid(5, 3));
        Assert.Equal("2 1 E", robot.Report());
    }

    [Fact]
    public void MoveForward_LeavesScentAtLastPositionWhenRobotIsLost()
    {
        var grid = new Grid(5, 3);
        var robot = new Robot(3, 3, Direction.N);

        Commands.MoveForward(robot, grid);

        Assert.Equal("3 3 N LOST", robot.Report());
        Assert.True(grid.HasScent(3, 3));
    }

    [Fact]
    public void MoveForward_IgnoresUnsafeMoveFromScentedPosition()
    {
        var grid = new Grid(5, 3);
        var lostRobot = new Robot(3, 3, Direction.N);
        var followingRobot = new Robot(3, 3, Direction.N);

        Commands.MoveForward(lostRobot, grid);
        Commands.MoveForward(followingRobot, grid);

        Assert.False(followingRobot.IsLost);
        Assert.Equal("3 3 N", followingRobot.Report());
    }

    [Fact]
    public void RunInstructions_StopsAfterRobotIsLost()
    {
        var robot = new Robot(1, 1, Direction.N);
        Helpers.RunInstructions(robot, "FR", new Grid(1, 1));
        Assert.Equal("1 1 N LOST", robot.Report());
    }
}
