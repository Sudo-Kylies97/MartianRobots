using System.Globalization;

namespace MartianRobots
{
    public sealed record RobotJob(int X, int Y, Direction Orientation, string Instructions);

    public sealed class Helpers
    {
        public static (Grid Grid, List<RobotJob> Jobs) Parse(string text)
        {
            var lines = NonBlankLines(text).ToList();
            if (lines.Count == 0)
            {
                throw new Exception("Input is empty");
            }

            var grid = ParseGridLine(lines[0]);

            var body = lines.Skip(1).ToList();
            if (body.Count % 2 != 0)
            {
                throw new Exception(
                    "Expected pairs of (position, instructions) lines after the grid line");
            }

            var jobs = new List<RobotJob>();
            for (int i = 0; i < body.Count; i += 2)
            {
                var (x, y, orientation) = ParsePositionLine(body[i]);
                var instructions = body[i + 1];
                jobs.Add(new RobotJob(x, y, orientation, instructions));
            }

            return (grid, jobs);
        }

        public static (Grid Grid, List<RobotJob> Jobs) Read(TextReader reader) =>
            Parse(reader.ReadToEnd());

        private static IEnumerable<string> NonBlankLines(string text)
        {
            foreach (var rawLine in text.Split('\n'))
            {
                var trimmed = rawLine.Trim().TrimEnd('\r');
                if (trimmed.Length > 0)
                {
                    yield return trimmed;
                }
            }
        }

        private static Grid ParseGridLine(string line)
        {
            var parts = line.Split(
                (char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                throw new Exception($"Expected '<max_x> <max_y>', got: '{line}'");
            }

            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxX) ||
                !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxY))
            {
                throw new  Exception($"Grid coordinates must be integers: '{line}'");
            }

            return new Grid(maxX, maxY);
        }

        private static (int X, int Y, Direction Orientation) ParsePositionLine(string line)
        {
            var parts = line.Split(
                (char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3)
            {
                throw new Exception($"Expected '<x> <y> <orientation>', got: '{line}'");
            }

            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var x) ||
                !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var y))
            {
                throw new Exception($"Position coordinates must be integers: '{line}'");
            }

            if (!Enum.TryParse<Direction>(parts[2], out var orientation) ||
                !Enum.IsDefined(orientation))
            {
                throw new Exception($"Unknown orientation '{parts[2]}' in: '{line}'");
            }

            return (x, y, orientation);
        }

        public static void RunInstructions(Robot robot, string instructions, Grid grid)
        {
            foreach (var letter in instructions)
            {
                if (!Commands.Registry.TryGetValue(letter, out var command))
                {
                    throw new Exception(
                        $"Unknown instruction '{letter}' in '{instructions}'");
                }

                command(robot, grid);

                if (robot.IsLost)
                {
                    break;
                }
            }
        }
    }

}