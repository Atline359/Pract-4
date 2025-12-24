using System;
using System.Collections.Generic;
public abstract class Npc
{
    protected Npc(string name)
    {
        Name = name;
        Count++;
    }
    
    public Guid Id { get; protected set; } = Guid.NewGuid();
    
    public static int Count { get; set; }
    
    public string Name { get; protected set; }

    public double HealthPoints { get; protected set; } = 100.0;

    public (double x, double y) CurrentCoordinates { get; set; } = (0, 0);
    
    public static int AggressionArea(Npc npc, double playerX, double playerY)
    {
        var distance = npc.GetDistance(playerX, playerY);

        return distance switch
        {
            > 40 => 0,
            > 10 and <=40 => 1,
            < 10 and >=0 => 2,
            < 0.0 => throw new ArgumentOutOfRangeException("Дистанция не может быть отрицательная!"),
            _ => throw new ArgumentOutOfRangeException("Невозможно вычислить дистанцию!")
        };
    }



    
}

