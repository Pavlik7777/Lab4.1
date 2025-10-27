//Лабораторная работа №4
//Средний уровень. Вариант 18
//Одгомерные массивы
Console.WriteLine("Введите n:");
int n = int .Parse(Console.ReadLine());
double[] mas= new double[n];
Random r  = new Random();
for (int i = 0; i <mas.Length; i++)
{
    mas[i] = r.NextDouble();
    Console.Write($"{mas[i]:F2}");
}
Console.WriteLine();
int k = 0;
for (int i = 1; i < mas.Length - 1; i++)
    if (mas[i] > mas[i - 1] && mas[i] > mas[i + 1]) k++;
Console.WriteLine(k);