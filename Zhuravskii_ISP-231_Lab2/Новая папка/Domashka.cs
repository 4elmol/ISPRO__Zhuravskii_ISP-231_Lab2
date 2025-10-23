namespace Zhuravskii_ISP_231_Lab2
{
    internal class Domashka
    {
        static void Main(string[] args)
        {
            //1 задание
            //Console.Write("Введите число: ");
            //int chislo = int.Parse(Console.ReadLine());
            //if (chislo % 2 == 0)
            //{
            //    Console.WriteLine($"Число {chislo} чётное");
            //}
            //else
            //{
            //    Console.WriteLine($"Число {chislo} нечётное");
            //}
            //Console.WriteLine();

            //2 задание
            //Console.Write("Введите пароль: ");
            //string password = Console.ReadLine();
            //Console.Write("Подтвердите пароль:: ");
            //string password1 = Console.ReadLine();
            //if (password == password1)
            //{
            //    Console.WriteLine("Пароль принят");
            //}
            //else
            //{
            //    Console.WriteLine("Пароль не принят");
            //}
            //Console.WriteLine();

            //3 задание
            //Console.Write("Введите четырёхзначное число: ");
            //int chislo1 = int.Parse(Console.ReadLine());
            //int a = (chislo1 % 10) + (chislo1 / 1000);
            //int b = ((chislo1 / 100) % 10) - ((chislo1 % 100) / 10);
            //if (a == b)
            //{
            //    Console.WriteLine("ДА");
            //}
            //else
            //{
            //    Console.WriteLine("НЕТ");
            //}
            //Console.WriteLine();

            //4 задание
            //Console.Write("Введите свой возраст: ");
            //int age = int.Parse(Console.ReadLine());
            //if (age >= 18)
            //{
            //    Console.WriteLine("Доступ разрешен");
            //}
            //else
            //{
            //    Console.WriteLine("Доступ запрещен");
            //}
            //Console.WriteLine();

            //5 задание
            //Console.Write("Введите первое число: ");
            //int chislo2 = int.Parse(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //int chislo3 = int.Parse(Console.ReadLine());
            //if (chislo2 < chislo3)
            //{
            //    Console.WriteLine($"Наименьшее число - {chislo2}");
            //}
            //else
            //{
            //    Console.WriteLine($"Наименьшее число - {chislo3}");
            //}
            //Console.WriteLine();

            //6 задание
            //Console.Write("Введите первое число: ");
            //double a = double.Parse(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //double b = double.Parse(Console.ReadLine());
            //Console.Write("Введите операция (+, -, *, /): ");
            //var c = Console.ReadLine();
            //double itog = 0;
            //int m = 1;
            //if (c == "+")
            //{
            //    itog = a + b;
            //    m--;
            //}
            //else if (c == "-")
            //{
            //    itog = a - b;
            //    m--;
            //}
            //else if (c == "*")
            //{
            //    itog = a * b;
            //    m--;
            //}
            //else if (c == "/")
            //{
            //    itog = a / b;
            //    m--;
            //}
            //if (m == 0)
            //{
            //    Console.WriteLine($"{a} {c} {b} = {itog}");
            //}
            //else
            //{
            //    Console.WriteLine("Нет такой операции");
            //}
            //Console.WriteLine();

            //7 задание
            //Console.Write("Введите номер дня недели: ");
            //int cow = int.Parse(Console.ReadLine());
            //switch (cow)
            //{
            //    case 1:
            //        Console.WriteLine("Понедельник");
            //        break;
            //    case 2:
            //        Console.WriteLine("Вторник");
            //        break;
            //    case 3:
            //        Console.WriteLine("Среда");
            //        break;
            //    case 4:
            //        Console.WriteLine("Четверг");
            //        break;
            //    case 5:
            //        Console.WriteLine("Пятница");
            //        break;
            //    case 6:
            //        Console.WriteLine("Суббота");
            //        break;
            //    case 7:
            //        Console.WriteLine("Воскресенье");
            //        break;
            //    default:
            //        Console.WriteLine("Нет дня недели под таким номером");
            //        break;
            //}
            //Console.WriteLine();

            //8 задание
            //Console.Write("Введите первое число: ");
            //double chislo = double.Parse(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //double chislo1 = double.Parse(Console.ReadLine());
            //Console.Write("Желаемая операция (+, -, *, /): ");
            //var wh = Console.ReadLine();
            //double rw = 0;
            //int a = 1;
            //switch (wh)
            //{
            //    case "+":
            //        rw = chislo + chislo1;
            //        a = 0;
            //        break;
            //    case "-":
            //        rw = chislo - chislo1;
            //        a = 0;
            //        break;
            //    case "*":
            //        rw = chislo * chislo1;
            //        a = 0;
            //        break;
            //    case "/":
            //        rw = chislo / chislo1;
            //        a = 0;
            //        break;
            //}
            //if (a == 0)
            //{
            //    Console.WriteLine($"{chislo} {wh} {chislo1} = {rw}");
            //}
            //else
            //{
            //    Console.WriteLine("Такой операции не существует");
            //}
            //Console.WriteLine();

            //9 задание
            //Console.Write("Введите уровень сложности (1 - легкий уровень, 2 - средний уровень, 3 - сложный уровень): ");
            //int lvl = int.Parse(Console.ReadLine());
            //switch (lvl)
            //{
            //    case 1:
            //        Console.WriteLine("Легкий уровень сложности");
            //        break;
            //    case 2:
            //        Console.WriteLine("Средний уровень сложности");
            //        break;
            //    case 3:
            //        Console.WriteLine("Сложный уровень сложности");
            //        break;
            //}
            //Console.WriteLine();

            //10 задание
            //namespace Program (объявление пространство имён)
            //{
            //  internal class Program (объявление внутреннего класса Program с модификатором internal)
            //  {
            //      static int health = 100; (объявление статической переменной "health" только в пределах класса, отвечающую за здоровье персонажа)
            //      static void Main(string[] args) (объявление статической функции Main)
            //      {
            //          Console.WriteLine($"Здоровье персонажа: {health}"); (вывод "Здоровье персонажа:" в консоль)
            //          TakeDamage(30); (вызывание функции TakeDamage для нанесения урона с параметром 30)
            //      }
            //      static void TakeDamage(int damage) (объявление статической функции TakeDamage)
            //      {
            //          health -= damage; (уменьшаем здоровье на размер урона)
            //          Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}."); (вывод в оконное приложение текста, который содержит информацию полученного урона и текущего здоровья персонажа)
            //      }
            //  }
            //}

            //11 задание
            //Console.WriteLine("Введите класс персонажа (воин, маг, разбойник, паладин, варвар, охотник, друид, жрец): ");
            //string personaz = Console.ReadLine().ToLower();
            //if ((personaz == "Воин") | (personaz == "Разбойник") | (personaz == "Паладин") | (personaz == "Варвар") | (personaz == "Друид"))
            //{
            //    Console.WriteLine("Ближний боец");
            //}
            //else if ((personaz == "Маг") | (personaz == "Охотник") | (personaz == "Жрец"))
            //{
            //    Console.WriteLine("Дальнобойщик");
            //}
            //else
            //{
            //    Console.WriteLine("Нет такого класса персонажа");
            //}
            //Console.WriteLine();

            //12 задание
            //Console.Write("Введите первое число: ");
            //int chisloo1 = int.Parse(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //int chisloo2 = int.Parse(Console.ReadLine());
            //Console.Write("Введите третье число: ");
            //int chisloo3 = int.Parse(Console.ReadLine());
            //int summa = (chisloo1 > 0 ? chisloo1 : 0) + (chisloo2 > 0 ? chisloo2 : 0) + (chisloo3 > 0 ? chisloo3 : 0);
            //Console.WriteLine($"Сумма положительных чисел - {summa}");
            //Console.WriteLine();
        }
    }
}
