//лабараторная работа #2
//Программирование линейных алгоритмов
//Вариант 10.Высокий уровень
Console.WriteLine("Введите координаты точки M(x0, y0, z0):");
Console.Write("x0 = ");
double x0 = double.Parse(Console.ReadLine());
Console.Write("y0 = ");
double y0 = double.Parse(Console.ReadLine());
Console.Write("z0 = ");
double z0 = double.Parse(Console.ReadLine());
double a1 = 4, b1 = -2, c1 = -5, d1 = -5;
double a2 = 2, b2 = -1, c2 = 3, d2 = 1;
double num1 = Math.Abs(a1 * x0 + b1 * y0 + c1 * z0 + d1);
double xaz = Math.Sqrt(a1 * a1 + b1 * b1 + c1 * c1);
double dist1 = num1 / xaz;
double num2 = Math.Abs(a2 * x0 + b2 * y0 + c2 * z0 + d2);
double xaz1 = Math.Sqrt(a2 * a2 + b2 * b2 + c2 * c2);
double dist2 = num2 / xaz1;
Console.WriteLine($"Расстояние от точки M({x0}, {y0}, {z0}) до плоскости 4x - 2y - 5z - 5 = 0: {dist1:F4}");
Console.WriteLine($"Расстояние от точки M({x0}, {y0}, {z0}) до плоскости 2x - y + 3z + 1 = 0: {dist2:F4}");