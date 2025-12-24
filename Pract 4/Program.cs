using System;
using System.Collections.Generic;

internal class Program
{
    public static void Main(string[] args)
    {
        // Создали обобщенную коллекцию
        var npcList = new List<Npc>();
        // Наполнили коллекцию объектами
        for (var i = 0; i < 10; i++)
        {
            npcList.Add(new Bull("Бык красногорья"));
        }
        Console.WriteLine($"Количество NPC: {Npc.Count}");
        // Выведем в консоль результат статического метода
        Console.WriteLine($"Уровень агрессии: {Npc.AggressionArea(npcList[1], 10, 12)}");

    } 
}
