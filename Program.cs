
string subject = "Программирование";

foreach (char letter in subject)
{
    Console.WriteLine(letter);
}

Console.WriteLine($"Количество букв: {subject.Length}");


int[] points = { 10, 20, 15 };

for (int i = 0; i < points.Length; i++)
{
    points[i] = points[i] + 5;
}

foreach (int point in points)
{
    Console.WriteLine(point);
}

string[] days =
{
    "Понедельник",
    "Вторник",
    "Среда",
    "Четверг",
    "Пятница",
    "Суббота",
    "Воскресенье"
};

foreach (string day in days)
{
    Console.WriteLine(day + "!");
}


int[] prices = { 250, 600, 750, 300, 1200, 450 };

int sum = 0;
int count = 0;

foreach (int price in prices)
{
    sum += price;

    if (price > 500)
    {
        count++;
    }
}

Console.WriteLine($"Общая сумма цен: {sum} рублей");
Console.WriteLine($"Товаров дороже 500 рублей: {count}");


int[] numbers = { 5, 10, 15, 20, 25 };

// Исправленный вариант через for
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = numbers[i] + 1;
}

// Вывод результата
foreach (int number in numbers)
{
    Console.WriteLine(number);
}
