using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace laba3_OP
{
    internal class Program
    {


        //проверка числа
        static double ProverkaDouble(string prompt)
        {

            while (true)
            {
                Console.WriteLine(prompt);
                string input = Console.ReadLine();
                double value;
                if (double.TryParse(input, out value))
                {
                    return value;
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите число");
                }

            }
        }
        //метод вычисления функции
        static double CalculateFunction(double aDegrees, double bDegrees)
        {
            const double PI = Math.PI;

            double a = aDegrees * PI / 180.0;
            double b = bDegrees * PI / 180.0;

            double numerator = Math.Pow(Math.Sin(a), 2) + Math.Pow(Math.Cos(b), 3);
            double denominator = Math.Pow(Math.Sin(a), 3) - Math.Pow(Math.Cos(b), 2);

            if (denominator == 0)
            {
                Console.WriteLine("Ошибка! Деление на ноль невозможно (знаменатель = 0).");
            }

            double underRoot = numerator / denominator;

            if (underRoot < 0)
            {
                Console.WriteLine("Ошибка! Выражение под корнем меньше нуля. Корень извлечь нельзя.");
            }
            return Math.Round(Math.Sqrt(underRoot), 2);
        }
        //метод для игры угадайка
        static void PlayGame()
        {
            Console.WriteLine("ОТГАДАЙ ОТВЕТ");
            Console.WriteLine("Вычисляется функция: y = √((sin²a + cos³b)/(sin³a - cos²b)");
            double aDegrees = ProverkaDouble("Введите a(в градусах): ");
            double bDegrees = ProverkaDouble("Введите b(в градусах): ");

            double answer = CalculateFunction(aDegrees, bDegrees);
            if (double.IsNaN(answer))
            {
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey();
            }
        }
        //метод для вывода информации об авторе
        static void Author()
        {
            Console.WriteLine("ОБ АВТОРЕ");
            Console.WriteLine("ФИО: Егорова Дарья Николаевна");
            Console.WriteLine("Группа: 6101-090301D");
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();

        }

        //метод для ввода и проверки размера массива
        static int CheckLength()
        {
            while (true)
            {
                Console.Write("Введите размер массива n: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int n) && n > 0)
                {
                    return n;
                }
                else
                {
                    Console.WriteLine("Ошибка! Размер массива должен быть положительным целым числом.");
                }
            }
        }
        //метод создания массива
        static int[] ArrayCreated(int size)
        {
            int[] array = new int[size];
            Random rnd = new Random();

            for (int i = 0; i < size; i++)
            {
                array[i] = rnd.Next(0, 1000);
            }

            return array;
        }
        //метод для создания копий массива
        static int[] CloneArray(int[] source)
        {
            int[] copy = new int[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;

        }
        //метод для вывода массива
        static void PrintArray(int[] array)
        {
            const int LEN = 10;
            if (array.Length > LEN)
            {
                Console.WriteLine("Массив не может быть выведен на экран так как он больше " + LEN);
            }
            else
            {
                for (int i = 0; i < array.Length; i++)
                {
                    if (i == array.Length - 1)
                     {
                        Console.WriteLine(array[i]);
                    }
                    else
                    {
                        Console.Write(array[i] + ", ");
                    }
                }

            }
        }
        //метод для сортировки вставками
        static int[] InsertionSort(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i];
                int j = i - 1;
                while (j >= 0 && a[j] > key)
                {
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = key;
            }
            return a;
        }
        //метод для сортировки Шелла
        static int[] ShellSort(int[] a)
        {
            int n = a.Length;
            int gap = n / 2;
            while (gap > 0)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = a[i];
                    int j;
                    for (j = i; j >= gap && a[j - gap] > temp; j -= gap)
                    {
                        a[j] = a[j - gap];
                    }
                    a[j] = temp;
                }
                gap /= 2;
            }
            return a;
        }
        //метод для сортировок
        static void SortMenu()
        {
            Console.WriteLine("СОРТИРОВКА МАССИВА");
            //вводим размер 
            int n = CheckLength();

            //создаем и заполняем
            int[] originalArray = ArrayCreated(n);

            //выводим массив
            Console.WriteLine("Исходный массив:");
            PrintArray(originalArray);

            //создаем копии массива
            int[] arrayForInsertion = CloneArray(originalArray);
            int[] arrayForShell = CloneArray(originalArray);

            //сортировка вставками и замер времени
            Stopwatch swInsertion = Stopwatch.StartNew();
            arrayForInsertion = InsertionSort(arrayForInsertion);
            swInsertion.Stop();

            // 6. Сортировка Шелла + замер времени
            Stopwatch swShell = Stopwatch.StartNew();
            arrayForShell = ShellSort(arrayForShell);
            swShell.Stop();

            // 7. Вывод отсортированных массивов
            Console.WriteLine("Массив после сортировки ВСТАВКАМИ:");
            PrintArray(arrayForInsertion);
            Console.WriteLine("Массив после сортировки ШЕЛЛА:");
            PrintArray(arrayForShell);

            // 8. Сравнение времени
            Console.WriteLine("--- РЕЗУЛЬТАТЫ СРАВНЕНИЯ ---");
            Console.WriteLine($"Время сортировки вставками: {swInsertion.Elapsed.TotalMilliseconds} мс");
            Console.WriteLine($"Время сортировки Шелла: {swShell.Elapsed.TotalMilliseconds} мс");
            if (swInsertion.Elapsed < swShell.Elapsed)
                Console.WriteLine("Сортировка вставками оказалась быстрее.");
            else if (swShell.Elapsed < swInsertion.Elapsed)
                Console.WriteLine("Сортировка Шелла оказалась быстрее.");
            else
                Console.WriteLine("Время выполнения обеих сортировок одинаково.");

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
        //метод для выхода
        static bool ExitProgram()
        {
            while (true)
            {
                Console.Write("Вы действительно хотите выйти? (д/н): ");
                string confirm = Console.ReadLine();
                if (confirm == "д")
                {
                    Console.WriteLine("Выход из программы...");
                    return true;
                }
                else if (confirm == "н")
                {
                    Console.WriteLine("Возврат в меню...");
                    return false;
                }
                else
                {
                    Console.WriteLine("Введите только <д> или <н>");
                }
            }
        }
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {

                Console.WriteLine("МЕНЮ");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите пункт меню: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayGame();
                        break;
                    case "2":
                        Author();
                        break;
                    case "3":
                        SortMenu();
                        break;
                    case "4":
                        exit = ExitProgram();
                        break;
                    default:
                        Console.WriteLine("Ошибка! Неверный пункт меню. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}

