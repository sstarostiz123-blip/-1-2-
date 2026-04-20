using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Program
{
    static Dictionary<int, long> memo = new Dictionary<int, long>();

    static long Triangulations(int n)
    {
        if (n < 3) return 0;
        if (n == 3) return 1;

        if (memo.ContainsKey(n))
            return memo[n];

        long result = 0;

        for (int i = 2; i < n; i++)
        {
            result += Triangulations(i) * Triangulations(n - i + 1);
        }

        memo[n] = result;
        return result;
    }


    static string ToFibonacci(int n)
    {
        List<int> fibs = new List<int> { 1, 2 };

        while (fibs[fibs.Count - 1] <= n)
        {
            fibs.Add(fibs[fibs.Count - 1] + fibs[fibs.Count - 2]);
        }

        string result = "";
        bool skip = false;

        for (int i = fibs.Count - 1; i >= 0; i--)
        {
            if (skip)
            {
                result += "0";
                skip = false;
                continue;
            }

            if (fibs[i] <= n)
            {
                result += "1";
                n -= fibs[i];
                skip = true;
            }
            else
            {
                result += "0";
            }
        }

        return result.TrimStart('0');
    }

  
    static List<int> ContinuedFraction(int x, int y)
    {
        List<int> result = new List<int>();

        while (y != 0)
        {
            result.Add(x / y);
            int temp = x % y;
            x = y;
            y = temp;
        }

        return result;
    }


    static double Determinant(double[,] matrix, int n)
    {
        if (n == 1)
            return matrix[0, 0];

        if (n == 2)
            return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];

        double det = 0;

        for (int p = 0; p < n; p++)
        {
            double[,] subMatrix = new double[n - 1, n - 1];

            for (int i = 1; i < n; i++)
            {
                int colIndex = 0;
                for (int j = 0; j < n; j++)
                {
                    if (j == p) continue;
                    subMatrix[i - 1, colIndex++] = matrix[i, j];
                }
            }

            det += Math.Pow(-1, p) * matrix[0, p] * Determinant(subMatrix, n - 1);
        }

        return det;
    }

 
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
   
        Console.Write("Введите n (вершины многоугольника): ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine("Количество разбиений: " + Triangulations(n));

        
        Console.Write("\nВведите число: ");
        int num = int.Parse(Console.ReadLine());
        Console.WriteLine("Фибоначчиевая запись: " + ToFibonacci(num));

     
        Console.Write("\nВведите x: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Введите y: ");
        int y = int.Parse(Console.ReadLine());

        var cf = ContinuedFraction(x, y);
        Console.WriteLine("Цепная дробь: [" + string.Join("; ", cf) + "]");

       
        Console.Write("\nВведите размер матрицы n: ");
        int size = int.Parse(Console.ReadLine());

        double[,] matrix = new double[size, size];
     

        Console.WriteLine("Введите матрицу:");
        for (int i = 0; i < size; i++)
        {
            string[] row = Console.ReadLine()
                .Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (row.Length != size)
            {
                Console.WriteLine("Ошибка: неверное количество элементов в строке");
                i--;
                continue;
            }

            for (int j = 0; j < size; j++)
            {
                matrix[i, j] = double.Parse(row[j], CultureInfo.InvariantCulture);
            }
        }

        Console.WriteLine("Определитель: " + Determinant(matrix, size));
    }
}