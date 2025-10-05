//лабараторная работа #1
//Арифметические выражения
//Вариант 10.Высокий уровень
Console.Write("введите x: ");
double x = double.Parse(Console.ReadLine());
Console.Write("введите y :");
double y = double.Parse(Console.ReadLine());
Console.WriteLine($"U={(Math.Pow(Math.E, (Math.Pow(x, 3))) + Math.Pow(Math.Cos(x - 4), 2)) / (Math.Atan(x) + (5.2) * y)}");