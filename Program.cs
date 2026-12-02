using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        Console.Write("Введите имя героя: ");
        string name = Console.ReadLine();

        int strength = random.Next(1, 11);
        int agility = random.Next(1, 11);
        int intellect = random.Next(1, 11);
        int health = random.Next(1, 11);

        while (strength + agility + intellect + health < 20)
        {
            int pick = random.Next(4);
            if (pick == 0)
            {
                strength = strength + 3;
            }
            else if (pick == 1)
            {
                agility = agility + 3;
            }
            else if (pick == 2)
            {
                intellect = intellect + 3;
            }
            else
            {
                health = health + 3;
            }
        }

        int type;
        if (strength > 7)
        {
            type = 1;
        }
        else if (intellect > 7)
        {
            type = 2;
        }
        else if (agility > 7)
        {
            type = 3;
        }
        else
        {
            type = 4;
        }

        string heroClass;
        switch (type)
        {
            case 1:
                heroClass = "Воин";
                break;
            case 2:
                heroClass = "Маг";
                break;
            case 3:
                heroClass = "Разбойник";
                break;
            default:
                heroClass = "Бродяга";
                break;
        }

        Console.WriteLine("=============================");
        Console.WriteLine("   Имя:       " + name);
        Console.WriteLine("   Класс:     " + heroClass);
        Console.WriteLine("-----------------------------");
        Console.WriteLine("   Сила:      " + strength);
        Console.WriteLine("   Ловкость:  " + agility);
        Console.WriteLine("   Интеллект: " + intellect);
        Console.WriteLine("   Здоровье:  " + health);
        Console.WriteLine("=============================");
    }
}
