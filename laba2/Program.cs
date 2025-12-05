//static void Main(string[] args)
//{
//    Console.WriteLine("Hello, World!");
//}

//double a = 10;
//double b = 3;
//double c = a / b;
//Console.WriteLine($"Переменная с = {c}");
//double x = 10 / 3;
//Console.WriteLine($"Переменная x = {x}");


//int x1 = 4;
//int y1 = ++x1;
//Console.WriteLine($"x1 = {x1}, y1 = {y1}");

//int x2 = 4;
//int y2 = x2++;
//Console.WriteLine($"x2 = {x2}, y2 = {y2}");

//int x = 1;
//Console.WriteLine(x++ + ++x);


//double a = 0.1;
//double b = 0.2;
//double c = a + b;
//double d = 0.3;
//Console.WriteLine(c == d);

//decimal x = 0.1m;
//decimal y = 0.2m;
//decimal z = x + y;
//decimal e = 0.3m;
//Console.WriteLine(z == e);


//int a = 25;
//int b = 17;
//Console.WriteLine(a == b);

//int a = 45;
//int b = 13;
//Console.WriteLine(a != b);
//Console.WriteLine(a != 45);


//int a = 45;
//int b = 13;
//Console.WriteLine(a < b);

//int a = 45;
//int b = 13;
//Console.WriteLine(a > b);

//int a = 45;
//int b = 13;
//Console.WriteLine(a <= b);

//int a = 45;
//int b = 13;
//Console.WriteLine(a >= b);

//bool x1 = (5 > 6) | (4 < 6);
//bool x2 = (5 > 6) | (4 > 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);

//bool x1 = (5 > 6) & (4 < 6);
//bool x2 = (5 < 6) & (4 < 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);

//bool x1 = (5 > 6) || (4 < 6);
//bool x2 = (5 > 6) || (4 > 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);

//bool x1 = (5 > 6) && (4 < 6);
//bool x2 = (5 < 6) && (4 < 6);
//Console.WriteLine(x1);
//Console.WriteLine(x2);

//bool a = true;
//bool b = !a;
//Console.WriteLine(b);

//bool x1 = (5 > 6) ^ (4 < 6);
//bool x2 = (50 > 6) ^ (4 / 2 < 3);
//Console.WriteLine(x1);
//Console.WriteLine(x2);


//int a = 10;
//byte b = (byte)(a + 30);
//byte a = 4;
//ushort b = a;
//ushort a = 4;
//byte b = (byte)a;
//sbyte a = 4;
//short b = a;
//sbyte a = -4;
//short b = a;


//int a = 250;
//int b = 10;
//byte c = (byte)(a + b);


//double number = 1234.56789;
//Console.WriteLine("{0:F2", number);
//Console.WriteLine("{0:C}", number);
//Console.WriteLine("{0:P", 0.1234);

//static void Main(string[] args)
//{
//    int x;
//}

//Console.WriteLine("Введите целое число: ");
//string? input = Console.ReadLine();
//int number = Convert.ToInt32(input);

//if (number > 0)
//{
//    Console.WriteLine("Число положительное.");
//}
//else if (number < 0)
//{
//    Console.WriteLine("Число отрицательное");
//}
//else
//{
//    Console.WriteLine("Это ноль");
//}

//int x = 3;
//int y = 2;

//int z = x < y ? (x + y) : (x - y);
//Console.WriteLine(z);


//string game = "Dota 2";

//switch (game)
//{
//    case "Dota 2":
//        Console.WriteLine("Ваша игра - Dota 2");
//        break;
//    case "CS":
//        Console.WriteLine("Ваша игра - Counter-Strike");
//        break;
//    case "Minecraft":
//        Console.WriteLine("Ваша игра - Minecraft");
//        break;
//    default:
//        Console.WriteLine("Игра не найдена");
//        break;
//}

//string game = "Minecraft";

