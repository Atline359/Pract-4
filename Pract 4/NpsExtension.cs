using System;
public static class NpcExtension
{
    public static double GetDistance(this Npc npc, double playerX, double playerY)
    {
        return Math.Sqrt((Math.Pow(npc.CurrentCoordinates.x, 2) - Math.Pow(playerX, 2)) 
                         + (Math.Pow(npc.CurrentCoordinates.y, 2) + Math.Pow(playerY, 2)));
    }
}