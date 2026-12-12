using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabBasics3
{
    class Program
    {
        const double Pi = Math.PI;
        //Проверки ввода
        static int GetValidIntInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                Console.WriteLine("Ошибка: введено не целое число. Попробуйте снова.");
            }
        }
        static double GetValidDoubleInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (double.TryParse(input, out double value))
                {
                    return value;
                }

                Console.WriteLine("Ошибка: введено не число. Повторите ввод.");
            }
        }
        //Для функции
        static double CalculateFunction(double a, double b)
        {
            double f1 = Math.Log(b, 5);
            double f2 = Math.Cos(2 * Pi * a / 180.0);
            double f3 = f1 / f2;
            double f4 = Math.Sin(f3);
            double f5 = Math.Pow(f4, 2);
            return Math.Round(f5, 2);
        }
        static bool CheckDomain(double b, double cosValue)
        {
            return b > 0 && cosValue > 0;
        }
        static void Funky()
        {
            Console.WriteLine("ОДЗ: b > 0, cos(2*a) > 0");
            double a, b;
            double roundf;
            while (true)
            {
                Console.WriteLine("Введите число a:");
                a = GetValidDoubleInput("a = ");
                Console.WriteLine("Введите число b:");
                b = GetValidDoubleInput("b = ");

                double cosValue = Math.Cos(2 * Pi * a / 180.0);

                if (CheckDomain(b, cosValue))
                {
                    roundf = CalculateFunction(a, b);
                    break;
                }
                else
                {
                    Console.WriteLine("Введены значения, не входящие в ОДЗ. Повторите ввод.\n");
                }
            }

            Console.WriteLine($"Попробуйте отгадать ответ (округлён до двух знаков после запятой)!");
            int attempts = 3;

            while (attempts > 0)
            {
                Console.WriteLine($"Введите ваш ответ (Осталось попыток: {attempts})");
                double answer = GetValidDoubleInput("Ваш ответ: ");
                double roundAnswer = Math.Round(answer, 2);

                if (roundAnswer == roundf)
                {
                    Console.WriteLine("Вы правильно отгадали!");
                    attempts = 0;
                }
                else
                {
                    attempts--;
                    Console.WriteLine("Ответ неверный.");
                    if (attempts == 0)
                    {
                        Console.WriteLine("Попытки кончились, вы проиграли!");
                        Console.WriteLine($"Правильный ответ: {roundf}");
                    }
                }
            }
        }
        //Автор
        static void ShowMe()
        {
            Console.WriteLine("\n--- Об авторе ---");
            Console.WriteLine("ФИО: Дунилин Павел Леонидович");
            Console.WriteLine("Номер группы: 6106-090301D");
            Console.WriteLine("------------------\n");
        }
        //Мат. Тест
        static void Mathtest()
        {
            var rnd = new Random();
            Console.WriteLine("Вам будет задано 3 простых вопроса, посмотрите сколько правильных ответов у вас выйдет!");
            int correct = 0;
            int questions = 0;
            int expected = 0;
            while (questions < 3)
            {
                int x = rnd.Next(1, 10);
                int y = rnd.Next(1, 10);
                int operation = rnd.Next(1, 3);
                string opsymbol = "";
                switch (operation)
                {
                    case 0:
                        opsymbol = "+";
                        expected = x + y;
                        break;
                    case 1:
                        opsymbol = "-";
                        expected = x - y;
                        break;
                    case 2:
                        opsymbol = "*";
                        expected = x * y;
                        break;
                }
                Console.WriteLine($"Вопрос {questions + 1}: Сколько будет {x} {opsymbol} {y} ?");
                int ok = GetValidIntInput("Ваш ответ: ");
                if (ok == expected)
                {
                    correct++;
                    Console.WriteLine("Верный ответ!");
                }
                else
                {
                    Console.WriteLine($"Неверный ответ. Правильный ответ: {expected}");
                }
                questions++;
            }
            Console.WriteLine($"Верных ответов: {correct} из 3");
        }
        //Сортировки
        static void GnomeSort(int[] arr)
        {
            int index = 0;
            int n = arr.Length;

            while (index < n)
            {
                if (index == 0 || arr[index] >= arr[index - 1])
                {
                    index++;
                }
                else
                {
                    int temp = arr[index];
                    arr[index] = arr[index - 1];
                    arr[index - 1] = temp;
                    index--;
                }
            }
        }
        static void InsertionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }
        //Массивы и всё что связано
        static int[] CreateAndFillArray(int length)
        {
            Random rand = new Random();
            int[] arr = new int[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = rand.Next(-10000, 10001);
            }
            return arr;
        }
        static int[] CloneArray(int[] source)
        {
            return (int[])source.Clone();
        }
        static void PrintArray(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10.");
                return;
            }

            Console.WriteLine(string.Join(", ", arr));
        }
        static int GetArrayLength()
        {
            while (true)
            {
                int length = GetValidIntInput("Введите размер массива n (больше 0): ");
                if (length > 0)
                {
                    return length;
                }
                Console.WriteLine("Размер массива должен быть больше 0. Попробуйте снова.");
            }
        }
        static void SortTheStuff()
        {
            int n = GetArrayLength();
            int[] originalArray = CreateAndFillArray(n);
            int[] arrayForGnome = CloneArray(originalArray);
            int[] arrayForInsertion = CloneArray(originalArray);
            var swGnome = Stopwatch.StartNew(); // Запуск Гномьей
            GnomeSort(arrayForGnome);
            swGnome.Stop();
            var swInsertion = Stopwatch.StartNew(); // Запуск Вставочной
            InsertionSort(arrayForInsertion);
            swInsertion.Stop();
            Console.WriteLine("\nМассив до сортировки:");
            PrintArray(originalArray);
            Console.WriteLine("\nМассив после гномьей сортировки:");
            PrintArray(arrayForGnome);
            Console.WriteLine("\nМассив после сортировки вставками:");
            PrintArray(arrayForInsertion);
            Console.WriteLine($"\nВремя выполнения гномьей сортировки: {swGnome.ElapsedMilliseconds} мс");
            Console.WriteLine($"Время выполнения сортировки вставками: {swInsertion.ElapsedMilliseconds} мс");
            if (swGnome.ElapsedMilliseconds < swInsertion.ElapsedMilliseconds)
            {
                Console.WriteLine("Гномья сортировка оказалась быстрее в этом запуске.");
            }
            else if (swInsertion.ElapsedMilliseconds < swGnome.ElapsedMilliseconds)
            {
                Console.WriteLine("Сортировка вставками оказалась быстрее в этом запуске.");
            }
            else
            {
                Console.WriteLine("Время выполнения обеих сортировок совпало.");
            }
        }

        //Меню
        static void ShowMenu()
        {
        Console.WriteLine("========== Меню ==========");
        Console.WriteLine("1. Отгадай ответ");
        Console.WriteLine("2. Об авторе");
        Console.WriteLine("3. Математический тест");
        Console.WriteLine("4. Сортировка массива");
        Console.WriteLine("5. Выход");
        Console.WriteLine("==========================");
        }
        //Выход
        static bool IsExitSelected()
        {
            while (true)
            {
                Console.Write("Вы действительно хотите выйти? (д/н): ");
                string confirm = Console.ReadLine();

                if (confirm == "д")
                {
                    Console.WriteLine("До свидания!");
                    return true;
                }
                else if (confirm == "н")
                {
                    Console.WriteLine("Возвращаемся в меню.");
                    return false;
                }
                else
                {
                    Console.WriteLine("Ошибка: нужно ввести «д» или «н».");
                }
            }
        }
        //Программа
        static void Main()
        {
            bool exit = false;

            while (!exit)
            {
                ShowMenu();
                int choice = GetValidIntInput("Выберите пункт меню: ");

                switch (choice)
                {
                    case 1:
                        Funky();
                        break;
                    case 2:
                        ShowMe();
                        break;
                    case 3:
                        Mathtest();
                        break;
                    case 4:
                        SortTheStuff();
                        break;
                    case 5:
                        exit = IsExitSelected();
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Введите число от 1 до 5.");
                        break;
                }
            }
        }
    }
}