//switch (game) {
//    case "Dota 2":
//        Console.WriteLine("Ваша игра - Dota 2");
//        break;
//    case "CS";
//        Console.WriteLine("Ваша игра - Conter-Strike");
//        break;
//    case "Minecraft":
//        Console.WriteLine("Ваша игра - Minecraft");
//        goto case "Dota 2";
//    default:
//        Console.WriteLine("Игра не найдена");
//        break;
//}

//string game = Console.ReadLine().ToLower();

//Console.WriteLine(game switch
//{
//    "dota 2" => "Ваша игра - Dota 2",
//    "cs" => "Ваша игра - conster-strike",
//    "minecraft" => "Ваша игра - minecraft",
//    _ => "Игра не найдена"
//});

//Самостоятельные задания

//задание 1
//Console.WriteLine("Введите число: ");
//string? input = Console.ReadLine();
//int number = Convert.ToInt32(input);
//if (number % 2 == 0)
//{
//    Console.WriteLine($"число {number} четное");
//}

//else

//{
//    Console.WriteLine($"число {number} нечетное");
//}

////задание 2
//Console.WriteLine("Введите пароль: ");
//string password = Console.ReadLine();
//Console.WriteLine("Подтвердите пароль: ");
//string password2 = Console.ReadLine();
//if (password == password2)
//{
//    Console.WriteLine("Пароль принят");
//}
//else
//{
//    Console.WriteLine("Пароль не принят");
//}

//задание 3
//Console.WriteLine("Введите четырехзначное число: ");
//int number = Convert.ToInt32(Console.ReadLine());
//int first = number / 1000;
//int second = number / 100 % 10;
//int third = number / 10 % 10;
//int fourth = number % 10;
//if (first + fourth == second - third)
//{
//    Console.WriteLine("ДА");
//}
//else
//{
//    Console.WriteLine("НЕТ");
//}

//задание 4
//Console.WriteLine("Введите возраст: ");
//int age = Convert.ToInt32(Console.ReadLine());
//if (age >= 18)
//{
//    Console.WriteLine("Доступ разрешен");
//}
//else
//{
//    Console.WriteLine("Доступ запрещен");
//}

//задание 5 
//Console.WriteLine("Введите первое число: ");
//int a = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("Введите второе число: ");
//int b = Convert.ToInt32(Console.ReadLine());
//if (a < b)
//{
//    Console.WriteLine(a);
//}
//else
//{
//    Console.WriteLine(b);
//}

//задание 6
//Console.Write("Введите первое число: ");
//double a = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите второе число: ");
//double b = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите операцию (+, -, *, /): ");
//string o = Console.ReadLine();
//double result = 0;
//if (o == "+")
//    result = a + b;
//else if (o == "-")
//    result = a - b;
//else if (o == "*")
//    result = a * b;
//else if (o == "/")
//    result = a / b;
//Console.WriteLine($"{a} {o} {b} = {result}");

//задание 7
//Console.Write("Введите номер дня недели (1-7): ");
//int day = Convert.ToInt32(Console.ReadLine());
//switch (day)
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
//}

//задание 8
//Console.Write("Введите первое число: ");
//double a = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите второе число: ");
//double b = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите операцию (+, -, *, /): ");
//string operation = Console.ReadLine();
//double result = 0;
//switch (operation)
//{
//    case "+":
//        result = a + b;
//        break;
//    case "-":
//        result = a - b;
//        break;
//    case "*":
//        result = a * b;
//        break;
//    case "/":
//        if (b != 0)
//        {
//            result = a / b;
//        }
//        break;
//}
//Console.WriteLine($"{a} {operation} {b} = {result}");

//задание 9
//Console.WriteLine("Выберите уровень сложности:");
//Console.WriteLine("1 - Легкий");
//Console.WriteLine("2 - Средний");
//Console.WriteLine("3 - Сложный");
//Console.Write("Введите число от 1 до 3: ");
//int level = Convert.ToInt32(Console.ReadLine());
//switch (level)
//{
//    case 1:
//        Console.WriteLine("Выбран легкий уровень");
//        break;
//    case 2:
//        Console.WriteLine("Выбран средний уровень");
//        break;
//    case 3:
//        Console.WriteLine("Выбран сложный уровень");
//        break;
//}

