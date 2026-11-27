using System;

public class DndCharacter
{
    private static readonly Random random = new Random();

    public int Strength { get; }
    public int Dexterity { get; }
    public int Constitution { get; }
    public int Intelligence { get; }
    public int Wisdom { get; }
    public int Charisma { get; }
    public int Hitpoints { get; }

    private DndCharacter(int strength, int dexterity, int constitution, int intelligence, int wisdom, int charisma, int hitpoints)
    {
        Strength = strength;
        Dexterity = dexterity;
        Constitution = constitution;
        Intelligence = intelligence;
        Wisdom = wisdom;
        Charisma = charisma;
        Hitpoints = hitpoints;
    }

    public static int Modifier(int score)
    {
        return (int)Math.Floor((score - 10) / 2.0);
    }

    public static int Ability()
    {
        int[] rolls = new int[4];
        for (int i = 0; i < 4; i++)
        {
            rolls[i] = random.Next(1, 7);
        }
        int sum = 0;
        int min = 7;
        foreach (int roll in rolls)
        {
            sum += roll;
            if (roll < min)
            {
                min = roll;
            }
        }
        return sum - min;
    }

    public static DndCharacter Generate()
    {
        int strength = Ability();
        int dexterity = Ability();
        int constitution = Ability();
        int intelligence = Ability();
        int wisdom = Ability();
        int charisma = Ability();
        int hitpoints = 10 + Modifier(constitution);
        return new DndCharacter(strength, dexterity, constitution, intelligence, wisdom, charisma, hitpoints);
    }
}