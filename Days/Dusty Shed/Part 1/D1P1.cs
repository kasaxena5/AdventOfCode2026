namespace AdventOfCode.Days
{
    public static class D1P1 
    {
        public static void Solve(bool useSample = false)
        {
            string fileName = useSample ? "sample.txt" : "input.txt";
            string path = Path.Combine(AppContext.BaseDirectory, "Days", "Dusty Shed", "Part 1", fileName);
            string input = File.ReadAllText(path);
            long[] nums = input.Split('\n').Select(long.Parse).ToArray();
            var f = new Dictionary<long, long>();
            foreach(long num in nums)
            {
                if(!f.ContainsKey(num))
                    f[num] = 0;

                f[num]++;
            }
            var mode = new List<(long, long)>();
            foreach((long key, long val) in f)
            {
                mode.Add((val, key));
            }
            mode.Sort((a, b) => b.CompareTo(a));


            Console.WriteLine($"{mode[0].Item2}: {mode[0].Item1} {mode[1].Item2}: {mode[1].Item1} {mode[2].Item2}: {mode[2].Item1}");
            Console.WriteLine(mode[0].Item2 * mode[1].Item2 * mode[2].Item2);
        }
    }
}