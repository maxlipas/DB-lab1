//лабараторная работа #3
//Целочисленная арифметика
//Вариант 3.23
Console.Write("введите число: ");
int a = int.Parse(Console.ReadLine());
int b = a % 10;
Console.WriteLine($"{a / 10 + b * 100}");