namespace MartianRobots
{
   public static class Commands
    {
        public static readonly IReadOnlyDictionary<char, Command> Registry =
            new Dictionary<char, Command>
            {
                ['L'] = TurnLeft,
                ['R'] = TurnRight,
                ['F'] = MoveForward
            };

        public static void TurnLeft(Robot robot, Grid grid)
        {
            robot.Orientation = robot.Orientation.TurnLeft();
        }

        public static void TurnRight(Robot robot, Grid grid)
        {
            robot.Orientation = robot.Orientation.TurnRight();
        }

        public static void MoveForward(Robot robot, Grid grid)
        {
            var (dx, dy) = robot.Orientation.Delta();
            int newX = robot.X + dx;
            int newY = robot.Y + dy;

            if (grid.InBounds(newX, newY))
            {
                robot.X = newX;
                robot.Y = newY;
                return;
            }

            robot.IsLost = true;
        }
    }
}