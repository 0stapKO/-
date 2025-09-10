namespace Пар._обч_
{
    internal class lab1
    {
        static int[,] multiply(int[,] a, int[,] b)
        {
            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);
            int colsB = b.GetLength(1);

            if (colsA != rowsB)
            {
                throw new ArgumentException("Matrices must have compatible dimensions for multiplication: A columns must equal B rows.");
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
            Console.WriteLine($"Time taken for multiplying matrices: {stopwatch.Elapsed.TotalMilliseconds} ms");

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
                throw new ArgumentException("Matrices must have compatible dimensions for multiplication: A columns must equal B rows.");
            }

            int[,] result = new int[rowsA, colsB];
            int resultElementsN = rowsA * colsB;

            Thread[] threads = new Thread[threadsCount];
            int rowsPerThreadMin = rowsA / threadsCount;
            int rowsPerThreadMax = rowsPerThreadMin + 1;
            int threadsWithMax = rowsA % threadsCount;

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            int rowsPerThread = rowsPerThreadMax;
            int endRow = 0;

            for (int t = 0; t < threadsCount; t++)
            {
                if (t >= threadsWithMax) rowsPerThread = rowsPerThreadMin;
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
            Console.WriteLine($"Time taken for parallel multiplying matrices: {stopwatch.Elapsed.TotalMilliseconds} ms");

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
            int n1 = 1000;
            int m1 = 1000;
            int n2 = 1000;
            int m2 = 1000;
            int threadNumber = 4;
            int[,] array1 = generateMatrix(n1, m1);
            int[,] array2 = generateMatrix(n2, m2);

            try
            {
                int[,] result1 = multiply(array1, array2);
                int[,] result2 = multiplyThreaded(array1, array2, threadNumber);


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