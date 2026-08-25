namespace MartianRobots
{
   public sealed class Robot
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public Direction Direction { get; private set; }
        public bool IsLost { get; private set; }

        public Robot(int x, int y, Direction direction)
        {
            X = x;
            Y = y;
            Direction = direction;
            IsLost = false;
        }
    }
}