namespace Hw_8
{
    internal class Task2
    {
        static void Main(string[] args)
        {
            Action showTime = () =>
            {
                Console.WriteLine("Час: " + DateTime.Now.ToLongTimeString());
            };

            Action showDate = () =>
            {
                Console.WriteLine("Дата: " + DateTime.Now.ToShortDateString());
            };

            Action showDay = () =>
            {
                Console.WriteLine("День тижня: " + DateTime.Now.DayOfWeek);
            };

            Func<double, double, double> triangleArea = (a, h) =>
            {
                return a * h / 2;
            };

            Func<double, double, double> rectangleArea = (a, b) =>
            {
                return a * b;
            };

            Predicate<double> checkPositive = x => x > 0;

            showTime();
            showDate();
            showDay();

            double a = 6;
            double h = 4;

            if (checkPositive(a) && checkPositive(h))
            {
                Console.WriteLine("Площа трикутника: " + triangleArea(a, h));
            }

            double width = 5;
            double height = 8;

            if (checkPositive(width) && checkPositive(height))
            {
                Console.WriteLine("Площа прямокутника: " + rectangleArea(width, height));
            }

            Console.ReadKey();
        }
    }
}
