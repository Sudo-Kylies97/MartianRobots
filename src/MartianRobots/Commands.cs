namespace MartianRobots
{
    public delegate void Command(Robot robot, Grid grid);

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
            robot.Direction = robot.Direction.TurnLeft();
        }

        public static void TurnRight(Robot robot, Grid grid)
        {
            robot.Direction = robot.Direction.TurnRight();
        }

        public static void MoveForward(Robot robot, Grid grid)
        {
            var (dx, dy) = robot.Direction.Delta();
            int newX = robot.X + dx;
            int newY = robot.Y + dy;

            if (grid.IsWithinBounds(newX, newY))
            {
                robot.X = newX;
                robot.Y = newY;
                return;
            }
            if (grid.HasScent(robot.X, robot.Y))
            {
                return;
            }

            grid.LeaveScent(robot.X, robot.Y);
            robot.IsLost = true;
        }
    }
}