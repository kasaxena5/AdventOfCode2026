namespace AdventOfCode.Days
{
    public static class D2P1 
    {
        public static void Solve(bool useSample = false)
        {
            string fileName = useSample ? "sample.txt" : "input.txt";
            string path = Path.Combine(AppContext.BaseDirectory, "Days", "Fulminating Farmland", "Part 1", fileName);
            string input = File.ReadAllText(path);
            string[] programs = input.Split('\n');
            string pattern = "roygbv";
            int size = pattern.Length;
            var waypointIdx = new Dictionary<char, int>
            {
                {'r', 0},
                {'o', 1},
                {'y', 2},
                {'g', 3},
                {'b', 4},
                {'v', 5},
            };
            foreach(string program in programs)
            {
                long idx = 0;
                foreach(char waypoint in program.Trim())
                {
                    if(idx % size < waypointIdx[waypoint])
                    {
                        long diff = waypointIdx[waypoint] - idx % size;
                        idx += diff;
                    }
                    else
                    {
                        long diff = waypointIdx[waypoint] - idx % size + size;
                        idx += diff;
                    }
                }

                Console.WriteLine(idx);
            }
        }
    }
}