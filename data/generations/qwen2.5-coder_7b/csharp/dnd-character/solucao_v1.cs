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
        var dice = new Random().Next(1, 7);
        var rolls = new List<int> { dice, dice, dice, dice };
        rolls.Sort();
        rolls.RemoveAt(0);
        return rolls.Sum();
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