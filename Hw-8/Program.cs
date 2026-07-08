namespace Hw_8
{
    internal class Program
    {
        // Делегат
        delegate bool NumberDelegate(int number);

        static void ShowNumbers(int[] array, NumberDelegate method)
        {
            foreach (int item in array)
            {
                if (method(item))
                {
                    Console.Write(item + " ");
                }
            }
            Console.WriteLine();
        }

        static bool IsEven(int n)
        {
            return n % 2 == 0;
        }

        static bool IsOdd(int n)
        {
            return n % 2 != 0;
        }

        static bool IsPrime(int n)
        {
            if (n < 2)
                return false;

            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        static bool IsFibonacci(int n)
        {
            int a = 0;
            int b = 1;

            while (b < n)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }

            return n == 0 || n == b;
        }

        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 8, 10, 13, 15, 21 };

            Console.WriteLine("Парні:");
            ShowNumbers(numbers, IsEven);

            Console.WriteLine("Непарні:");
            ShowNumbers(numbers, IsOdd);

            Console.WriteLine("Прості:");
            ShowNumbers(numbers, IsPrime);

            Console.WriteLine("Фібоначчі:");
            ShowNumbers(numbers, IsFibonacci);

            Console.ReadKey();
        }
    }
}

