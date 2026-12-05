using System;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            double[] A = new double[5];
            double[,] B = new double[3, 4];
            Random rand = new Random();

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"Enter A[{i}]: ");
                A[i] = double.Parse(Console.ReadLine());
            }

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    B[i, j] = Math.Round(rand.NextDouble() * 10, 2);
                }
            }

            Console.WriteLine("Array A:");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write(A[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Array B:");
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    Console.Write(B[i, j] + "\t");
                }
                Console.WriteLine();
            }

            double max = A[0];
            double min = A[0];
            double totalSum = 0;
            double totalProd = 1;
            double evenSumA = 0;
            double oddColsSumB = 0;

            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] > max) max = A[i];
                if (A[i] < min) min = A[i];
                totalSum += A[i];
                totalProd *= A[i];
                if (A[i] % 2 == 0)
                {
                    evenSumA += A[i];
                }
            }

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    if (B[i, j] > max) max = B[i, j];
                    if (B[i, j] < min) min = B[i, j];
                    totalSum += B[i, j];
                    totalProd *= B[i, j];
                    if (j % 2 != 0)
                    {
                        oddColsSumB += B[i, j];
                    }
                }
            }

            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Total sum: {totalSum}");
            Console.WriteLine($"Total product: {totalProd}");
            Console.WriteLine($"Sum of even elements in A: {evenSumA}");
            Console.WriteLine($"Sum of odd columns in B: {oddColsSumB}");

            Console.WriteLine("==========");

            // Task 2
            int[,] arr2 = new int[5, 5];
            for (int i = 0; i < arr2.GetLength(0); i++)
            {
                for (int j = 0; j < arr2.GetLength(1); j++)
                {
                    arr2[i, j] = rand.Next(-100, 101);
                    Console.Write(arr2[i, j] + "\t");
                }
                Console.WriteLine();
            }

            int min2 = arr2[0, 0];
            int max2 = arr2[0, 0];
            int minIdx = 0;
            int maxIdx = 0;
            int index = 0;

            for (int i = 0; i < arr2.GetLength(0); i++)
            {
                for (int j = 0; j < arr2.GetLength(1); j++)
                {
                    if (arr2[i, j] < min2)
                    {
                        min2 = arr2[i, j];
                        minIdx = index;
                    }
                    if (arr2[i, j] > max2)
                    {
                        max2 = arr2[i, j];
                        maxIdx = index;
                    }
                    index++;
                }
            }

            if (minIdx > maxIdx)
            {
                int temp = minIdx;
                minIdx = maxIdx;
                maxIdx = temp;
            }

            int betweenSum = 0;
            index = 0;
            for (int i = 0; i < arr2.GetLength(0); i++)
            {
                for (int j = 0; j < arr2.GetLength(1); j++)
                {
                    if (index > minIdx && index < maxIdx)
                    {
                        betweenSum += arr2[i, j];
                    }
                    index++;
                }
            }

            Console.WriteLine($"Min: {min2}, Max: {max2}");
            Console.WriteLine($"Sum between min and max: {betweenSum}");

            Console.WriteLine("==========");

            // Task 3
            Console.Write("Enter text to encrypt: ");
            string text3 = Console.ReadLine();
            Console.Write("Enter shift: ");
            int shift = int.Parse(Console.ReadLine());

            string encrypted = "";
            for (int i = 0; i < text3.Length; i++)
            {
                char ch = text3[i];
                if (ch >= 'A' && ch <= 'Z')
                {
                    int offset = (ch - 'A' + shift) % 26;
                    if (offset < 0) offset += 26;
                    encrypted += (char)('A' + offset);
                }
                else if (ch >= 'a' && ch <= 'z')
                {
                    int offset = (ch - 'a' + shift) % 26;
                    if (offset < 0) offset += 26;
                    encrypted += (char)('a' + offset);
                }
                else
                {
                    encrypted += ch;
                }
            }
            Console.WriteLine($"Encrypted: {encrypted}");

            string decrypted = "";
            for (int i = 0; i < encrypted.Length; i++)
            {
                char ch = encrypted[i];
                if (ch >= 'A' && ch <= 'Z')
                {
                    int offset = (ch - 'A' - shift) % 26;
                    if (offset < 0) offset += 26;
                    decrypted += (char)('A' + offset);
                }
                else if (ch >= 'a' && ch <= 'z')
                {
                    int offset = (ch - 'a' - shift) % 26;
                    if (offset < 0) offset += 26;
                    decrypted += (char)('a' + offset);
                }
                else
                {
                    decrypted += ch;
                }
            }
            Console.WriteLine($"Decrypted: {decrypted}");

            Console.WriteLine("==========");

            // Task 4
            int[,] m1 = new int[2, 2]
            {
                { 1, 2 },
                { 3, 4 }
            };
            int[,] m2 = new int[2, 2]
            {
                { 5, 6 },
                { 7, 8 }
            };

            Console.Write("Enter number to multiply matrix: ");
            int multNum = int.Parse(Console.ReadLine());

            int[,] multByNum = new int[2, 2];
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    multByNum[i, j] = m1[i, j] * multNum;
                }
            }
            Console.WriteLine("Matrix * number:");
            PrintMatrix(multByNum);

            int[,] sumMat = new int[2, 2];
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    sumMat[i, j] = m1[i, j] + m2[i, j];
                }
            }
            Console.WriteLine("Matrix + Matrix:");
            PrintMatrix(sumMat);

            int[,] prodMat = new int[2, 2];
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    int cell = 0;
                    for (int k = 0; k < 2; k++)
                    {
                        cell += m1[i, k] * m2[k, j];
                    }
                    prodMat[i, j] = cell;
                }
            }
            Console.WriteLine("Matrix * Matrix:");
            PrintMatrix(prodMat);

            Console.WriteLine("==========");

            // Task 5
            Console.Write("Enter expression (+ and -): ");
            string expr = Console.ReadLine();

            int result5 = 0;
            string currentNum = "";
            char sign = '+';

            for (int i = 0; i < expr.Length; i++)
            {
                char ch = expr[i];
                if (ch == ' ')
                {
                    continue;
                }

                if (ch == '+' || ch == '-')
                {
                    if (currentNum != "")
                    {
                        int val = int.Parse(currentNum);
                        if (sign == '+') result5 += val;
                        else result5 -= val;
                        currentNum = "";
                    }
                    sign = ch;
                }
                else
                {
                    currentNum += ch;
                }
            }

            if (currentNum != "")
            {
                int val = int.Parse(currentNum);
                if (sign == '+') result5 += val;
                else result5 -= val;
            }

            Console.WriteLine($"Result: {result5}");
        }

        static void PrintMatrix(int[,] mat)
        {
            for (int i = 0; i < mat.GetLength(0); i++)
            {
                for (int j = 0; j < mat.GetLength(1); j++)
                {
                    Console.Write(mat[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}