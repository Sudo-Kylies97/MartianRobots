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

            foreach (var job in jobs)
            {
                var robot = new Robot(job.X, job.Y, job.Orientation);
                Helpers.RunInstructions(robot, job.Instructions, grid);
                Console.WriteLine(robot.Report());
            }
            return 0;
        }
    }
}
