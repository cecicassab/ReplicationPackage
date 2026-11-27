public static class ZebraPuzzle
{
    public static Nationality DrinksWater()
    {
        var houses = new List<House>
        {
            new House(Color.Blue, Nationality.Englishman, Pet.Dog, Drink.Coffee, Smoke.Parliaments),
            new House(Color.Red, Nationality.Spaniard, Pet.Fox, Drink.Tea, Smoke.Chesterfields),
            new House(Color.Green, Nationality.Ukrainian, Pet.Horse, Drink.Milk, Smoke.Kools),
            new House(Color.Yellow, Nationality.Japanese, Pet.Zebra, Drink.OrangeJuice, Smoke.LuckyStrike),
            new House(Color.Ivory, Nationality.Norwegian, Pet.Snails, Drink.Water, Smoke.OldGold)
        };

        var first = houses.First();
        var houseWithFox = houses.First(h => h.Pet == Pet.Fox);
        var houseWithHorse = houses.First(h => h.Pet == Pet.Horse);
        var houseWithSnails = houses.First(h => h.Pet == Pet.Snails);
        var houseWithZebra = houses.First(h => h.Pet == Pet.Zebra);

        var houseWithCoffee = houses.First(h => h.Drink == Drink.Coffee);
        var houseWithMilk = houses.First(h => h.Drink == Drink.Milk);
        var houseWithWater = houses.First(h => h.Drink == Drink.Water);
        var houseWithOrangeJuice = houses.First(h => h.Drink == Drink.OrangeJuice);
        var houseWithTea = houses.First(h => h.Drink == Drink.Tea);

        var houseWithParliaments = houses.First(h => h.Smoke == Smoke.Parliaments);
        var houseWithKools = houses.First(h => h.Smoke == Smoke.Kools);
        var houseWithLuckyStrike = houses.First(h => h.Smoke == Smoke.LuckyStrike);
        var houseWithChesterfields = houses.First(h => h.Smoke == Smoke.Chesterfields);
        var houseWithOldGold = houses.First(h => h.Smoke == Smoke.OldGold);

        houseWithFox.Color = houseWithChesterfields.Color;
        houseWithHorse.Color = houseWithKools.Color;
        houseWithSnails.Color = houseWithOldGold.Color;
        houseWithZebra.Color = houseWithLuckyStrike.Color;

        houseWithCoffee.Nationality = houseWithParliaments.Nationality;
        houseWithMilk.Nationality = houseWithKools.Nationality;
        houseWithWater.Nationality = houseWithLuckyStrike.Nationality;
        houseWithOrangeJuice.Nationality = houseWithChesterfields.Nationality;
        houseWithTea.Nationality = houseWithOldGold.Nationality;

        houseWithParliaments.Pet = houseWithFox.Pet;
        houseWithKools.Pet = houseWithHorse.Pet;
        houseWithLuckyStrike.Pet = houseWithSnails.Pet;
        houseWithChesterfields.Pet = houseWithZebra.Pet;
        houseWithOldGold.Pet = houseWithFox.Pet;

        houseWithFox.Drink = houseWithCoffee.Drink;
        houseWithHorse.Drink = houseWithMilk.Drink;
        houseWithSnails.Drink = houseWithWater.Drink;
        houseWithZebra.Drink = houseWithOrangeJuice.Drink;
        houseWithFox.Drink = houseWithTea.Drink;

        houseWithParliaments.Smoke = houseWithCoffee.Smoke;
        houseWithKools.Smoke = houseWithMilk.Smoke;
        houseWithLuckyStrike.Smoke = houseWithWater.Smoke;
        houseWithChesterfields.Smoke = houseWithOrangeJuice.Smoke;
        houseWithOldGold.Smoke = houseWithTea.Smoke;

        var houseWithEnglishman = houses.First(h => h.Nationality == Nationality.Englishman);
        var houseWithJapanese = houses.First(h => h.Nationality == Nationality.Japanese);
        var houseWithNorwegian = houses.First(h => h.Nationality == Nationality.Norwegian);
        var houseWithSpaniard = houses.First(h => h.Nationality == Nationality.Spaniard);
        var houseWithUkrainian = houses.First(h => h.Nationality == Nationality.Ukrainian);

        houseWithEnglishman.Color = houseWithSpaniard.Color;
        houseWithJapanese.Color = houseWithUkrainian.Color;
        houseWithNorwegian.Color = houseWithSpaniard.Color;
        houseWithSpaniard.Color = houseWithUkrainian.Color;
        houseWithUkrainian.Color = houseWithEnglishman.Color;

        houseWithEnglishman.Smoke = houseWithSpaniard.Smoke;
        houseWithJapanese.Smoke = houseWithUkrainian.Smoke;
        houseWithNorwegian.Smoke = houseWithSpaniard.Smoke;
        houseWithSpaniard.Smoke = houseWithUkrainian.Smoke;
        houseWithUkrainian.Smoke = houseWithEnglishman.Smoke;

        houseWithEnglishman.Drink = houseWithSpaniard.Drink;
        houseWithJapanese.Drink = houseWithUkrainian.Drink;
        houseWithNorwegian.Drink = houseWithSpaniard.Drink;
        houseWithSpaniard.Drink = houseWithUkrainian.Drink;
        houseWithUkrainian.Drink = houseWithEnglishman.Drink;

        houseWithEnglishman.Pet = houseWithSpaniard.Pet;
        houseWithJapanese.Pet = houseWithUkrainian.Pet;
        houseWithNorwegian.Pet = houseWithSpaniard.Pet;
        houseWithSpaniard.Pet = houseWithUkrainian.Pet;
        houseWithUkrainian.Pet = houseWithEnglishman.Pet;

        var houseWithRed = houses.First(h => h.Color == Color.Red);
        var houseWithGreen = houses.First(h => h.Color == Color.Green);
        var houseWithBlue = houses.First(h => h.Color == Color.Blue);
        var houseWithYellow = houses.First(h => h.Color == Color.Yellow);
        var houseWithIvory = houses.First(h => h.Color == Color.Ivory);

        houseWithRed.Smoke = houseWithGreen.Smoke;
        houseWithGreen.Smoke = houseWithBlue.Smoke;
        houseWithBlue.Smoke = houseWithYellow.Smoke;
        houseWithYellow.Smoke = houseWithIvory.Smoke;
        houseWithIvory.Smoke = houseWithRed.Smoke;

        houseWithRed.Drink = houseWithGreen.Drink;
        houseWithGreen.Drink = houseWithBlue.Drink;
        houseWithBlue.Drink = houseWithYellow.Drink;
        houseWithYellow.Drink = houseWithIvory.Drink;
        houseWithIvory.Drink = houseWithRed.Drink;

        houseWithRed.Pet = houseWithGreen.Pet;
        houseWithGreen.Pet = houseWithBlue.Pet;
        houseWithBlue.Pet = houseWithYellow.Pet;
        houseWithYellow.Pet = houseWithIvory.Pet;
        houseWithIvory.Pet = houseWithRed.Pet;

        houseWithRed.Nationality = houseWithGreen.Nationality;
        houseWithGreen.Nationality = houseWithBlue.Nationality;
        houseWithBlue.Nationality = houseWithYellow.Nationality;
        houseWithYellow.Nationality = houseWithIvory.Nationality;
        houseWithIvory.Nationality = houseWithRed.Nationality;

        return houseWithWater.Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = new List<House>
        {
            new House(Color.Blue, Nationality.Englishman, Pet.Dog, Drink.Coffee, Smoke.Parliaments),
            new House(Color.Red, Nationality.Spaniard, Pet.Fox, Drink.Tea, Smoke.Chesterfields),
            new House(Color.Green, Nationality.Ukrainian, Pet.Horse, Drink.Milk, Smoke.Kools),
            new House(Color.Yellow, Nationality.Japanese, Pet.Zebra, Drink.OrangeJuice, Smoke.LuckyStrike),
            new House(Color.Ivory, Nationality.Norwegian, Pet.Snails, Drink.Water, Smoke.OldGold)
        };

        var first = houses.First();
        var houseWithFox = houses.First(h => h.Pet == Pet.Fox);
        var houseWithHorse = houses.First(h => h.Pet == Pet.Horse);
        var houseWithSnails = houses.First(h => h.Pet == Pet.Snails);
        var houseWithZebra = houses.First(h => h.Pet == Pet.Zebra);

        var houseWithCoffee = houses.First(h => h.Drink == Drink.Coffee);
        var houseWithMilk = houses.First(h => h.Drink == Drink.Milk);
        var houseWithWater = houses.First(h => h.Drink == Drink.Water);
        var houseWithOrangeJuice = houses.First(h => h.Drink == Drink.OrangeJuice);
        var houseWithTea = houses.First(h => h.Drink == Drink.Tea);

        var houseWithParliaments = houses.First(h => h.Smoke == Smoke.Parliaments);
        var houseWithKools = houses.First(h => h.Smoke == Smoke.Kools);
        var houseWithLuckyStrike = houses.First(h => h.Smoke == Smoke.LuckyStrike);
        var houseWithChesterfields = houses.First(h => h.Smoke == Smoke.Chesterfields);
        var houseWithOldGold = houses.First(h => h.Smoke == Smoke.OldGold);

        houseWithFox.Color = houseWithChesterfields.Color;
        houseWithHorse.Color = houseWithKools.Color;
        houseWithSnails.Color = houseWithOldGold.Color;
        houseWithZebra.Color = houseWithLuckyStrike.Color;

        houseWithCoffee.Nationality = houseWithParliaments.Nationality;
        houseWithMilk.Nationality = houseWithKools.Nationality;
        houseWithWater.Nationality = houseWithLuckyStrike.Nationality;
        houseWithOrangeJuice.Nationality = houseWithChesterfields.Nationality;
        houseWithTea.Nationality = houseWithOldGold.Nationality;

        houseWithParliaments.Pet = houseWithFox.Pet;
        houseWithKools.Pet = houseWithHorse.Pet;
        houseWithLuckyStrike.Pet = houseWithSnails.Pet;
        houseWithChesterfields.Pet = houseWithZebra.Pet;
        houseWithOldGold.Pet = houseWithFox.Pet;

        houseWithFox.Drink = houseWithCoffee.Drink;
        houseWithHorse.Drink = houseWithMilk.Drink;
        houseWithSnails.Drink = houseWithWater.Drink;
        houseWithZebra.Drink = houseWithOrangeJuice.Drink;
        houseWithFox.Drink = houseWithTea.Drink;

        houseWithParliaments.Smoke = houseWithCoffee.Smoke;
        houseWithKools.Smoke = houseWithMilk.Smoke;
        houseWithLuckyStrike.Smoke = houseWithWater.Smoke;
        houseWithChesterfields.Smoke = houseWithOrangeJuice.Smoke;
        houseWithOldGold.Smoke = houseWithTea.Smoke;

        var houseWithEnglishman = houses.First(h => h.Nationality == Nationality.Englishman);
        var houseWithJapanese = houses.First(h => h.Nationality == Nationality.Japanese);
        var houseWithNorwegian = houses.First(h => h.Nationality == Nationality.Norwegian);
        var houseWithSpaniard = houses.First(h => h.Nationality == Nationality.Spaniard);
        var houseWithUkrainian = houses.First(h => h.Nationality == Nationality.Ukrainian);

        houseWithEnglishman.Color = houseWithSpaniard.Color;
        houseWithJapanese.Color = houseWithUkrainian.Color;
        houseWithNorwegian.Color = houseWithSpaniard.Color;
        houseWithSpaniard.Color = houseWithUkrainian.Color;
        houseWithUkrainian.Color = houseWithEnglishman.Color;

        houseWithEnglishman.Smoke = houseWithSpaniard.Smoke;
        houseWithJapanese.Smoke = houseWithUkrainian.Smoke;
        houseWithNorwegian.Smoke = houseWithSpaniard.Smoke;
        houseWithSpaniard.Smoke = houseWithUkrainian.Smoke;
        houseWithUkrainian.Smoke = houseWithEnglishman.Smoke;

        houseWithEnglishman.Drink = houseWithSpaniard.Drink;
        houseWithJapanese.Drink = houseWithUkrainian.Drink;
        houseWithNorwegian.Drink = houseWithSpaniard.Drink;
        houseWithSpaniard.Drink = houseWithUkrainian.Drink;
        houseWithUkrainian.Drink = houseWithEnglishman.Drink;

        houseWithEnglishman.Pet = houseWithSpaniard.Pet;
        houseWithJapanese.Pet = houseWithUkrainian.Pet;
        houseWithNorwegian.Pet = houseWithSpaniard.Pet;
        houseWithSpaniard.Pet = houseWithUkrainian.Pet;
        houseWithUkrainian.Pet = houseWithEnglishman.Pet;

        var houseWithRed = houses.First(h => h.Color == Color.Red);
        var houseWithGreen = houses.First(h => h.Color == Color.Green);
        var houseWithBlue = houses.First(h => h.Color == Color.Blue);
        var houseWithYellow = houses.First(h => h.Color == Color.Yellow);
        var houseWithIvory = houses.First(h => h.Color == Color.Ivory);

        houseWithRed.Smoke = houseWithGreen.Smoke;
        houseWithGreen.Smoke = houseWithBlue.Smoke;
        houseWithBlue.Smoke = houseWithYellow.Smoke;
        houseWithYellow.Smoke = houseWithIvory.Smoke;
        houseWithIvory.Smoke = houseWithRed.Smoke;

        houseWithRed.Drink = houseWithGreen.Drink;
        houseWithGreen.Drink = houseWithBlue.Drink;
        houseWithBlue.Drink = houseWithYellow.Drink;
        houseWithYellow.Drink = houseWithIvory.Drink;
        houseWithIvory.Drink = houseWithRed.Drink;

        houseWithRed.Pet = houseWithGreen.Pet;
        houseWithGreen.Pet = houseWithBlue.Pet;
        houseWithBlue.Pet = houseWithYellow.Pet;
        houseWithYellow.Pet = houseWithIvory.Pet;
        houseWithIvory.Pet = houseWithRed.Pet;

        houseWithRed.Nationality = houseWithGreen.Nationality;
        houseWithGreen.Nationality = houseWithBlue.Nationality;
        houseWithBlue.Nationality = houseWithYellow.Nationality;
        houseWithYellow.Nationality = houseWithIvory.Nationality;
        houseWithIvory.Nationality = houseWithRed.Nationality;

        return houseWithZebra.Nationality;
    }
}