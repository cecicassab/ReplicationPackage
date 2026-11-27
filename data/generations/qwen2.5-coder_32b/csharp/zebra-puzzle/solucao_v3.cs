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
        var houses = Enumerable.Range(0, 5)
            .Select(i => new House { Position = i })
            .ToList();

        foreach (var colors in Permutations<Color>())
        {
            foreach (var nationalities in Permutations<Nationality>())
            {
                foreach (var pets in Permutations<Pet>())
                {
                    foreach (var drinks in Permutations<Drink>())
                    {
                        foreach (var smokes in Permutations<Smoke>())
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                houses[i].Color = colors[i];
                                houses[i].Nationality = nationalities[i];
                                houses[i].Pet = pets[i];
                                houses[i].Drink = drinks[i];
                                houses[i].Smoke = smokes[i];
                            }

                            if (IsValid(houses))
                            {
                                return houses;
                            }
                        }
                    }
                }
            }
        }

        throw new InvalidOperationException("No solution found");
    }

    private static bool IsValid(List<House> houses)
    {
        return
            houses.Single(h => h.Color == Color.Red).Nationality == Nationality.Englishman &&
            houses.Single(h => h.Nationality == Nationality.Spaniard).Pet == Pet.Dog &&
            houses.Single(h => h.Color == Color.Green).Drink == Drink.Coffee &&
            houses.Single(h => h.Nationality == Nationality.Ukrainian).Drink == Drink.Tea &&
            houses.IndexOf(h => h.Color == Color.Green) == houses.IndexOf(h => h.Color == Color.Ivory) + 1 &&
            houses.Single(h => h.Pet == Pet.Snails).Smoke == Smoke.OldGold &&
            houses.Single(h => h.Color == Color.Yellow).Smoke == Smoke.Kools &&
            houses.Single(h => h.Position == 2).Drink == Drink.Milk &&
            houses.Single(h => h.Nationality == Nationality.Norwegian).Position == 0 &&
            Math.Abs(houses.IndexOf(h => h.Nationality == Nationality.Norwegian) - houses.IndexOf(h => h.Color == Color.Blue)) == 1 &&
            Math.Abs(houses.IndexOf(h => h.Smoke == Smoke.Chesterfields) - houses.IndexOf(h => h.Pet == Pet.Fox)) == 1 &&
            Math.Abs(houses.IndexOf(h => h.Nationality == Nationality.Painter) - houses.IndexOf(h => h.Pet == Pet.Horse)) == 1 &&
            houses.Single(h => h.Smoke == Smoke.LuckyStrike).Drink == Drink.OrangeJuice &&
            houses.Single(h => h.Nationality == Nationality.Japanese).Smoke == Smoke.Parliaments &&
            houses.IndexOf(h => h.Nationality == Nationality.Painter) == houses.IndexOf(h => h.Smoke == Smoke.Kools) + 1;
    }

    private static IEnumerable<IEnumerable<T>> Permutations<T>(IEnumerable<T> list)
    {
        if (list.Count() == 1)
        {
            yield return list;
        }
        else
        {
            foreach (var item in list)
            {
                var remaining = list.Except(new[] { item });
                foreach (var permutation in Permutations(remaining))
                {
                    yield return new[] { item }.Concat(permutation);
                }
            }
        }
    }

    private class House
    {
        public int Position { get; set; }
        public Color Color { get; set; }
        public Nationality Nationality { get; set; }
        public Pet Pet { get; set; }
        public Drink Drink { get; set; }
        public Smoke Smoke { get; set; }
    }
}