//задание 10
//namespace Program
//{
//    internal class Program //Создаем главный класс
//    {
//        static int health = 100; //Задаем здоровье персонажа
//        static void Main(string[] args)//старт программы
//        {
//            Console.WriteLine($"Здоровье персонажа: {health}");//выводит на экран здоровье персонажа
//            TakeDamage(30);//вызываем команду с числом 30
//        }
//        static void TakeDamage(int damage)//создаем метод
//        {
//            health -= damage;//отнимаем урон от здоровья
//            Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}.");//выводим урон и текущее здоровье
//        }
//    }
//}

//адание 11
//Console.Write("Введите класс персонажа(воин, маг, разбойник, паладин, варвар, охотник, друид, жрец): ");
//string characterClass = Console.ReadLine().ToLower();
//switch (characterClass)
//{
//    case "воин":
//    case "паладин":
//    case "варвар":
//    case "разбойник":
//        Console.WriteLine("Ближний боец");
//        break;
//    case "маг":
//    case "охотник":
//    case "жрец":
//        Console.WriteLine("Дальнобойщик");
//        break;
//    case "друид":
//        Console.WriteLine("Универсальный боец (и ближний, и дальний)");
//        break;
//}

//задние 12
//int sum = 0;
//Console.Write("первое число: ");
//int a = Convert.ToInt32(Console.ReadLine());
//if (a > 0) sum += a;
//Console.Write("второе число: ");
//int b = Convert.ToInt32(Console.ReadLine());
//if (b > 0) sum += b;
//Console.Write("третье число: ");
//int c = Convert.ToInt32(Console.ReadLine());
//if (c > 0) sum += c;
//Console.WriteLine($"Сумма положительных чисел: {sum}");

//задание 13
//Console.WriteLine("Добро пожаловать в Темный Лабиринт!");
//Console.WriteLine("Вы стоите перед первой дверью. Выберите путь:");
//Console.WriteLine("A - Войти в комнату с огромным драконом");
//Console.WriteLine("B - Пойти по темному коридору");
//Console.Write("Ваш выбор (A/B): ");
//string choice = Console.ReadLine();
//if (choice == "A")
//{
//    DragonRoom();
//}
//else if (choice == "B")
//{
//    MisticRoom();
//}
//static void DragonRoom()
//{
//    Console.WriteLine("\nВы входите в комнату с огромным драконом!");
//    Console.WriteLine("Дракон загадывает вам загадку: \"Кто не дышит, но живет; хоть не нужно — много пьет; и в жизни, и в смерти тело как лед.\"");
//    Console.Write("Ваш ответ: ");
//    string answer = Console.ReadLine();
//    if (answer == "рыба")
//    {
//        Console.WriteLine("Дракон: \"Правильно! Ты достоин пройти дальше.\"");
//        Console.WriteLine("Поздравляю вы справились! Дракон открывает вам проход дальше!");
//        MisticRoom();
//    }
//    else
//    {
//        Console.WriteLine("Дракон: \"Неправильно глупец! Ты станешь моим ужином!\"");
//        Console.WriteLine("Вас съели... Конец игры.");
//    }
//}
//static void MisticRoom()
//{
//    Console.WriteLine("\nВы проходите в комнату с двумя дверями.");
//    Console.Write("В какую дверь вы зайдете (1/2): ");
//    string door = Console.ReadLine();
//    if (door == "1")
//    {
//        Console.WriteLine("Поздравляю! Вы нашли сокровища Dungeon Master'a!");
//        Console.WriteLine("Вы победили!");
//    }
//    else if (door == "2")
//    {
//        Console.WriteLine("О нет! Вы попали в ловушку с ядовитыми шипами...");
//        Console.WriteLine("Конец игры :(");
//    }
//}