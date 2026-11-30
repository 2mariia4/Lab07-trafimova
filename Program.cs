// // Задание 1.1
// using System.Diagnostics.CodeAnalysis;

// string[] days = {"Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс"};
// for (var i = 0; i < days.Length; i++)
// {
//     Console.WriteLine($"{i}: {days[days.Length - 1 - i]}");
// }

// // Задание 1.2
// double[] temps = {5.5, -3.2, 0.0, 8.1, -7.4, 2.6, 11.3};
// foreach (var t in temps)
// {
//     Console.Write(t);
// }

// // Задание 2
// int[] prices = {120, 45, 300, 80, 15, 210};
// int s = 0;
// int o100 = 0;
// foreach (var p in prices)
// {
//     if (p > 100) o100++;
//     s += p;
// }
// var average = (double) s / prices.Length;
// Console.WriteLine($"Сумма: {s}");
// Console.WriteLine($"Средняя цена: {average}");
// Console.WriteLine($"Дороже 100: {o100}");

// // Задание 3
// int[] prices = {120, 45, 300, 80, 15, 210};
// int min = 0;
// int max = 0;

// for (var i = 0; i < prices.Length; i++)
// {
//     if (prices[min] > prices[i])
//     {
//         min = i;
//     }
//     if (prices [max] < prices[i])
//     {
//         max = i;
//     }
// }
// Console.WriteLine($"Минимальная цена: {prices[min]}");
// Console.WriteLine($"Индекс максимальной цены: {max}");

// // Задание 4
// int[] balance = {100, -50, 20, -5, 0, 75};
// for (var i = 0; i < balance.Length; i++)
// {
//     if (balance[i] < 0)
//     {
//         balance[i] = 0;
//     }
//     Console.WriteLine(balance[i]);
// }

// // Задание 5
// int[] m = new int[5];
// for (var i = 0; i < m.Length; i++)
// {
//     m[i] = int.Parse(Console.ReadLine());
// }
// var a = 0;
// for (var i = m.Length - 1; i > 0; i--)
// {
//     if (m[i] % 2 == 0) a++;
//     Console.WriteLine(m[i]);
// }
// Console.WriteLine($"Чётных: {a}");

// // Задание 6
// string[] names = {"Анна", "Игорь", "Мария", "Олег", "Ольга"};
// var id = -1;
// var name = Console.ReadLine();
// for (var i = 0; i < names.Length; i++)
// {
//     if (name == names[i]) id = i;
// }
// if (id == -1)
// {
//     Console.WriteLine("Не найдено");
// } else
// {
//     Console.WriteLine($"Найдено: {names[id]} (позиция {id})");
// }

// Итоговая задача
int[] grades = {2, 2, 3, 4, 5};
var c2 = 0;
var c5 = 0;
var s = 0;
var min = 0;
var max = 0;
for (var i = 0; i < grades.Length; i++)
{
    Console.WriteLine(grades[i]);
    s += grades[i];
    if (grades[min] > grades[i]) min = i;
    if (grades[max] < grades[i]) max = i;
    if (grades[i] == 2)
    {
        c2++;
    } else if(grades[i] == 5)
    {
        c5++;
    }
}
var avg = (double) s / grades.Length;
Console.WriteLine($"Средняя оценка: {avg}");
Console.WriteLine($"Максимальная оценка: {grades[max]}");
Console.WriteLine($"Минимальная оценка: {grades[min]}");
Console.WriteLine($"Двоек: {c2}");
Console.WriteLine($"Пятёрок: {c5}");

if (avg >= 4.5) {
    Console.WriteLine("Отличник");
} else if (avg >= 3.5)
{
    Console.WriteLine("Хорошист");
} else
{
    Console.WriteLine("Есть над чем поработать");
}