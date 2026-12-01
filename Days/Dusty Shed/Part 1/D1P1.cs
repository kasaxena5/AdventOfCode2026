namespace AdventOfCode.Days
{
    public static class D1P1 
    {
        public static void Solve()
        {
            string input = File.ReadAllText(@"C:\Users\karti\AdventOfCode2026\Days\Dusty Shed\Part 1\input.txt");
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