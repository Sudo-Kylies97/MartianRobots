namespace MartianRobots.Tests;

public sealed class SimulationTests
{
    private const string SampleInput = """
        5 3
        1 1 E
        RFRFRFRF
        3 2 N
        FRRFLLFFRRFLL
        0 3 W
        LLFFFLFLFL
        """;

    [Fact]
    public void SampleInput_ProducesExpectedResults()
    {
        var (grid, jobs) = Helpers.Parse(SampleInput);
        var reports = new List<string>();

        foreach (var job in jobs)
        {
            var robot = new Robot(job.X, job.Y, job.Orientation);
            Helpers.RunInstructions(robot, job.Instructions, grid);
            reports.Add(robot.Report());
        }

        Assert.Equal(["1 1 E", "3 3 N LOST", "2 3 S"], reports);
    }

    [Fact]
    public void Parse_IgnoresBlankLines()
    {
        var (_, jobs) = Helpers.Parse("5 3\n\n1 1 E\nR\n");
        Assert.Equal(new RobotJob(1, 1, Direction.E, "R"), Assert.Single(jobs));
    }

    [Theory]
    [InlineData("")]
    [InlineData("5")]
    [InlineData("five 3")]
    [InlineData("5 3\n1 1 E")]
    [InlineData("5 3\n1 1 X\nF")]
    public void Parse_RejectsMalformedInput(string input)
    {
        Assert.Throws<Exception>(() => Helpers.Parse(input));
    }

    [Fact]
    public void RunInstructions_RejectsUnknownCommand()
    {
        var error = Assert.Throws<Exception>(() =>
            Helpers.RunInstructions(
                new Robot(1, 1, Direction.N), "FX", new Grid(5, 3)));

        Assert.Contains("Unknown instruction 'X'", error.Message);
    }
}
