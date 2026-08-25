namespace MartianRobots
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            string text;
            if (args.Length > 0)
            {
                text = File.ReadAllText(args[0]);
            }
            else
            {
                text = Console.In.ReadToEnd();
            }

            var (grid, jobs) = Helpers.Parse(text);


            return 0;
        }
    }
}
