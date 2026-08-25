namespace MartianRobots
{
   public sealed class Robot
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Direction Direction { get; set; }
        public bool IsLost { get; set; }

        public Robot(int x, int y, Direction direction)
        {
            X = x;
            Y = y;
            Direction = direction;
            IsLost = false;
        }

        public string Report()
        {
            var basePart = $"{X} {Y} {Direction}";
            return IsLost ? $"{basePart} LOST" : basePart;
        } 
    }
}