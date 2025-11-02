using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

public class lab6
{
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


    private static int MinDistance(int[] dist, bool[] visited)
    {
        int n = dist.Length;
        int min = int.MaxValue;
        int minIndex = -1;

        for (int v = 0; v < n; v++)
        {
            if (!visited[v] && dist[v] <= min)
            {
                min = dist[v];
                minIndex = v;
            }
        }
        return minIndex;
    }


    private static void print(int[] dist, int src)
    {
        int n = dist.Length;
        Console.WriteLine($"From \t\t Vertices to visit");
        Console.Write($"{src}\t");

        int limit = Math.Min(n, 10);
        for (int i = 0; i < limit; i++) if(i!=src) Console.Write($"{i}\t");
        Console.WriteLine();
        Console.Write("\t");
        for (int i = 0; i < limit; i++)
        {
            if(i != src)
            {
                if (dist[i] == int.MaxValue)
                {
                    Console.Write($"N\t");
                }
                else
                {
                    Console.Write($"{dist[i]}\t");
                }
            }
            
        }
        if (n > limit)
        {
            Console.WriteLine($"... (and {n - limit} more vertices)");
        }
        Console.WriteLine();
    }

    public static int[] Dijkstra(int[,] graph, int src)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        int n = graph.GetLength(0);
        int[] dist = new int[n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
            visited[i] = false;
        }

        dist[src] = 0;

        for (int count = 0; count < n - 1; count++)
        {
            int u = MinDistance(dist, visited);

            if (u == -1) break;

            visited[u] = true;

            for (int v = 0; v < n; v++)
            {
                if (!visited[v] && graph[u, v] != int.MaxValue && dist[u] != int.MaxValue &&
                    dist[u] + graph[u, v] < dist[v])
                {
                    dist[v] = dist[u] + graph[u, v];
                }
            }
        }
        stopwatch.Stop();
        Console.WriteLine($"Sequential (1 thread): \t\t {stopwatch.Elapsed.TotalMilliseconds} ms");
        //print(dist, src);
        return dist;
    }

    public static int[] DijkstraThreaded(int[,] graph, int src, int threadCount)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        int n = graph.GetLength(0);
        int[] dist = new int[n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
            visited[i] = false;
        }

        dist[src] = 0;

        for (int count = 0; count < n - 1; count++)
        {
            int u = MinDistance(dist, visited);

            if (u == -1) break;

            visited[u] = true;

            Thread[] threads = new Thread[threadCount];
            int rowsPerThread = n / threadCount;
            int extraRows = n % threadCount;
            int currentRow = 0;

            for (int t = 0; t < threadCount; t++)
            {
                int currentU = u;
                threads[t] = new Thread(() =>
                {
                    int start = currentRow;
                    int end = start + rowsPerThread + (t < extraRows ? 1 : 0);
                    currentRow = end;

                    for (int v = start; v < end; v++)
                    {
                        if (!visited[v] && graph[currentU, v] != int.MaxValue && dist[currentU] != int.MaxValue &&
                            dist[currentU] + graph[currentU, v] < dist[v])
                        {
                            dist[v] = dist[currentU] + graph[currentU, v];
                        }
                    }
                });
                threads[t].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }
        }
        stopwatch.Stop();
        Console.WriteLine($"Parallel with Threads ({threadCount} threads): \t {stopwatch.Elapsed.TotalMilliseconds} ms");
        //print(dist, src);
        return dist;
    }

    public static int[] DijkstraWithTasks(int[,] graph, int src, int taskCount)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        int n = graph.GetLength(0);
        int[] dist = new int[n];
        bool[] visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
            visited[i] = false;
        }

        dist[src] = 0;

        for (int count = 0; count < n - 1; count++)
        {
            int u = MinDistance(dist, visited);

            if (u == -1) break;

            visited[u] = true;

            Task[] tasks = new Task[taskCount];
            int rowsPerThread = n / taskCount;
            int extra = n % taskCount;
            int current = 0;

            for (int t = 0; t < taskCount; t++)
            {
                int currentU = u;
                tasks[t] = new Task(() =>
                {
                    int start = current;
                    int end = start + rowsPerThread + (t < extra ? 1 : 0);
                    current = end;

                    for (int v = start; v < end; v++)
                    {
                        if (!visited[v] && graph[currentU, v] != int.MaxValue && dist[currentU] != int.MaxValue &&
                            dist[currentU] + graph[currentU, v] < dist[v])
                        {
                            dist[v] = dist[currentU] + graph[currentU, v];
                        }
                    }
                });
                tasks[t].Start();
            }

            Task.WhenAll(tasks).Wait();
        }
        stopwatch.Stop();
        Console.WriteLine($"Parallel with Tasks ({taskCount} threads): \t {stopwatch.Elapsed.TotalMilliseconds} ms");
        //print(dist, src);
        return dist;
    }


    public static void Main(string[] args)
    {

        int[] graphSizes = { 100, 1000, 5000, 10000 };
        int[] threadCounts = { 2, 4, 8, 12, 16 };
        int startNode = 0;

        foreach (int size in graphSizes)
        {
            Console.WriteLine($"Graph Size: {size} vertices");

            var graph = generateGraphMatrix(size);
            int[] res = Dijkstra(graph, startNode);

            Console.WriteLine("\n--- Using Threads ---");
            foreach (int k in threadCounts)
            {
                DijkstraThreaded(graph, startNode, k);
            }

            Console.WriteLine("\n--- Using Tasks ---");
            foreach (int k in threadCounts)
            {
                DijkstraWithTasks(graph, startNode, k);
            }
            Console.WriteLine();
        }
    }
}

