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
        var houses = Enumerable.Range(1, 5).Select(i => new
        {
            Color = (Color)i,
            Nationality = (Nationality)i,
            Pet = (Pet)i,
            Drink = (Drink)i,
            Smoke = (Smoke)i
        }).ToList();

        var constraints = new List<Func<bool>>
        {
            () => houses.Any(h => h.Nationality == Nationality.Englishman && h.Color == Color.Red),
            () => houses.Any(h => h.Nationality == Nationality.Spaniard && h.Pet == Pet.Dog),
            () => houses.Any(h => h.Drink == Drink.Coffee && h.Color == Color.Green),
            () => houses.Any(h => h.Drink == Drink.Tea && h.Nationality == Nationality.Ukrainian),
            () => houses.Any(h => h.Color == Color.Green && houses[houses.IndexOf(h) + 1].Color == Color.Ivory),
            () => houses.Any(h => h.Pet == Pet.Snails && h.Nationality == Nationality.Spaniard),
            () => houses.Any(h => h.Color == Color.Yellow && h.Nationality == Nationality.Painter),
            () => houses.Any(h => h.Drink == Drink.Milk && h.Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Nationality == Nationality.Norwegian && houses[houses.IndexOf(h) + 1].Color == Color.Blue),
            () => houses.Any(h => h.Pet == Pet.Fox && houses[houses.IndexOf(h) + 1].Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Nationality == Nationality.Norwegian && houses[houses.IndexOf(h) - 1].Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Nationality == Nationality.Norwegian && houses[houses.IndexOf(h) + 1].Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Drink == Drink.OrangeJuice && h.Nationality == Nationality.Japanese),
            () => houses.Any(h => h.Nationality == Nationality.Japanese && h.Pet == Pet.Zebra),
            () => houses.Any(h => h.Nationality == Nationality.Japanese && h.Pet == Pet.Zebra)
        };

        var solution = houses.First(h => constraints.All(c => c()));

        return solution.Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = Enumerable.Range(1, 5).Select(i => new
        {
            Color = (Color)i,
            Nationality = (Nationality)i,
            Pet = (Pet)i,
            Drink = (Drink)i,
            Smoke = (Smoke)i
        }).ToList();

        var constraints = new List<Func<bool>>
        {
            () => houses.Any(h => h.Nationality == Nationality.Englishman && h.Color == Color.Red),
            () => houses.Any(h => h.Nationality == Nationality.Spaniard && h.Pet == Pet.Dog),
            () => houses.Any(h => h.Drink == Drink.Coffee && h.Color == Color.Green),
            () => houses.Any(h => h.Drink == Drink.Tea && h.Nationality == Nationality.Ukrainian),
            () => houses.Any(h => h.Color == Color.Green && houses[houses.IndexOf(h) + 1].Color == Color.Ivory),
            () => houses.Any(h => h.Pet == Pet.Snails && h.Nationality == Nationality.Spaniard),
            () => houses.Any(h => h.Color == Color.Yellow && h.Nationality == Nationality.Painter),
            () => houses.Any(h => h.Drink == Drink.Milk && h.Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Nationality == Nationality.Norwegian && houses[houses.IndexOf(h) + 1].Color == Color.Blue),
            () => houses.Any(h => h.Pet == Pet.Fox && houses[houses.IndexOf(h) + 1].Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Nationality == Nationality.Norwegian && houses[houses.IndexOf(h) - 1].Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Nationality == Nationality.Norwegian && houses[houses.IndexOf(h) + 1].Nationality == Nationality.Norwegian),
            () => houses.Any(h => h.Drink == Drink.OrangeJuice && h.Nationality == Nationality.Japanese),
            () => houses.Any(h => h.Nationality == Nationality.Japanese && h.Pet == Pet.Zebra),
            () => houses.Any(h => h.Nationality == Nationality.Japanese && h.Pet == Pet.Zebra)
        };

        var solution = houses.First(h => constraints.All(c => c()));

        return solution.Nationality;
    }
}