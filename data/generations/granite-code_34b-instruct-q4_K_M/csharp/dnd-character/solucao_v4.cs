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
        var dice = new[] { 1, 2, 3, 4, 5, 6 };
        var rolls = new int[4];
        for (var i = 0; i < 4; i++) rolls[i] = dice[random.Next(0, 6)];
        Array.Sort(rolls);
        return rolls[3] + rolls[2] + rolls[1];
    }

    public static DndCharacter Generate()
    {
        var abilityScores = new[] { Ability(), Ability(), Ability(), Ability(), Ability(), Ability() };
        var strength = abilityScores[0];
        var dexterity = abilityScores[1];
        var constitution = abilityScores[2];
        var intelligence = abilityScores[3];
        var wisdom = abilityScores[4];
        var charisma = abilityScores[5];
        var hitpoints = 10 + Modifier(constitution);
        return new DndCharacter(strength, dexterity, constitution, intelligence, wisdom, charisma, hitpoints);
    }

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
}