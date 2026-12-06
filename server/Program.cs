using System;

class Program
{
    static void Main()
    {
        
        Console.WriteLine("Добро пожаловать в программу!");
        Console.WriteLine("ФИО: Подберезников Владислав Геннадьевич");
        Console.WriteLine("Группа: ИСП-243"); 
        Console.WriteLine("Текущая дата и время: " + DateTime.Now);

        Console.WriteLine();
        Console.WriteLine("Меню:");
        Console.WriteLine("1 — Показать ФИО");
        Console.WriteLine("2 — Показать группу");
        Console.WriteLine("3 — Показать дату");
        Console.WriteLine("4 — Выход");
    }
}