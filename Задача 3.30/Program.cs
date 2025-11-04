
Console.Write("Введите трёхзначное число: ");
double y = Convert.ToDouble(Console.ReadLine());


double t;
t = (y / 100);
double z = Math.Round(t, 0) % 10;
double n;
n = y / 10;
double b = Math.Round(n, 0);

if (y > 99 & y < 1000)
{
    Console.WriteLine($"Десятки: {b}. Сотни: {z}.");
}
else
{
    Console.WriteLine($"Извините, вы не то ввели.");
}