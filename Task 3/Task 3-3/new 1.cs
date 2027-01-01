for(int i = start; i < finish; ++i)
{
	...
}
 i = 0;
i++ - инкремент => i = i + 1; => 
		j = i++; => j = i; i = i + 1;
		Напечатаем j = 0, i = 1;
		
++i - инкремент => i = i + 1; => 
		j = ++i; => i = i + 1; j = i;
		Напечатаем j = 1, i = 1;

--i
i--

a = a + x;
a += x;
(number % 3) == 0 - делится на 3 без остатка
(number % 5) != 0 - Не делится на 5
var - 

//var - int
var n = GetNumber("Введите конечное число");
var count = 0;
var sum = 0;
for(var i = 1; i <= n; ++i)
{
	if IsDivide(i)
	{
		++count;
		sum += i;
	}
}
Console.WriteLine($"Количество чисел {count}");

///<summary> Проверяет делится ли на 3 без остатка и не делится на 5. </summary>
///<param name="number"> Число. </param>
///<returns> <see langword="true"/>, если выполняется условие, иначе <see langword="false"/>.</returns>
private static bool IsDivide(int number)
{
	return (number % 3) == 0 && (number % 5) != 0;
}

private static int GetNumber(string message = "")
{
	while (true)
	{
		Console.Write(message);
		if (int.TryParse(Console.ReadLine(), out var number))
		{
			return number;
		}

		Console.WriteLine("Введено не число, попробуйте еще раз.");
	}
}