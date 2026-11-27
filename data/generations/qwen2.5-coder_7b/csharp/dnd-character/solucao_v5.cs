using System.Security.Cryptography;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System;

public class DndCharacter
{
    public int Strength { get; }
    public int Dexterity { get; }
    public int Constitution { get; }
    public int Intelligence { get; }
    public int Wisdom { get; }
    public int Charisma { get; }
    public int Hitpoints { get; }

    public static int Modifier(int score)
    {
        return (score - 10) / 2;
    }

    public static int Ability()
    {
        Random random = new Random();
        int[] rolls = new int[4];
        for (int i = 0; i < 4; i++)
        {
            rolls[i] = random.Next(1, 7);
        }
        Array.Sort(rolls);
        return rolls[1] + rolls[2] + rolls[3];
    }

    public static DndCharacter Generate()
    {
        return new DndCharacter
        {
            Strength = Ability(),
            Dexterity = Ability(),
            Constitution = Ability(),
            Intelligence = Ability(),
            Wisdom = Ability(),
            Charisma = Ability(),
            Hitpoints = 10 + Modifier(Ability())
        };
    }
}