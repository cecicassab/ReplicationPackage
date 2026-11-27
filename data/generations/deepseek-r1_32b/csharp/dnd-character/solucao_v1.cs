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

    public DndCharacter(int strength, int dexterity, int constitution, int intelligence, int wisdom, int charisma, int hitpoints)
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
        return (int)Math.Floor((double)(score - 10) / 2);
    }

    public static int Ability()
    {
        Random random = new Random();
        int[] dice = new int[4];
        for (int i = 0; i < 4; i++)
        {
            dice[i] = random.Next(1, 7); // 1 to 6 inclusive
        }
        Array.Sort(dice);
        int sum = dice[1] + dice[2] + dice[3];
        return sum;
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