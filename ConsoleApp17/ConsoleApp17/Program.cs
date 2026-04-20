using System;
using System.Diagnostics;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Write("Введите размер массива: ");
        int n = int.Parse(Console.ReadLine());


        int[] array = new int[n];

        Console.WriteLine("Выберите способ заполнения:");
        Console.WriteLine("1 - случайные числа");
        Console.WriteLine("2 - ввод с клавиатуры");
        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            Random rand = new Random();
            for (int i = 0; i < n; i++)
                array[i] = rand.Next(0, 100);
        }
        else
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write($"a[{i}] = ");
                array[i] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\nИсходный массив:");
        PrintArray(array);

        // Копируем массив вручную 
        int[] arrQuick = new int[n];
        int[] arrShaker = new int[n];
        for (int i = 0; i < n; i++)
        {
            arrQuick[i] = array[i];
            arrShaker[i] = array[i];
        }

        // Быстрая сортировка
        int compQuick = 0, swapQuick = 0;
        Stopwatch sw1 = Stopwatch.StartNew();
        QuickSort(arrQuick, 0, n - 1, ref compQuick, ref swapQuick, n <= 15);
        sw1.Stop();

        // Шейкерная сортировка
        int compShaker = 0, swapShaker = 0;
        Stopwatch sw2 = Stopwatch.StartNew();
        ShakerSort(arrShaker, n, ref compShaker, ref swapShaker, n <= 15);
        sw2.Stop();

        Console.WriteLine("\nОтсортировано (QuickSort):");
        PrintArray(arrQuick);

        Console.WriteLine("\nОтсортировано (ShakerSort):");
        PrintArray(arrShaker);

        Console.WriteLine("\nПроверка упорядоченности:");
        Console.WriteLine($"QuickSort: {IsSorted(arrQuick)}");
        Console.WriteLine($"ShakerSort: {IsSorted(arrShaker)}");

        Console.WriteLine("\nТаблица результатов:");
        Console.WriteLine("Алгоритм\tВремя(мс)\tСравнения\tОбмены");
        Console.WriteLine($"QuickSort\t{sw1.ElapsedMilliseconds}\t\t{compQuick}\t\t{swapQuick}");
        Console.WriteLine($"ShakerSort\t{sw2.ElapsedMilliseconds}\t\t{compShaker}\t\t{swapShaker}");
    }

    static void PrintArray(int[] arr)
    {
        foreach (int x in arr)
            Console.Write(x + " ");
        Console.WriteLine();
    }

    static bool IsSorted(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] < arr[i - 1])
                return false;
        return true;
    }

    // Хоара
    static void QuickSort(int[] arr, int left, int right, ref int comp, ref int swap, bool showSteps)
    {
        int i = left;
        int j = right;
        int pivot = arr[(left + right) / 2];

        while (i <= j)
        {
            while (arr[i] < pivot)
            {
                i++;
                comp++;
            }

            while (arr[j] > pivot)
            {
                j--;
                comp++;
            }

            if (i <= j)
            {
                Swap(arr, i, j);
                swap++;
                i++;
                j--;
            }
        }

        if (showSteps)
        {
            Console.WriteLine("Шаг QuickSort:");
            PrintArray(arr);
        }

        if (left < j)
            QuickSort(arr, left, j, ref comp, ref swap, showSteps);
        if (i < right)
            QuickSort(arr, i, right, ref comp, ref swap, showSteps);
    }

    // Шейкерная сортировка
    static void ShakerSort(int[] arr, int n, ref int comp, ref int swap, bool showSteps)
    {
        int left = 0, right = n - 1;

        while (left <= right)
        {
            for (int i = left; i < right; i++)
            {
                comp++;
                if (arr[i] > arr[i + 1])
                {
                    Swap(arr, i, i + 1);
                    swap++;
                }
            }
            right--;

            for (int i = right; i > left; i--)
            {
                comp++;
                if (arr[i] < arr[i - 1])
                {
                    Swap(arr, i, i - 1);
                    swap++;
                }
            }
            left++;

            if (showSteps)
            {
                Console.WriteLine("Шаг ShakerSort:");
                PrintArray(arr);
            }
        }
    }

    static void Swap(int[] arr, int i, int j)
    {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }
}
