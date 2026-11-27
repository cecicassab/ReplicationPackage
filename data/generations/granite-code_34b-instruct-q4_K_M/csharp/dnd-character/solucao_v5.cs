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
        var random = new Random();
        var dice1 = random.Next(1, 7);
        var dice2 = random.Next(1, 7);
        var dice3 = random.Next(1, 7);
        var dice4 = random.Next(1, 7);
        var dice = new[] { dice1, dice2, dice3, dice4 };
        Array.Sort(dice);
        Array.Reverse(dice);
        return dice[0] + dice[1] + dice[2];
    }

    public static DndCharacter Generate()
    {
        var strength = Ability();
        var dexterity = Ability();
        var constitution = Ability();
        var intelligence = Ability();
        var wisdom = Ability();
        var charisma = Ability();
        var hitpoints = 10 + Modifier(constitution);
        return new DndCharacter(
            strength,
            dexterity,
            constitution,
            intelligence,
            wisdom,
            charisma,
            hitpoints);
    }

    private DndCharacter(
        int strength,
        int dexterity,
        int constitution,
        int intelligence,
        int wisdom,
        int charisma,
        int hitpoints)
    {
        Strength = strength;
        Dexterity = dexterity;
        Constitution = constitution;
        Intelligence = intelligence;
        Wisdom = wisdom;
        Charisma = charisma;
        Hitpoints = hitpoints;
    }
}