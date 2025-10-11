namespace Пар._обч_
{
    internal class lab2
    {
        static int[,] multiply(int[,] a, int[,] b)
        {
            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);
            int colsB = b.GetLength(1);

            if (colsA != rowsB)
            {
                throw new ArgumentException("Matrices must have proper dimensions for multiplication: A columns must equal B rows.");
            }

            int[,] result = new int[rowsA, colsB];

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    result[i, j] = 0;
                    for (int k = 0; k < colsA; k++)
                    {
                        result[i, j] += a[i, k] * b[k, j];
                    }
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Time taken for multiplying matrices {rowsA}x{colsA} and {rowsB}x{colsB}: {stopwatch.Elapsed.TotalMilliseconds} ms");

            return result;
        }

        static int[,] multiplyThreaded(int[,] a, int[,] b, int threadsCount)
        {
            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);
            int colsB = b.GetLength(1);

            if (colsA != rowsB)
            {
                throw new ArgumentException("Matrices must have proper dimensions for multiplication: A columns must equal B rows.");
            }

            int[,] result = new int[rowsA, colsB];

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            Thread[] threads = new Thread[threadsCount];
            int rowsPerThreadMin = rowsA / threadsCount;
            int rowsPerThreadMax = rowsPerThreadMin + 1;
            int threadsWithMax = rowsA % threadsCount;

            int rowsPerThread = rowsPerThreadMax;
            int endRow = 0;

            for (int t = 0; t < threadsCount; t++)
            {
                if (t == threadsWithMax) rowsPerThread = rowsPerThreadMin;
                int startRow = endRow;
                endRow = (t == threadsCount - 1) ? rowsA : startRow + rowsPerThread;

                int localStartRow = startRow;
                int localEndRow = endRow;
                int localT = t;
                threads[t] = new Thread(() =>
                {
                    for (int i = localStartRow; i < localEndRow; i++)
                    {
                        for (int j = 0; j < colsB; j++)
                        {
                            result[i, j] = 0;
                            for (int k = 0; k < colsA; k++)
                            {
                                result[i, j] += a[i, k] * b[k, j];
                            }
                        }
                    }
                });
                threads[t].Start();
            }
            foreach (var thread in threads) thread.Join();
            stopwatch.Stop();
            Console.WriteLine($"Time taken for parallel multiplying matrices {rowsA}x{colsA} and {rowsB}x{colsB} with {threadsCount} threads: {stopwatch.Elapsed.TotalMilliseconds} ms");

            return result;
        }

        static void print(int[,] array)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(array[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        static int[,] generateMatrix(int rows, int colnmns)
        {
            Random rand = new Random();
            int[,] matrix = new int[rows, colnmns];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < colnmns; j++)
                {
                    matrix[i, j] = rand.Next(1, 10);
                }
            }
            return matrix;
        }

        static void Main()
        {
            int n1 = 100;
            int m1 = 100;
            int n2 = 100;
            int m2 = 100;

            int[,] array1 = generateMatrix(n1, m1);
            int[,] array2 = generateMatrix(n2, m2);

            int[] threadsN = [1, 2, 3, 5, 8, 10, 12, 15, 20];

            try
            {
                int[,] result1 = multiply(array1, array2);
                int[,] result2 = new int[n1, m2];
                foreach (int thread in threadsN)
                {
                    result2 = multiplyThreaded(array1, array2, thread);
                }


                if (n1 <= 10 && m1 <= 10 && n2 <= 10 && m2 <= 10)
                {
                    print(array1);
                    print(array2);
                    print(result1);
                    print(result2);
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }
        }
    }
}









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

            bool stop = false;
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

                    if (Math.Abs(xNew[i] - x[i]) < tolerance)
                        stop = true;
                }

                Array.Copy(xNew, x, n);

                if (stop)
                {
                    stopwatch.Stop();
                    Console.WriteLine($"Jacobi sequential converged in {iter + 1} iterations. Time: {stopwatch.Elapsed.TotalMilliseconds} ms");
                    return x;
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Jacobi sequential did not converge within {maxIterations} iterations. Time: {stopwatch.Elapsed.TotalMilliseconds} ms");
            return x;
        }

        static double[] solveJacobiThreaded(double[,] A, double[] b, int threadsCount, double tolerance = 1e-10, int maxIterations = 1000)
        {
            int n = b.Length;
            double[] x = new double[n];
            double[] xNew = new double[n];

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            bool stop = false;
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

                for (int i = 0; i < n; i++)
                {
                    if (Math.Abs(xNew[i] - x[i]) < tolerance)
                    {
                        stop = true;
                        break;
                    }
                }

                Array.Copy(xNew, x, n);

                if (stop)
                {
                    stopwatch.Stop();
                    Console.WriteLine($"Jacobi threaded ({threadsCount} threads) converged in {iter + 1} iterations. Time: {stopwatch.Elapsed.TotalMilliseconds} ms");
                    return x;
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Jacobi threaded ({threadsCount} threads) did not converge within {maxIterations} iterations. Time: {stopwatch.Elapsed.TotalMilliseconds} ms");
            return x;
        }

        static double[,] generateDiagonallyDominantMatrix(int n)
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

        static double[] generateB(int n)
        {
            Random rand = new Random();
            double[] b = new double[n];
            for (int i = 0; i < n; i++)
            {
                b[i] = rand.NextDouble() * 10 - 5;
            }
            return b;
        }

        static void printVector(double[] vector, string label = "")
        {
            if (!string.IsNullOrEmpty(label))
                Console.WriteLine(label);
            for (int i = 0; i < vector.Length; i++)
            {
                Console.Write($"{vector[i]:F6}\t");
            }
            Console.WriteLine("\n");
        }

        static void printMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{matrix[i, j]:F3}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static void Main()
        {
            int n = 10000;
            double[,] A = generateDiagonallyDominantMatrix(n);
            double[] b = generateB(n);

            int[] threadsN = { 1, 2, 3, 5, 8, 10, 12, 15, 20 };

            try
            {
                double[] resultSequential = solveJacobi(A, b);

                double[] resultThreaded = null;
                foreach (int threadCount in threadsN)
                {
                    double[] x0 = new double[n];
                    resultThreaded = solveJacobiThreaded(A, b, threadCount);
                }

                if (n <= 10)
                {
                    Console.WriteLine("Matrix A:");
                    printMatrix(A);
                    Console.WriteLine("Vector b:");
                    printVector(b);
                    Console.WriteLine("Sequential Jacobi result:");
                    printVector(resultSequential);
                    Console.WriteLine("Threaded Jacobi result (last run):");
                    printVector(resultThreaded);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

