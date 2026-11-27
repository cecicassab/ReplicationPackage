public static class ZebraPuzzle
{
    public static Nationality DrinksWater()
    {
        var houses = new[] {
            new House { Color = Color.Blue, Nationality = Nationality.Englishman, Pet = Pet.Dog, Drink = Drink.Coffee, Smoke = Smoke.Parliaments },
            new House { Color = Color.Red, Nationality = Nationality.Spaniard, Pet = Pet.Fox, Drink = Drink.Tea, Smoke = Smoke.Chesterfields },
            new House { Color = Color.Green, Nationality = Nationality.Ukrainian, Pet = Pet.Horse, Drink = Drink.Milk, Smoke = Smoke.Kools },
            new House { Color = Color.Yellow, Nationality = Nationality.Japanese, Pet = Pet.Zebra, Drink = Drink.OrangeJuice, Smoke = Smoke.LuckyStrike },
            new House { Color = Color.Ivory, Nationality = Nationality.Norwegian, Pet = Pet.Snails, Drink = Drink.Water, Smoke = Smoke.OldGold }
        };

        var englishman = houses.Single(h => h.Nationality == Nationality.Englishman);
        var green = houses.Single(h => h.Color == Color.Green);
        var ivory = houses.Single(h => h.Color == Color.Ivory);
        var aunt = houses.Single(h => h.Nationality == Nationality.Ukrainian);
        var snail = houses.Single(h => h.Pet == Pet.Snails);
        var middle = houses.Single(h => h.Color == Color.Yellow);
        var norwegian = houses.Single(h => h.Nationality == Nationality.Norwegian);
        var nextToFox = houses.Single(h => h.Pet == Pet.Fox);
        var nextToHorse = houses.Single(h => h.Pet == Pet.Horse);
        var footballer = houses.Single(h => h.Drink == Drink.OrangeJuice);
        var chessPlayer = houses.Single(h => h.Smoke == Smoke.LuckyStrike);
        var nextToBlue = houses.Single(h => h.Color == Color.Blue);

        var nextToGreen = houses.Single(h => h.Color == Color.Green);
        var nextToMiddle = houses.Single(h => h.Color == Color.Yellow);

        var nextToNorwegian = houses.Single(h => h.Nationality == Nationality.Norwegian);
        var nextToEnglishman = houses.Single(h => h.Nationality == Nationality.Englishman);

        var nextToSpaniard = houses.Single(h => h.Nationality == Nationality.Spaniard);
        var nextToJapanese = houses.Single(h => h.Nationality == Nationality.Japanese);

        var nextToSnails = houses.Single(h => h.Pet == Pet.Snails);
        var nextToZebra = houses.Single(h => h.Pet == Pet.Zebra);

        var nextToTea = houses.Single(h => h.Drink == Drink.Tea);
        var nextToCoffee = houses.Single(h => h.Drink == Drink.Coffee);
        var nextToMilk = houses.Single(h => h.Drink == Drink.Milk);
        var nextToWater = houses.Single(h => h.Drink == Drink.Water);
        var nextToOrangeJuice = houses.Single(h => h.Drink == Drink.OrangeJuice);

        var nextToKools = houses.Single(h => h.Smoke == Smoke.Kools);
        var nextToChesterfields = houses.Single(h => h.Smoke == Smoke.Chesterfields);
        var nextToParliaments = houses.Single(h => h.Smoke == Smoke.Parliaments);
        var nextToOldGold = houses.Single(h => h.Smoke == Smoke.OldGold);
        var nextToLuckyStrike = houses.Single(h => h.Smoke == Smoke.LuckyStrike);

        return houses.Single(h => h.Drink == Drink.Water).Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = new[] {
            new House { Color = Color.Blue, Nationality = Nationality.Englishman, Pet = Pet.Dog, Drink = Drink.Coffee, Smoke = Smoke.Parliaments },
            new House { Color = Color.Red, Nationality = Nationality.Spaniard, Pet = Pet.Fox, Drink = Drink.Tea, Smoke = Smoke.Chesterfields },
            new House { Color = Color.Green, Nationality = Nationality.Ukrainian, Pet = Pet.Horse, Drink = Drink.Milk, Smoke = Smoke.Kools },
            new House { Color = Color.Yellow, Nationality = Nationality.Japanese, Pet = Pet.Zebra, Drink = Drink.OrangeJuice, Smoke = Smoke.LuckyStrike },
            new House { Color = Color.Ivory, Nationality = Nationality.Norwegian, Pet = Pet.Snails, Drink = Drink.Water, Smoke = Smoke.OldGold }
        };

        var englishman = houses.Single(h => h.Nationality == Nationality.Englishman);
        var green = houses.Single(h => h.Color == Color.Green);
        var ivory = houses.Single(h => h.Color == Color.Ivory);
        var aunt = houses.Single(h => h.Nationality == Nationality.Ukrainian);
        var snail = houses.Single(h => h.Pet == Pet.Snails);
        var middle = houses.Single(h => h.Color == Color.Yellow);
        var norwegian = houses.Single(h => h.Nationality == Nationality.Norwegian);
        var nextToFox = houses.Single(h => h.Pet == Pet.Fox);
        var nextToHorse = houses.Single(h => h.Pet == Pet.Horse);
        var footballer = houses.Single(h => h.Drink == Drink.OrangeJuice);
        var chessPlayer = houses.Single(h => h.Smoke == Smoke.LuckyStrike);
        var nextToBlue = houses.Single(h => h.Color == Color.Blue);

        var nextToGreen = houses.Single(h => h.Color == Color.Green);
        var nextToMiddle = houses.Single(h => h.Color == Color.Yellow);

        var nextToNorwegian = houses.Single(h => h.Nationality == Nationality.Norwegian);
        var nextToEnglishman = houses.Single(h => h.Nationality == Nationality.Englishman);

        var nextToSpaniard = houses.Single(h => h.Nationality == Nationality.Spaniard);
        var nextToJapanese = houses.Single(h => h.Nationality == Nationality.Japanese);

        var nextToSnails = houses.Single(h => h.Pet == Pet.Snails);
        var nextToZebra = houses.Single(h => h.Pet == Pet.Zebra);

        var nextToTea = houses.Single(h => h.Drink == Drink.Tea);
        var nextToCoffee = houses.Single(h => h.Drink == Drink.Coffee);
        var nextToMilk = houses.Single(h => h.Drink == Drink.Milk);
        var nextToWater = houses.Single(h => h.Drink == Drink.Water);
        var nextToOrangeJuice = houses.Single(h => h.Drink == Drink.OrangeJuice);

        var nextToKools = houses.Single(h => h.Smoke == Smoke.Kools);
        var nextToChesterfields = houses.Single(h => h.Smoke == Smoke.Chesterfields);
        var nextToParliaments = houses.Single(h => h.Smoke == Smoke.Parliaments);
        var nextToOldGold = houses.Single(h => h.Smoke == Smoke.OldGold);
        var nextToLuckyStrike = houses.Single(h => h.Smoke == Smoke.LuckyStrike);

        return houses.Single(h => h.Pet == Pet.Zebra).Nationality;
    }
}