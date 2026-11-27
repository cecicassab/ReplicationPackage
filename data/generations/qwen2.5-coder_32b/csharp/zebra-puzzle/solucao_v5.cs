using System;
using System.Collections.Generic;
using System.Linq;

public enum Color { Red, Green, Ivory, Yellow, Blue }
public enum Nationality { Englishman, Spaniard, Ukrainian, Japanese, Norwegian }
public enum Pet { Dog, Snails, Fox, Horse, Zebra }
public enum Drink { Coffee, Tea, Milk, OrangeJuice, Water }
public enum Smoke { OldGold, Kools, Chesterfields, LuckyStrike, Parliaments }

public static class ZebraPuzzle
{
    public static Nationality DrinksWater()
    {
        return Solve().First(h => h.Drink == Drink.Water).Nationality;
    }

    public static Nationality OwnsZebra()
    {
        return Solve().First(h => h.Pet == Pet.Zebra).Nationality;
    }

    private static IEnumerable<House> Solve()
    {
        var houses = new[] { 1, 2, 3, 4, 5 };
        var colors = Enum.GetValues(typeof(Color)).Cast<Color>();
        var nationalities = Enum.GetValues(typeof(Nationality)).Cast<Nationality>();
        var pets = Enum.GetValues(typeof(Pet)).Cast<Pet>();
        var drinks = Enum.GetValues(typeof(Drink)).Cast<Drink>();
        var smokes = Enum.GetValues(typeof(Smoke)).Cast<Smoke>();

        return from c in colors.Permutations()
               from n in nationalities.Permutations()
               from p in pets.Permutations()
               from d in drinks.Permutations()
               from s in smokes.Permutations()
               let housesInfo = houses.Zip(c, (h, col) => new House { Number = h, Color = col })
                                     .Zip(n, (h, nat) => { h.Nationality = nat; return h; })
                                     .Zip(p, (h, pt) => { h.Pet = pt; return h; })
                                     .Zip(d, (h, drk) => { h.Drink = drk; return h; })
                                     .Zip(s, (h, smk) => { h.Smoke = smk; return h; })
               where housesInfo.First(h => h.Color == Color.Red).Nationality == Nationality.Englishman
               where housesInfo.First(h => h.Nationality == Nationality.Spaniard).Pet == Pet.Dog
               where housesInfo.First(h => h.Color == Color.Green).Drink == Drink.Coffee
               where housesInfo.First(h => h.Nationality == Nationality.Ukrainian).Drink == Drink.Tea
               where housesInfo.IndexOf(h => h.Color == Color.Green) == housesInfo.IndexOf(h => h.Color == Color.Ivory) + 1
               where housesInfo.First(h => h.Pet == Pet.Snails).Smoke == Smoke.OldGold
               where housesInfo.First(h => h.Color == Color.Yellow).Smoke == Smoke.Kools
               where housesInfo.First(h => h.Number == 3).Drink == Drink.Milk
               where housesInfo.First(h => h.Nationality == Nationality.Norwegian).Number == 1
               where Math.Abs(housesInfo.IndexOf(h => h.Smoke == Smoke.Chesterfields) - housesInfo.IndexOf(h => h.Pet == Pet.Fox)) == 1
               where Math.Abs(housesInfo.IndexOf(h => h.Nationality == Nationality.Japanese).Smoke - housesInfo.IndexOf(h => h.Smoke == Smoke.Parliaments)) == 1
               where Math.Abs(housesInfo.IndexOf(h => h.Nationality == Nationality.Norwegian) - housesInfo.IndexOf(h => h.Color == Color.Blue)) == 1
               where housesInfo.First(h => h.Smoke == Smoke.LuckyStrike).Drink == Drink.OrangeJuice
               where housesInfo.First(h => h.Nationality == Nationality.Japanese).Smoke == Smoke.Parliaments
               where Math.Abs(housesInfo.IndexOf(h => h.Nationality == Nationality.Spaniard) - housesInfo.IndexOf(h => h.Pet == Pet.Dog)) == 1
               where Math.Abs(housesInfo.IndexOf(h => h.Smoke == Smoke.Kools) - housesInfo.IndexOf(h => h.Color == Color.Yellow)) == 1
               where Math.Abs(housesInfo.IndexOf(h => h.Nationality == Nationality.Japanese) - housesInfo.IndexOf(h => h.Smoke == Smoke.Parliaments)) == 1
               where Math.Abs(housesInfo.IndexOf(h => h.Smoke == Smoke.Chesterfields) - housesInfo.IndexOf(h => h.Pet == Pet.Horse)) == 1
               select housesInfo;
    }

    private static IEnumerable<IEnumerable<T>> Permutations<T>(this IEnumerable<T> source)
    {
        if (source.Count() == 1)
            return new[] { source };

        return source.SelectMany(e => Permutations(source.Except(new[] { e })).Select(p => (new[] { e }).Concat(p)));
    }

    private class House
    {
        public int Number { get; set; }
        public Color Color { get; set; }
        public Nationality Nationality { get; set; }
        public Pet Pet { get; set; }
        public Drink Drink { get; set; }
        public Smoke Smoke { get; set; }
    }
}