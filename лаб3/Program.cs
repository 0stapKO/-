using System;
using System.Threading;

namespace Пар._обч_
{
    internal class lab3
    {
        static double[] solveJacobi(double[,] A, double[] b, double tolerance = 1e-10, int maxIterations = 1000)
        {
            int n = b.Length;
            double[] x = new double[n];
            double[] xNew = new double[n];

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            for (int iter = 0; iter < maxIterations; iter++)
            {
                for (int i = 0; i < n; i++)
                {
                    double sum = 0.0;
                    for (int j = 0; j < n; j++)
                    {
                        if (j != i)
                            sum += A[i, j] * x[j];
                    }
                    xNew[i] = (b[i] - sum) / A[i, i];
                }

                bool stop = true;
                for (int i = 0; i < n; i++)
                {
                    if (Math.Abs(xNew[i] - x[i]) >= tolerance)
                    {
                        stop = false;
                        break;
                    }
                }

                Array.Copy(xNew, x, n);

                if (stop)
                {
                    stopwatch.Stop();
                    Console.WriteLine($"Jacobi finished with {iter + 1} iterations in {stopwatch.Elapsed.TotalMilliseconds} ms");
                    return x;
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Jacobi finished with {maxIterations} iterations in {stopwatch.Elapsed.TotalMilliseconds} ms");
            return x;
        }

        static double[] solveJacobiThreaded(double[,] A, double[] b, int threadsCount, double tolerance = 1e-10, int maxIterations = 1000)
        {
            int n = b.Length;
            double[] x = new double[n];
            double[] xNew = new double[n];

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            
            for (int iter = 0; iter < maxIterations; iter++)
            {
                int rowsPerThreadMin = n / threadsCount;
                int rowsPerThreadMax = rowsPerThreadMin + 1;
                int threadsWithMax = n % threadsCount;

                Thread[] threads = new Thread[threadsCount];
                int endRow = 0;

                for (int t = 0; t < threadsCount; t++)
                {
                    int rowsPerThread = (t < threadsWithMax) ? rowsPerThreadMax : rowsPerThreadMin;
                    int startRow = endRow;
                    endRow = (t == threadsCount - 1) ? n : startRow + rowsPerThread;

                    int localStartRow = startRow;
                    int localEndRow = endRow;
                    threads[t] = new Thread(() =>
                    {
                        for (int i = localStartRow; i < localEndRow; i++)
                        {
                            double sum = 0.0;
                            for (int j = 0; j < n; j++)
                            {
                                if (j != i)
                                    sum += A[i, j] * x[j];
                            }
                            xNew[i] = (b[i] - sum) / A[i, i];
                        }
                    });
                    threads[t].Start();
                }

                foreach (var thread in threads)
                    thread.Join();

                bool stop = true;
                for (int i = 0; i < n; i++)
                {
                    if (Math.Abs(xNew[i] - x[i]) >= tolerance)
                    {
                        stop = false;
                        break;
                    }
                }

                Array.Copy(xNew, x, n);

                if (stop)
                {
                    stopwatch.Stop();
                    Console.WriteLine($"Jacobi ({threadsCount} threads) finished with {iter + 1} iterations in {stopwatch.Elapsed.TotalMilliseconds} ms");
                    return x;
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Jacobi ({threadsCount} threads) finished with {maxIterations} iterations in {stopwatch.Elapsed.TotalMilliseconds} ms");
            return x;
        }

        static double[,] generateMatrix(int n)
        {
            Random rand = new Random();
            double[,] matrix = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < n; j++)
                {
                    if (i != j)
                    {
                        matrix[i, j] = rand.NextDouble() * 2 - 1;
                        sum += Math.Abs(matrix[i, j]);
                    }
                }
                matrix[i, i] = sum + rand.NextDouble() * 5 + 1;
            }
            return matrix;
        }

        static double[] generateVector(int n)
        {
            Random rand = new Random();
            double[] b = new double[n];
            for (int i = 0; i < n; i++)
            {
                b[i] = rand.NextDouble() * 10 - 5;
            }
            return b;
        }

        static bool sameResults(double[] a, double[] b, double tolerance = 1e-10)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (Math.Abs(a[i] - b[i]) > tolerance)
                    return false;
            }
            return true;
        }

        static void Main()
        {
            int n = 1000; 
            double[,] A = generateMatrix(n);
            double[] b = generateVector(n);

            int[] threadsN = { 2, 3, 5, 8, 10, 12, 15, 20 };

            Console.WriteLine($"Matrix {n}x{n}");

            try
            {
                double[] resultSequential = solveJacobi(A, b);

                double[] resultThreaded = null;
                foreach (int threadCount in threadsN)
                {
                    double[] x0 = new double[n];
                    resultThreaded = solveJacobiThreaded(A, b, threadCount);
                    Console.WriteLine($"Result is right: {sameResults(resultSequential, resultThreaded)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}