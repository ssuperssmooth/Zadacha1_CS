using System;
using System.IO;

namespace Zadacha1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] lines = File.ReadAllLines("task1.txt");
            int n = int.Parse(lines[0]);
            double[,] g = new double[n, n];
            int index = 1;
            for (int i = 0; i < n; i++)
            {
                string[] parts = lines[index++].Split();
                for (int j = 0; j < n; j++)
                {
                    g[i, j] = double.Parse(parts[j]);
                }
            }
            if (!IsSymmetric(g, n))
            {
                Console.WriteLine("Ошибка: матрица не является симметричной.");
                return;
            }
            string[] vector = lines[index].Split();
            double[] x = new double[n];
            for (int i = 0; i < n; i++)
            {
                x[i] = double.Parse(vector[i]);
            }
            double length = CalculateVectorLength(x, g, n);

            Console.WriteLine($"Длина вектора: {length:F2}");
        }

        static bool IsSymmetric(double[,] matrix, int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (Math.Abs(matrix[i, j] - matrix[j, i]) > 1e-9)
                        return false;
                }
            }
            return true;
        }
        static double CalculateVectorLength(double[] x, double[,] g, int n)
        {
            double sum = 0.0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    sum += x[i] * g[i, j] * x[j];
                }
            }
            return Math.Sqrt(sum);

        }
    }
}