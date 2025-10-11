namespace Пар._обч_
{
    internal class lab1
    {
        static int[,] add(int[,] a, int[,] b)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            if (rows != b.GetLength(0) || cols != b.GetLength(1))
            {
                throw new ArgumentException("Matrices must have the same dimensions");
            }
            int[,] result = new int[rows, cols];

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"Time taken for adding matrixes {rows}x{cols}: {stopwatch.Elapsed.TotalMilliseconds} ms");
            return result;
        }
        static int[,] substract(int[,] a, int[,] b)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            if (rows != b.GetLength(0) || cols != b.GetLength(1))
            {
                throw new ArgumentException("Matrices must have the same dimensions");
            }
            int[,] result = new int[rows, cols];

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = a[i, j] - b[i, j];
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"Time taken for substracting matrixes {rows}x{cols}: {stopwatch.Elapsed.TotalMilliseconds} ms");
            return result;
        }

        static int[,] addThreaded(int[,] a, int[,] b, int threadCount)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            if (rows != b.GetLength(0) || cols != b.GetLength(1))
                throw new ArgumentException("Matrices must have the same dimensions");

            int[,] result = new int[rows, cols];

            Thread[] threads = new Thread[threadCount];
            int rowsPerThreadMin = rows / threadCount;
            int rowsPerThreadMax = rowsPerThreadMin + 1;
            int threadsWithMax = rows % threadCount;

            int rowsPerThread = rowsPerThreadMax;
            int endRow = 0;
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int t = 0; t < threadCount; t++)
            {
                if (t >= threadsWithMax) rowsPerThread = rowsPerThreadMin;
                int startRow = endRow;
                endRow = (t == threadCount - 1) ? rows : startRow + rowsPerThread;

                int localStartRow = startRow;
                int localEndRow = endRow;
                threads[t] = new Thread(() =>
                {
                    for (int i = localStartRow; i < localEndRow; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            result[i, j] = a[i, j] + b[i, j];
                        }
                    }
                });
                threads[t].Start();
            }

            foreach (var thread in threads)
                thread.Join();

            stopwatch.Stop();
            Console.WriteLine($"Time taken for parallel adding of matrixex {rows}x{cols} with {threadCount} threads: {stopwatch.Elapsed.TotalMilliseconds} ms");
            return result;
        }
        static int[,] substractThreaded(int[,] a, int[,] b, int threadCount)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            if (rows != b.GetLength(0) || cols != b.GetLength(1))
                throw new ArgumentException("Matrices must have the same dimensions");

            int[,] result = new int[rows, cols];

            Thread[] threads = new Thread[threadCount];
            int rowsPerThreadMin = rows / threadCount;
            int rowsPerThreadMax = rowsPerThreadMin + 1;
            int threadsWithMax = rows % threadCount;
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            int rowsPerThread = rowsPerThreadMax;
            int endRow = 0;
            for (int t = 0; t < threadCount; t++)
            {
                if (t >= threadsWithMax) rowsPerThread = rowsPerThreadMin;
                int startRow = endRow;
                endRow = (t == threadCount - 1) ? rows : startRow + rowsPerThread;

                int localStartRow = startRow;
                int localEndRow = endRow;
                threads[t] = new Thread(() =>
                {
                    for (int i = localStartRow; i < localEndRow; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            result[i, j] = a[i, j] - b[i, j];
                        }
                    }
                });
                threads[t].Start();
            }

            foreach (var thread in threads)
                thread.Join();

            stopwatch.Stop();
            Console.WriteLine($"Time taken for parallel substraction of matrixex {rows}x{cols} with {threadCount} threads: {stopwatch.Elapsed.TotalMilliseconds} ms");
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
                    matrix[i, j] = rand.Next(1, 100);
                }
            }
            return matrix;
        }

        static void Main()
        {
            int n = 10000;
            int m = 10000;
            int threadNumber = 3;
            int[,] array1 = generateMatrix(n, m);
            int[,] array2 = generateMatrix(n, m);

            try
            {
                int[,] result1 = add(array1, array2);
                int[,] result2 = addThreaded(array1, array2, threadNumber);
                int[,] result3 = substract(array1, array2);
                int[,] result4 = substractThreaded(array1, array2, threadNumber);

                if (n <= 10 && m <= 10)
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