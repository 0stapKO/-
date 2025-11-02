using System.Collections.Generic;
using System.Diagnostics;

namespace Пар._обч_
{
    internal class lab5
    {
        static public (int[,], int?[,]) floydAlg(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int[,] dist = new int[n, n];
            int?[,] path_matrix = new int?[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j) dist[i, j] = 0;
                    else dist[i, j] = matrix[i, j];

                    if (matrix[i, j] != int.MaxValue && i != j)
                        path_matrix[i, j] = j;
                }
            }

            var stopwatch = Stopwatch.StartNew();

            for (int k = 0; k < n; k++)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (dist[i, j] > dist[i, k] + dist[k, j] && dist[k, j] < int.MaxValue && dist[i, k] < int.MaxValue)
                        {     
                            dist[i, j] = dist[i, k] + dist[k, j];
                            path_matrix[i, j] = path_matrix[i, k];
                        }
                    }
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"Graph with {n} vertices: {stopwatch.Elapsed.TotalMilliseconds}ms");

            return (dist, path_matrix);
        }
        static public void print(int?[,] matrix)
        {
            Console.Write("\t");
            for (int i = 0; i < matrix.GetLength(0); i++) Console.Write(i + "\t");
            Console.WriteLine();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                Console.Write(i + "\t");
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        static public void print(int[,] matrix)
        {
            Console.Write("\t");
            for (int i = 0; i < matrix.GetLength(0); i++) Console.Write(i + "\t");
            Console.WriteLine();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                Console.Write(i + "\t");
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] < int.MaxValue) Console.Write(matrix[i, j] + "\t");
                    else Console.Write("inf\t");
                }
                Console.WriteLine();
            }
        }

        static public (int[,], int?[,]) floydAlgThreaded(int[,] matrix, int threadCount)
        {
            int n = matrix.GetLength(0);
            int[,] dist = new int[n, n];
            int?[,] path_matrix = new int?[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j) dist[i, j] = 0;
                    else dist[i, j] = matrix[i, j];

                    if (matrix[i, j] != int.MaxValue && i != j)
                        path_matrix[i, j] = j;
                }
            }

            var stopwatch = Stopwatch.StartNew();
            for (int k = 0; k < n; k++)
            {
                Thread[] threads = new Thread[threadCount];
                int rowsPerThread = n / threadCount;
                int extraRows = n % threadCount;
                int currentRow = 0;
                for (int t = 0; t < threadCount; t++)
                {
                    int startRow = currentRow;
                    int endRow = startRow + rowsPerThread + (t < extraRows ? 1 : 0);
                    currentRow = endRow;

                    threads[t] = new Thread(() =>
                    {
                        for (int i = startRow; i < endRow; i++)
                        {
                            for (int j = 0; j < n; j++)
                            {
                                if (dist[i, j] > dist[i, k] + dist[k, j] && dist[k, j] < int.MaxValue && dist[i, k] < int.MaxValue)
                                {
                                    dist[i, j] = dist[i, k] + dist[k, j];
                                    path_matrix[i, j] = path_matrix[i, k];
                                }
                            }
                        }
                    });
                    threads[t].Start();
                }

                foreach (var thread in threads)
                    thread.Join();
            }
            stopwatch.Stop();
            Console.WriteLine($"Graph with {n} vertices with {threadCount} threads: {stopwatch.Elapsed.TotalMilliseconds}ms");
            return (dist, path_matrix);
        }

        static public int[,] generateGraphMatrix(int n)
        {
            Random rand = new Random();
            int[,] matrix = new int[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        matrix[i, j] = 0;
                    }
                    else if (rand.NextDouble() < 0.5)
                    {
                        matrix[i, j] = rand.Next(1, 31);
                    }
                    else
                    {
                        matrix[i, j] = int.MaxValue;
                    }
                }
            }
            return matrix;
        }

        static public List<int> findPath(int from, int to, int?[,] path_matrix)
        {
            if (path_matrix[from, to] == null)
                return new List<int>();

            List<int> path = new List<int> { from };
            while (from != to)
            {
                from = path_matrix[from, to].Value;
                if(from == null)
                {
                    Console.WriteLine($"No path from {from} to {to}");
                    return null;
                }
                path.Add(from);
            }
            return path;
        }

        static void Main()
        {
            int[,] matrix = generateGraphMatrix(500);
            //int[] threads = { 2, 3, 4, 5, 8, 10, 12, 15, 20 };
            //floydAlg(matrix);
            //foreach (int threadN in threads)
            //{
            //    floydAlgThreaded(matrix, threadN);
            //}

            int from = 0, to = 1;

            (int[,] dist, int?[,] path_matrix)= floydAlgThreaded(matrix, 10);
            //print(matrix);
            //Console.WriteLine();
            //print(path_matrix);


            if (dist[from, to] == int.MaxValue)
            {
                Console.WriteLine($"No path from {from} to {to}");
            }
            else
            {
                Console.WriteLine($"Shortest path from {from} to {to}: {dist[from, to]}");

                List<int> path = findPath(from, to, path_matrix);
                Console.WriteLine("Path: " + string.Join(" -> ", path));
            }

        }
    }
}