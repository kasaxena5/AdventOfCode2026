namespace AdventOfCode.Days
{
    public static class D3P2 
    {
        private static (int, int) Perpendicular(int mi, int mj)
        {
            return (-mj, mi);
        }

        private static bool IsTree(int i, int j, char[,] grid)
        {
            int n = grid.GetLength(0), m = grid.GetLength(1);
            if(i >= 0 && i < n && j >= 0 && j < m && grid[i, j] == '#')
                return true;
            return false;
        }

        private static bool GetSquare((int, int) tl, (int, int) tr, char[,] grid, out (int, int) bl, out (int, int) br)
        {
            (int tli, int tlj) = tl;
            (int tri, int trj) = tr;
            var slope = Perpendicular(tri - tli, trj - tlj);
            (int bli, int blj) = (tli + slope.Item1, tlj + slope.Item2);
            (int bri, int brj) = (tri + slope.Item1, trj + slope.Item2);

            bl = (bli, blj);
            br = (bri, brj);

            if (IsTree(bli, blj, grid) && IsTree(bri, brj, grid))
            {
                return true;
            }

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
            string directory = Path.Combine(AppContext.BaseDirectory, "Days", "Foggy Forest", "Part 2");
            List<string> paths = new List<string>();
            if(useSample)
            {
                for(int i = 1; i <= 8; i++)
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
                var trees = new HashSet<(int, int)>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        grid[i, j] = lines[i][j];
                    }
                }
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if(IsTree(i, j, grid))
                            trees.Add((i, j));
                    }
                }
                var treeList = trees.ToList();
                treeList.Sort();

                var squares = new HashSet<((int, int), (int, int), (int, int), (int, int))>();

                for(int i = 0; i < treeList.Count; i++)
                {
                    for(int j = i + 1; j < treeList.Count; j++)
                    {
                        var corners = new List<(int, int)>(); 
                        if (GetSquare(treeList[i], treeList[j], grid, out (int, int) tree1, out (int, int) tree2))
                        {
                            corners.Add(treeList[i]);
                            corners.Add(treeList[j]);
                            corners.Add(tree1);
                            corners.Add(tree2);
                            corners.Sort();
                            squares.Add(
                                (
                                    corners[0],
                                    corners[1],
                                    corners[2],
                                    corners[3]
                                )
                            );
                        }
                    }
                }

                Console.WriteLine(squares.Count);
            }
        }
    }
}