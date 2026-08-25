namespace MartianRobots
{
    public enum Direction
    {
        N = 0,
        E = 1,
        S = 2,
        W = 3
    }

    public static class DirectionExtensions
    {
        public static Direction TurnLeft(this Direction direction)
        {
            return (Direction)(((int)direction + 3) % 4);
        }

        public static Direction TurnRight(this Direction direction)
        {
            return (Direction)(((int)direction + 1) % 4);
        }

        public static (int dx, int dy) Delta(this Direction direction)
        {
            return direction switch
            {
                Direction.N => (0, 1),
                Direction.E => (1, 0),
                Direction.S => (0, -1),
                Direction.W => (-1, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };
        }
    }
}