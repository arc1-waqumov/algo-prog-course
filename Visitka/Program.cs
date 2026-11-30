// Блок 1: личные данные
string myName = "Джабборов Абдусамад";
string groupName = "ИСП-254";
int courseNumber = 2;
bool isBudget = true;

// Блок 2: успеваемость
double grade1 = 5.0;
double grade2 = 4.0;
double grade3 = 5.0;
double averageGrade = (grade1 + grade2 + grade3) / 3.0; // средний балл по трём предметам

// Константа: стоимость одного семестра (условная)
const double SemesterCost = 150000.0;

// Красивый вывод
Console.WriteLine();
Console.WriteLine("======== ВИЗИТКА СТУДЕНТА ========");
Console.WriteLine($"Имя: {myName}");
Console.WriteLine($"Группа: {groupName}, курс: {courseNumber}");
Console.WriteLine($"Средний балл: {averageGrade:F2}");
Console.WriteLine($"Бюджетное обучение: {isBudget}");
Console.WriteLine($"Стоимость семестра: {SemesterCost:N0} руб.");
Console.WriteLine("=========");
Console.WriteLine();

// task 1
int scholarship = 4500;          // стипендия
int food = 2500;                 // еда
int transport = 800;             // проезд
int monthlyExpenses = food + transport;

int leftThisMonth = scholarship - monthlyExpenses;
const int MonthsInSemester = 4;
int leftForSemester = leftThisMonth * MonthsInSemester;

Console.WriteLine($"\nОстаток за месяц: {leftThisMonth} руб.");
Console.WriteLine($"За семестр ({MonthsInSemester} мес.): {leftForSemester} руб.");

// task 2
double celsius = 23.5;

const double F_FACTOR = 9.0 / 5.0;   // множитель для перевода в °F
const double F_ADD = 32.0;
const double K_OFFSET = 273.15;      // для перевода в K

double fahrenheit = celsius * F_FACTOR + F_ADD;
double kelvin = celsius + K_OFFSET;

Console.WriteLine($"{celsius}°C = {fahrenheit}°F = {kelvin}K");
// task 3
int totalMinutes = 500;
int minutesPerLesson = 45;

int fullLessons = totalMinutes / minutesPerLesson;   // 11
int remainder = totalMinutes % minutesPerLesson;     // 35

Console.WriteLine($"{totalMinutes} минут = {fullLessons} полных занятий + {remainder} минут.");
