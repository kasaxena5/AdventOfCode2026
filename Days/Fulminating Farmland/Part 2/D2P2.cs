namespace AdventOfCode.Days
{
    public static class D2P2 
    {
        static string pattern = "roygbv";
        static int size = pattern.Length;
        static Dictionary<char, int> waypointIdx = new Dictionary<char, int>
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5},
        };

        public static char SelectWaypoint(Dictionary<char, int> f, char waypoint)
        {
            char initialWaypoint = waypoint;
            while(!f.ContainsKey(waypoint))
            {
                int idx = waypointIdx[waypoint];
                idx = (size + idx - 1) % size;
                waypoint = pattern[idx];
            }

            f[waypoint]--;
            if(f[waypoint] == 0)
                f.Remove(waypoint);

            return waypoint;
        }

        public static void Solve(bool useSample = false)
        {
            string fileName = useSample ? "sample.txt" : "input.txt";
            string path = Path.Combine(AppContext.BaseDirectory, "Days", "Fulminating Farmland", "Part 2", fileName);
            string input = File.ReadAllText(path);
            string[] programs = input.Split('\n');
            foreach(string program in programs)
            {
                long idx = 0;
                var f = new Dictionary<char, int>();
                int n = program.Trim().Length;
                foreach(char waypoint in program.Trim())
                {
                    if(!f.ContainsKey(waypoint))
                        f[waypoint] = 0;
                    f[waypoint]++;
                }

                for(int i = 0; i < n; i++)
                {
                    char waypoint = SelectWaypoint(f, pattern[(int)(idx % size)]);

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