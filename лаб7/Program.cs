using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

public class lab7
{
    static public int[,] generateGraphMatrix(int n)
    {
        Random rand = new Random();
        int[,] matrix = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = i; j < n; j++)
            {
                if (i == j)
                {
                    matrix[i, j] = 0;
                }
                else
                {
                    int edgeWeight;
                    if (rand.NextDouble() < 0.5)
                    {
                        edgeWeight = rand.Next(1, 31);
                    }
                    else
                    {
                        edgeWeight = int.MaxValue;
                    }
                    matrix[i, j] = edgeWeight;
                    matrix[j, i] = edgeWeight;
                }
            }
        }
        return matrix;
    }

    private static int MinDist(int[] key, bool[] visited)
    {
        int min = int.MaxValue, minIndex = -1;
        for (int v = 0; v < key.Length; v++)
        {
            if (!visited[v] && key[v] < min)
            {
                min = key[v];
                minIndex = v;
            }
        }
        return minIndex;
    }

    private static void print(int[] prev, int[,] graph)
    {
        Console.WriteLine("Edge \tWeight");
        for (int i = 1; i < graph.GetLength(0); i++)
        {
            if (prev[i] != -1 && graph[i, prev[i]] != int.MaxValue)
                Console.WriteLine($"{prev[i]} - {i}\t{graph[i, prev[i]]}");
        }
    }

    public static void PrimSequential(int[,] graph, int start)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        int n = graph.GetLength(0);
        int[] prev = new int[n];
        int[] dist = new int[n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
            visited[i] = false;
        }

        dist[start] = 0;
        prev[start] = -1;

        for (int count = 0; count < n - 1; count++)
        {
            int u = MinDist(dist, visited);
            if (u == -1) break;

            visited[u] = true;

            for (int v = 0; v < n; v++)
            {
                if (graph[u, v] != int.MaxValue && !visited[v] && graph[u, v] < dist[v])
                {
                    prev[v] = u;
                    dist[v] = graph[u, v];
                }
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Sequential (1 thread): \t\t {stopwatch.Elapsed.TotalMilliseconds} ms");
        //print(prev, graph);
    }

    public static void PrimThreaded(int[,] graph, int threadCount)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        int n = graph.GetLength(0);
        int[] prev = new int[n];
        int[] dist = new int[n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
            visited[i] = false;
        }

        dist[0] = 0;
        prev[0] = -1;

        for (int count = 0; count < n - 1; count++)
        {
            int u = MinDist(dist, visited);
            if (u == -1) break;

            visited[u] = true;

            Thread[] threads = new Thread[threadCount];
            int chunk = n / threadCount;
            int extra = n % threadCount;
            int current = 0;

            for (int t = 0; t < threadCount; t++)
            {
                int start = current;
                int end = start + chunk + (t < extra ? 1 : 0);
                int currentU = u;
                current = end;

                threads[t] = new Thread(() =>
                {
                    for (int v = start; v < end; v++)
                    {
                        if (graph[currentU, v] != int.MaxValue && !visited[v] && graph[currentU, v] < dist[v])
                        {
                            prev[v] = currentU;
                            dist[v] = graph[currentU, v];
                        }
                    }
                });
                threads[t].Start();
            }

            foreach (var th in threads)
                th.Join();
        }

        stopwatch.Stop();
        Console.WriteLine($"Parallel with Threads ({threadCount} threads): \t {stopwatch.Elapsed.TotalMilliseconds} ms");
        //print(prev, graph);
    }

    public static void PrimWithTasks(int[,] graph, int taskCount)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        int n = graph.GetLength(0);
        int[] prev = new int[n];
        int[] dist = new int[n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
            visited[i] = false;
        }

        dist[0] = 0;
        prev[0] = -1;

        for (int count = 0; count < n - 1; count++)
        {
            int u = MinDist(dist, visited);
            if (u == -1) break;

            visited[u] = true;

            Task[] tasks = new Task[taskCount];
            int chunk = n / taskCount;
            int extra = n % taskCount;
            int current = 0;

            for (int t = 0; t < taskCount; t++)
            {
                int start = current;
                int end = start + chunk + (t < extra ? 1 : 0);
                int currentU = u;
                current = end;

                tasks[t] = Task.Run(() =>
                {
                    for (int v = start; v < end; v++)
                    {
                        if (graph[currentU, v] != int.MaxValue && !visited[v] && graph[currentU, v] < dist[v])
                        {
                            prev[v] = currentU;
                            dist[v] = graph[currentU, v];
                        }
                    }
                });
            }

            Task.WaitAll(tasks);
        }

        stopwatch.Stop();
        Console.WriteLine($"Parallel with Tasks ({taskCount} threads): \t {stopwatch.Elapsed.TotalMilliseconds} ms");
        //print(prev, graph);
    }

    public static void Main(string[] args)
    {
        int[] graphSizes = { 100, 1000, 5000, 10000 };
        int[] threadCounts = { 2, 4, 8, 12, 16 };

        foreach (int size in graphSizes)
        {
            Console.WriteLine($"Graph Size: {size} vertices");

            var graph = generateGraphMatrix(size);
            PrimSequential(graph, 0);

            Console.WriteLine("\n--- Using Threads ---");
            foreach (int k in threadCounts)
            {
                PrimThreaded(graph, k);
            }

            Console.WriteLine("\n--- Using Tasks ---");
            foreach (int k in threadCounts)
            {
                PrimWithTasks(graph, k);
            }

            Console.WriteLine();
        }
    }
}
