using System.Diagnostics;

Console.WriteLine("Hello, World!");
Random random = new Random();

while (true)
{
    int myRandomHP = 0;
    int myRandomDamage = 0;
    int myRandomMagia = 0;
    int myRandomEnergy = 0;

    string[] type = { "Воин", "Маг", "Лучник" };

    string[] namesWarrios = { "Чкрный рыцарь", "Берсерк", "Громила", "Корманик" };
    string[] namesMagician = { "Чернокнижник", "Болотный друид", "Фокусник", "Шаман" };
    string[] namesRogue = { "Гоблин лучник", "Убийца", "Вор", "Шут" };

    Console.WriteLine("Выберите какой тип врга хотите создать 1 - Воин, 2 - Лучник, 3 - Маг");

    string CheckForSitch = Console.ReadLine();
    switch (CheckForSitch)
    {
        case "1":
            {
                string selectedName = namesWarrios[random.Next(namesWarrios.Length)];
                myRandomHP = random.Next(30, 51) * 10;
                myRandomDamage = random.Next(10, 16) * 10;
                myRandomEnergy = random.Next(10, 21) * 10;
                Console.WriteLine($"Имя: {selectedName} HP: {myRandomHP} Атака: {myRandomDamage} Энергия: {myRandomEnergy} ");
                break;
            }
        case "2":
            {
                string selectedName = namesRogue[random.Next(namesRogue.Length)];
                myRandomHP = random.Next(10, 31) * 10;
                myRandomDamage = random.Next(30, 41) * 10;
                myRandomEnergy = random.Next(10, 16) * 10;
                Console.WriteLine($"Имя: {selectedName} HP: {myRandomHP} Атака: {myRandomDamage} Энергия: {myRandomEnergy}");
                break;
            }
        case "3":
            {
                string selectedName = namesMagician[random.Next(namesMagician.Length)];
                myRandomHP = random.Next(5, 11) * 10;
                myRandomDamage = random.Next(40, 61) * 10;
                myRandomMagia = random.Next(10, 21) * 10;
                Console.WriteLine($"Имя: {selectedName} HP: {myRandomHP} Атака: {myRandomDamage} Энергия: {myRandomMagia}");
                break;
            }
        default:
            Console.WriteLine("Не вверный вод"); break;
    }
}
/*
while(true)
{
    int number1, number2;

    Console.Write("Введите первое чилос");

    while (!int.TryParse(Console.ReadLine(), out number1))
    {
        Console.WriteLine("Ошибкочка. Введите первое число: ");
    }
    Console.Write("Введите второе чилос");

    while (!int.TryParse(Console.ReadLine(), out number2))
    {
        Console.WriteLine("Ошибкочка. Введите второе число: ");
    }

    Console.Write("Вибирите действие 1 = +, 2 = -, 3 = *, 4 = /");
    
    string CheckForSitch = Console.ReadLine();
    switch (CheckForSitch)
    {
        case "1": 
            {
                Console.WriteLine($"Ответ = {number1 / number2}"); break;
            }
        case "2":
            {
                Console.WriteLine($"Ответ = {number1 - number2}"); break;
            }
        case "3":
            {
                Console.WriteLine($"Ответ = {number1 * number2}"); break;
            }
        case "4":

            if (number2 == 0)
            {
                Console.WriteLine("На ноль делить нельзя ");
            }
            else
            {
                Console.WriteLine($"Ответ = {number1 / number2}"); 
            }
            break;

        default:
            Console.WriteLine("Не вверный вод"); break;

    }
    Console.WriteLine();
} */
