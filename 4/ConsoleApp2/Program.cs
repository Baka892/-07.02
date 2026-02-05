using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
    //Задаине 12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] A = new int[30];
            Random rand = new Random();

            // Заполнение исходного массива случайными числами от 0 до 49
            for (int i = 0; i < A.Length; i++)
                A[i] = rand.Next(0, 50);

            // Вывод исходного массива
            Console.WriteLine("Исходный массив A:");
            PrintArray(A);

            // Вычисление суммы элементов, кратных 5
            int sum = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 5 == 0)
                    sum += A[i];
            }

            Console.WriteLine($"\nСумма элементов, кратных 5: {sum}");
        }

        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i].ToString().PadLeft(3) + " ");
                if ((i + 1) % 10 == 0) Console.WriteLine();
            }
            if (arr.Length % 10 != 0) Console.WriteLine();
        }
    }
}
       
