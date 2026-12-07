// task 1
// string subject = "Программирование";

// foreach (char letter in subject) {
//     Console.WriteLine(letter);
// }

// Console.WriteLine($"Количество букв: {subject.Length}");

//task 2
// int[] grades = { 4, 5, 3, 5, 4 };
// int sum = 0;

// foreach (int grade in grades) {
//     Console.WriteLine(grade);
//     sum += grade;
// }

// Console.WriteLine($"Сумма оценок: {sum}");
// Console.WriteLine($"Средний балл: {(double)sum / grades.Length}");

//task 3
// string[] students = { "Аня", "Ярослав", "Вика" };
// int count = 0;

// foreach (string student in students) {
//     Console.WriteLine(student);
//     count++;
// }

// Console.WriteLine($"Количество учеников: {count}");

//task 4
// int[] points = { 10, 20, 15 };

// for (int i = 0; i < points.Length; i++) {
//     points[i] = points[i] + 5;
// }

// foreach (int point in points) {
//     Console.WriteLine(point);
// }

//task 5
// string[] students = { "Аня", "Борис", "Вика" };
// int number = 1;

// foreach (string student in students) {
//     Console.WriteLine($"{number}. {student}");
//     number++;
// }

//task Б
// string[] days = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };

// foreach (string day in days) {
//     Console.WriteLine($"{day}!");
// }

//task B
// string word = "Программирование";
// int count = 0;

// foreach (char letter in word) {
//     if ("аеёиоуыэюяАЕЁИОУЫЭЮЯ".Contains(letter)) {
//         count++;
//     }
// }

// Console.WriteLine($"Количество гласных букв: {count}");

//Individual var 2
string[] participants = { "Анна", "Борис", "Вика", "Дмитрий", "Елена" };

int number = 1;

foreach (string participant in participants) {
    Console.WriteLine($"{number}. {participant}");
    number++;
}

//Individual var 10
string[] days =
{
    "понедельник",
    "суббота",
    "вторник",
    "воскресенье",
    "среда",
    "суббота",
    "четверг"
};

int weekends = 0;

foreach (string day in days) {
    if (day == "суббота" || day == "воскресенье") {
        weekends++;
    }
}

Console.WriteLine($"Количество выходных дней: {weekends}");