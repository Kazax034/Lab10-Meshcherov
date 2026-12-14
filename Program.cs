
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



int[] numbers = { 5, 10, 15, 20, 25 };

int sum = 0;

foreach (int number in numbers)
{
    Console.WriteLine(number);
    sum += number;
}

Console.WriteLine($"Сумма чисел: {sum}");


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
