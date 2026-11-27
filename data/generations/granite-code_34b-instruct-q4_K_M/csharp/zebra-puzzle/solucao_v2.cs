public static class ZebraPuzzle
{
    public static Nationality DrinksWater()
    {
        var houses = new[]
        {
            new House { Color = Color.Blue, Nationality = Nationality.Englishman, Pet = Pet.Dog, Drink = Drink.Coffee, Smoke = Smoke.Parliaments },
            new House { Color = Color.Red, Nationality = Nationality.Spaniard, Pet = Pet.Fox, Drink = Drink.Tea, Smoke = Smoke.OldGold },
            new House { Color = Color.Green, Nationality = Nationality.Ukrainian, Pet = Pet.Horse, Drink = Drink.Milk, Smoke = Smoke.Kools },
            new House { Color = Color.Yellow, Nationality = Nationality.Japanese, Pet = Pet.Zebra, Drink = Drink.OrangeJuice, Smoke = Smoke.Chesterfields },
            new House { Color = Color.Ivory, Nationality = Nationality.Norwegian, Pet = Pet.Snails, Drink = Drink.Water, Smoke = Smoke.LuckyStrike }
        };

        var houseWithWater = houses.Single(h => h.Drink == Drink.Water);
        return houseWithWater.Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = new[]
        {
            new House { Color = Color.Blue, Nationality = Nationality.Englishman, Pet = Pet.Dog, Drink = Drink.Coffee, Smoke = Smoke.Parliaments },
            new House { Color = Color.Red, Nationality = Nationality.Spaniard, Pet = Pet.Fox, Drink = Drink.Tea, Smoke = Smoke.OldGold },
            new House { Color = Color.Green, Nationality = Nationality.Ukrainian, Pet = Pet.Horse, Drink = Drink.Milk, Smoke = Smoke.Kools },
            new House { Color = Color.Yellow, Nationality = Nationality.Japanese, Pet = Pet.Zebra, Drink = Drink.OrangeJuice, Smoke = Smoke.Chesterfields },
            new House { Color = Color.Ivory, Nationality = Nationality.Norwegian, Pet = Pet.Snails, Drink = Drink.Water, Smoke = Smoke.LuckyStrike }
        };

        var houseWithZebra = houses.Single(h => h.Pet == Pet.Zebra);
        return houseWithZebra.Nationality;
    }
}

public class House
{
    public Color Color { get; set; }
    public Nationality Nationality { get; set; }
    public Pet Pet { get; set; }
    public Drink Drink { get; set; }
    public Smoke Smoke { get; set; }
}