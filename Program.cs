using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        bool exit = false;

        do
        {
            Console.WriteLine("Выберите действие");
            Console.WriteLine("1. Угадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");

            int choice = ReadInteger("Введите номер пункта меню:");

            switch (choice)
            {
                case 1:
                    Game();
                    break;
                case 2:
                    Author();
                    break;
                case 3:
                    SortArray();
                    break;
                case 4:
                    exit = Exit();
                    break;
                default:
                    Console.WriteLine("Ошибка. Попробуйте снова.");

                    break;
            }
        }
        while (!exit);
    }


    static int ReadInteger(string message)
    {
        int number;
        Console.WriteLine(message);
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Ошибка ввода. Пожалуйста, введите целое число:");
        }
        return number;
    }

    static double ReadDouble(string message)
    {
        double number;
        Console.WriteLine(message);
        while (!double.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Ошибка ввода. Пожалуйста, введите число:");
        }
        return number;
    }


    static double f(double a)
    {
        return (Math.Sin(a) + Math.Tan(2 * a)) / Math.Sqrt(Math.Log(3, Math.Pow(Math.E, 2)));
    }

    static void Game()
    {
        double a = ReadDouble("Введите число a");
        double correctAnswer = f(a);
        correctAnswer = Math.Round(correctAnswer, 2);

        GuessNumber(correctAnswer);
    }

    static void GuessNumber(double correctAnswer)
    {
        Console.WriteLine("Угадай ответ");

        double userAnswer = ReadDouble("Введите ваш ответ");

        if (Math.Abs(userAnswer - correctAnswer) < 0.001)
        {
            Console.WriteLine("Верно!");
        }
        else
        {
            int attempts = 1;
            bool isCorrect = false;

            while (attempts < 3 && !isCorrect)
            {
                Console.WriteLine($"Неверно, осталось попыток {3 - attempts}");
                attempts++;

                userAnswer = ReadDouble("Введите ваш ответ");

                if (Math.Abs(userAnswer - correctAnswer) < 0.001)
                {
                    isCorrect = true;
                    Console.WriteLine("Верно!");
                }
            }

            if (!isCorrect)
            {
                Console.WriteLine($"Правильный ответ: {correctAnswer:F2}.");
            }
        }
    }


    static void Author()
    {
        Console.WriteLine("Казанцева Дарья Константиновна 6105-090301D");
    }


    static bool Exit()
    {
        while (true)
        {
            Console.WriteLine("Вы точно хотите выйти? д/н :( ");
            string input = Console.ReadLine();

            if (input == "н" || input == "Н")
            {
                Console.WriteLine("Возвращаем вас в меню");
                return false;
            }
            else if (input == "д" || input == "Д")
            {
                Console.WriteLine("До свидания");
                return true;
            }
            else
            {
                Console.WriteLine("Неверный ввод");
            }
        }
    }



    static int ArraySize()

    {
        while (true)
        {
            Console.Write("Введите размер массива: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int size) && size > 0)
            {
                return size;
            }

            Console.WriteLine("Ошибка! Введите целое число больше 0.");
        }
    }


    static int[] RandomArray(int length)
    {
        int[] array = new int[length];
        Random random = new Random();

        for (int i = 0; i < length; i++)
        {
            array[i] = random.Next(1, 100);
        }

        return array;
    }



    static int[] CloneArray(int[] original)
    {
        int[] copy = new int[original.Length];

        for (int i = 0; i < original.Length; i++)
        {
            copy[i] = original[i];
        }

        return copy;
    }


    static void DisplayArray(int[] array)
    {
        if (array.Length > 10)
        {
            Console.WriteLine("Массив вывести не получиться, так как массив больше 10");
            return;
        }

        Console.WriteLine(" массив: " + string.Join(", ", array));
    }


    static int[] BubbleSort(int[] sortedArray)
    {

        int n = sortedArray.Length;


        for (int i = 0; i < n - 1; i++)
        {

            for (int j = 0; j < n - i - 1; j++)
            {
                if (sortedArray[j] > sortedArray[j + 1])
                {

                    int temp = sortedArray[j];
                    sortedArray[j] = sortedArray[j + 1];
                    sortedArray[j + 1] = temp;
                }
            }
        }

        return sortedArray;
    }

    static int[] SelectionSort(int[] sortedArray)
    {

        int n = sortedArray.Length;

        for (int i = 0; i < n - 1; i++)
        {

            int min = i;
            for (int j = i + 1; j < n; j++)
            {
                if (sortedArray[j] < sortedArray[min])
                {
                    min = j;
                }
            }


            int temp = sortedArray[min];
            sortedArray[min] = sortedArray[i];
            sortedArray[i] = temp;
        }

        return sortedArray;
    }



    static void SortArray()
    {
        int length = ArraySize();

        int[] Array = RandomArray(length);

        Console.WriteLine("\nИсходный массив:");
        DisplayArray(Array);


        int[] arrayForBubbleSort = CloneArray(Array);
        int[] arrayForSelectionSort = CloneArray(Array);



        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        int[] bubbleSorted = BubbleSort(arrayForBubbleSort);
        stopwatch.Stop();
        TimeSpan bubbleSortTime = stopwatch.Elapsed;



        stopwatch.Restart();
        int[] selectionSorted = SelectionSort(arrayForSelectionSort);
        stopwatch.Stop();
        TimeSpan selectionSortTime = stopwatch.Elapsed;




        Console.WriteLine("Сортировка пузырьком:");
        DisplayArray(bubbleSorted);
        Console.WriteLine($"Время выполнения: {bubbleSortTime.TotalMilliseconds:F4} мс");

        Console.WriteLine("\nСортировка выбором:");
        DisplayArray(selectionSorted);
        Console.WriteLine($"Время выполнения: {selectionSortTime.TotalMilliseconds:F4} мс");



        if (bubbleSortTime < selectionSortTime)
        {
            Console.WriteLine("Сортировка пузырьком быстрее на {0:F4} мс",
                (selectionSortTime - bubbleSortTime).TotalMilliseconds);
        }
        else if (selectionSortTime < bubbleSortTime)
        {
            Console.WriteLine("Сортировка выбором быстрее на {0:F4} мс",
                (bubbleSortTime - selectionSortTime).TotalMilliseconds);
        }
        else
        {
            Console.WriteLine("Время выполнения одинаково");
        }

    }
}