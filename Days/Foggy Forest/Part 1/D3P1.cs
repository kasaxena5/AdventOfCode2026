namespace AdventOfCode.Days
{
    public static class D3P1 
    {
        private static bool IsTree(int i, int j, char[,] grid)
        {
            int n = grid.GetLength(0), m = grid.GetLength(1);
            if(i >= 0 && i < n && j >= 0 && j < m && grid[i, j] == '#')
                return true;
            return false;
        }

        private static bool CheckSquare((int, int) tl, (int, int) tr, char[,] grid)
        {
            (int tli, int tlj) = tl;
            (int tri, int trj) = tr;
            int size = trj - tlj;
            (int bli, int blj) = (tli + size, tlj);
            (int bri, int brj) = (tri + size, trj);
            if(IsTree(bli, blj, grid) && IsTree(bri, brj, grid))
                return true;
            return false;
        }

        private static void Print(char[,] grid)
        {
            int n = grid.GetLength(0), m = grid.GetLength(1);
            for(int i = 0; i < n; i++)
            {
                for(int j = 0; j < m; j++)
                {
                    Console.Write(grid[i, j]);
                }
                Console.WriteLine();
            }
        }

        public static void Solve(bool useSample = false)
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Days", "Foggy Forest", "Part 1");
            List<string> paths = new List<string>();
            if(useSample)
            {
                for(int i = 1; i <= 10; i++)
                {
                    paths.Add(Path.Combine(directory, $"sample_{i}.txt"));
                }
            }
            else
            {
                paths.Add(Path.Combine(directory, "input.txt"));
            }

            foreach(string path in paths)
            {
                string input = File.ReadAllText(path);
                string[] lines = input.Split('\n');
                int n = lines.Length, m = lines[0].Trim().Length;
                char[,] grid = new char[n, m];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        grid[i, j] = lines[i][j];
                    }
                }

                int count = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        for (int k = j + 1; k < m; k++)
                        {
                            if (IsTree(i, j, grid) && IsTree(i, k, grid) && CheckSquare((i, j), (i, k), grid))
                                count++;
                        }
                    }
                }

                Console.WriteLine(count);
            }
        }
    }
}