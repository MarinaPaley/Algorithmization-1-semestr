namespace Task_3_2
{
    /// <summary>
    /// Задание 3-2.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Фигуры.
        /// </summary>
        enum Figure
        {
            /// <summary>
            ///Фигура не выбрана.
            /// </summary>
            None,

            /// <summary>
            /// Куб.
            /// </summary>
            Cube,

            /// <summary>
            /// Шар.
            /// </summary>
            Ball,

            /// <summary>
            /// Цилиндр.
            /// </summary>
            Cylinder,
        }

        /// <summary>
        /// Основная функция.
        /// </summary>
        static void Main()
        {
            do
            {
                Figure figure = GetFigure("Выберите фигуру");
                switch (figure)
                {
                    case Figure.Cube:
                    {
                        double side = GetPositiveNumber("Введите грань куба = ");
                        double volume = GetCubeVolume(side);
                        Console.WriteLine($"Объем куба {volume}");
                        break;
                    }
                    case Figure.Ball:
                    {
                        double radius = GetPositiveNumber("Введите радиус = ");
                        double volume = GetBallVolume(radius);
                        Console.WriteLine($"Объем шара {volume}");
                        break;
                    }
                    case Figure.Cylinder:
                    {
                        double height = GetPositiveNumber("Введите высоту цилиндра = ");
                        double radius = GetPositiveNumber("Введите радиус = ");
                        double volume = GetCylinderVolume(height, radius);
                        Console.WriteLine($"Объем цилиндра {volume}");
                        break;
                    }
                    default:
                        Console.WriteLine("Нет такой фигуры");
                        break;
                }
            }
            while (Exit());
        }

        /// <summary>
        /// Получает объем цилиндра.
        /// </summary>
        /// <param name="height"> Высота цилиндра. </param>
        /// <param name="radius"> Радиус основания цилиндра. </param>
        /// <returns> Объем цилиндра.</returns>
        private static double GetCylinderVolume(double height, double radius)
        {
            return Math.PI * radius * radius * height;
        }

        /// <summary>
        /// Получает объем шара.
        /// </summary>
        /// <param name="radius"> Радиус шара.</param>
        /// <returns> Объем шара. </returns>
        private static double GetBallVolume(double radius)
        {
            return 4.0 / 3.0 * Math.PI * Math.Pow(radius, 3.0);
        }

        /// <summary>
        /// Получает объем куба.
        /// </summary>
        /// <param name="side"> Грань куба. </param>
        /// <returns> Объем куба. </returns>
        private static double GetCubeVolume(double side)
        {
            return Math.Pow(side, 3.0);
        }

        /// <summary>
        /// Получает положительное вещественное число.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Положительное вещественное число. </returns>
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

        /// <summary>
        /// Получает вещественное число.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Вещественно число. </returns>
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

        /// <summary>
        /// Получает название фигуры.
        /// </summary>
        /// <param name="message"> Сообщение пользователю. </param>
        /// <returns> Название фигуры. </returns>
        private static Figure GetFigure(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                Console.WriteLine($"Для выбора куба введите - {ToString(Figure.Cube)}");
                Console.WriteLine($"Для выбора шара введите - {ToString(Figure.Ball)}");
                Console.WriteLine($"Для выбора цилиндра введите - {ToString(Figure.Cylinder)}");
                if (Enum.TryParse(Console.ReadLine(), ignoreCase: true, out Figure figure))
                {
                    return figure;
                }

                Console.WriteLine("Введите корректную фигуру");
            }
        }

        /// <summary>
        /// Преобразует в строковое представление название фигуры.
        /// </summary>
        /// <param name="figure"> Фигура. </param>
        /// <returns> Строка в формате номер фигуры и ее название. </returns>
        private static string ToString(Figure figure)
        {
            return $"{figure:D} или {figure}";
        }

        /// <summary>
        /// Получает от пользователя информацию о намерении продолжать программу.
        /// </summary>
        /// <returns> <see cref="true"/>, если пользователь желает продолжить программу,
        /// иначе -- <see cref="false"/>. </returns>
        private static bool Exit()
        {
            Console.WriteLine("Продолжить? да/нет");
            string? input = Console.ReadLine();

            return string.Equals(input, "да", StringComparison.InvariantCultureIgnoreCase)
                || string.Equals(input, "yes", StringComparison.InvariantCultureIgnoreCase)
                || string.Equals(input, "д", StringComparison.InvariantCultureIgnoreCase)
                || string.Equals(input, "y", StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
