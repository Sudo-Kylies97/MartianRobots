namespace MartianRobots
{
    public class Grid
    {
        public int Width { get; }
        public int Height { get; }
        private readonly HashSet<(int X, int Y)> _scents = new();


        public Grid(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public bool IsWithinBounds(int x, int y)
        {
            return x >= 0 && x <= Width && y >= 0 && y <= Height;
        }
        public bool HasScent(int x, int y) => _scents.Contains((x, y));
        public void LeaveScent(int x, int y) => _scents.Add((x, y));
    }
}