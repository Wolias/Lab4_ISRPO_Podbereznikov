using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Добро пожаловать в программу!");
        Console.WriteLine("ФИО: Подберезников Владислав Геннадьевич");
        Console.WriteLine("Группа: ИСП-243");
        Console.WriteLine("Текущая дата и время: " + DateTime.Now);

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Меню:");
            Console.WriteLine("1 — Показать ФИО");
            Console.WriteLine("2 — Показать группу");
            Console.WriteLine("3 — Показать дату");
            Console.WriteLine("4 — Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("ФИО: Подберезников Иван Иванович");
                    break;
                case "2":
                    Console.WriteLine("Группа: ИСРПО-21");
                    break;
                case "3":
                    Console.WriteLine("Текущая дата и время: " + DateTime.Now);
                    break;
                case "4":
                    Console.WriteLine("Выход из программы. До свидания!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Повторите попытку.");
                    break;
            }
        }
    }
}