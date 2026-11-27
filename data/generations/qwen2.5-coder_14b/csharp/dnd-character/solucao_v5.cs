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
        int[] dice = new int[4];
        for (int i = 0; i < 4; i++)
        {
            dice[i] = random.Next(1, 7);
        }
        Array.Sort(dice);
        return dice[1] + dice[2] + dice[3];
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