using System;

class Program
{
    static void Main()
    {
        int[][] As = { new int[] { 1, 3, 5 }, new int[] { 1, 2, 3 }, new int[] { 1, 4, 7, 10 } };
        int[][] Bs = { new int[] { 2, 4, 6 }, new int[] { 1, 2, 3 }, new int[] { 2, 4, 6, 8, 10 } };

        Console.WriteLine("Задача1:");
        for (int t = 0; t < As.Length; t++)
        {
            int[] A = As[t], B = Bs[t];
            int i = 0, j = 0, count = 0;
            int[] res = new int[Math.Min(A.Length, B.Length)];
            int k = 0;

            while (i < A.Length && j < B.Length)
            {
                count++;
                if (A[i] == B[j]) { res[k++] = A[i]; i++; j++; }
                else if (A[i] < B[j]) i++;
                else j++;
            }

            Console.WriteLine($"Пересечение {t + 1}: итераций={count}");
        }

        int[][] Arrs = { new int[] { 1, 2, 3, 4, 1 }, new int[] { 1, 2, 3, 1, 2, 3 }, new int[] { 1, 2, 3, 1 } };
        int[] Ks = { 4, 3, 1 };

        Console.WriteLine("\nЗадача2:");
        for (int t = 0; t < Arrs.Length; t++)
        {
            int[] A = Arrs[t];
            int K = Ks[t];
            int count = 0;
            string res = "NO";

            if (K != 0)
            {
                for (int i = 0; i < A.Length - K; i++)
                {
                    count++;
                    if (A[i] == A[i + K]) { res = "YES"; break; }
                }
            }

            Console.WriteLine($"Результат {t + 1}: {res}, итераций={count}");
        }

        int[] sizes = { 100, 1000, 10000 };
        Random rnd = new Random();
        Console.WriteLine("\nБольшие массивы:");

        foreach (int size in sizes)
        {
            int[] A = new int[size];
            int[] B = new int[size];
            for (int i = 0; i < size; i++) { A[i] = i * 2; B[i] = i * 2 + 1; }

            int i1 = 0, j1 = 0, count1 = 0, k1 = 0;
            int[] res1 = new int[Math.Min(A.Length, B.Length)];
            while (i1 < A.Length && j1 < B.Length)
            {
                count1++;
                if (A[i1] == B[j1]) { res1[k1++] = A[i1]; i1++; j1++; }
                else if (A[i1] < B[j1]) i1++;
                else j1++;
            }
            Console.WriteLine($"Задача1 (n={size}): итераций={count1}");

            int[] arr = new int[size];
            for (int i = 0; i < size; i++) arr[i] = rnd.Next(0, 50);

            int count2 = 0; string res2 = "NO"; int K = 10;
            for (int i = 0; i < arr.Length - K; i++)
            {
                count2++;
                if (arr[i] == arr[i + K]) { res2 = "YES"; break; }
            }
            Console.WriteLine($"Задача2 (n={size}, K={K}): {res2}, итераций={count2}");
        }
    }
}
