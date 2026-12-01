namespace Task_3_2
{
    internal class Program
    {
        enum Figure
        {
            None,
            Cube,
            Sphere,
            Cilynder,
        }

        static void Main(string[] args)
        {
            do
            {
                Figure figure = GetFigure("Выберите фигуру");
                switch (figure)
                {
                    case Figure.Cube:
                        double side = GetPositiveNumber("Введите грань куба = ");
                        double volume = GetCubeVolume(side);
                        Console.WriteLine($"Объем куба {volume}");
                        break;
                    case Figure.Sphere:
                        double radius = GetPositiveNumber("Введите радиус = ");
                        volume = GetShereVolume(radius);
                        Console.WriteLine($"Объем сферы {volume}");
                        break;
                    case Figure.Cilynder:
                        double height = GetPositiveNumber("Введите высоту цилиндра = ");
                        radius = GetPositiveNumber("Введите радиус = ");
                        volume = GetCilynderVolume(height, radius);
                        Console.WriteLine($"Объем цидиндра {volume}");
                        break;
                    default:
                        Console.WriteLine("Нет такой фигуры");
                        break;
                }
            }
            while (Exit());
        }

        private static double GetCilynderVolume(double height, double radius)
        {
            return Math.PI * radius * radius * height;
        }

        private static double GetShereVolume(double radius)
        {
            return 4.0 / 3 * Math.PI * Math.Pow(radius, 3);
        }

        private static double GetCubeVolume(double side)
        {
            return Math.Pow(side, 3);
        }

        private static double GetPositiveNumber(string message)
        {
            while (true)
            {
                double value = GetNumber(message);
                if (value > 0)
                {
                    return value;
                }

                Console.WriteLine("Введите число большее нуля.");
            }
        }

        private static double GetNumber(string message = "")
        {
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out var number))
                {
                    return number;
                }

                Console.WriteLine("Введено не число, попробуйте еще раз.");
            }
        }

        private static Figure GetFigure(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                Console.WriteLine($"Для выбора куба введите - {(int)Figure.Cube} или Cube");
                Console.WriteLine($"Для выбора шара введите - {(int)Figure.Sphere} или Sphere");
                Console.WriteLine($"Для выбора цилиндра введите - {(int)Figure.Cilynder} или Cilynder");
                if (Enum.TryParse(Console.ReadLine(), ignoreCase: true, out Figure figure))
                {
                    return figure;
                }

                Console.WriteLine("Введите корректную фигуру");
            }
        }

        private static bool Exit()
        {
            Console.WriteLine("Продолжить? да/нет");
            string? input = Console.ReadLine();
            if (input == "да" || input == "yes" || input == "д" || input == "y"
                || input == "Да" || input == "Yes" || input == "Д" || input == "Y"
                || input == "ДА" || input == "YES")
            {
                return true;
            }

            return false;
        }
    }
}
