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
            Color = (Color)Enum.GetValues(typeof(Color)).Skip(i - 1).First(),
            Nationality = (Nationality)Enum.GetValues(typeof(Nationality)).Skip(i - 1).First(),
            Pet = (Pet)Enum.GetValues(typeof(Pet)).Skip(i - 1).First(),
            Drink = (Drink)Enum.GetValues(typeof(Drink)).Skip(i - 1).First(),
            Smoke = (Smoke)Enum.GetValues(typeof(Smoke)).Skip(i - 1).First()
        }).ToList();

        var constraints = new List<Action<List<dynamic>>>
        {
            h => h.First().Nationality == Nationality.Englishman && h.First().Color == Color.Red,
            h => h.First().Nationality == Nationality.Spaniard && h.First().Pet == Pet.Dog,
            h => h.First().Drink == Drink.Coffee && h.First().Color == Color.Green,
            h => h.First().Nationality == Nationality.Ukrainian && h.First().Drink == Drink.Tea,
            h => h.Skip(1).First().Color == Color.Ivory && h.First().Color == Color.Green,
            h => h.First().Pet == Pet.Snails && h.First().Nationality == Nationality.Spaniard,
            h => h.First().Color == Color.Yellow && h.First().Nationality == Nationality.Painter,
            h => h.First().Drink == Drink.Milk && h.First().Nationality == Nationality.Norwegian,
            h => h.Skip(1).First().Pet == Pet.Fox && h.First().Pet == Pet.Horse,
            h => h.First().Nationality == Nationality.Norwegian && h.Skip(1).First().Color == Color.Blue,
            h => h.First().Nationality == Nationality.Japanese && h.First().Smoke == Smoke.Chess,
            h => h.First().Smoke == Smoke.LuckyStrike && h.First().Drink == Drink.OrangeJuice
        };

        foreach (var constraint in constraints)
        {
            constraint(houses);
        }

        return houses.First(h => h.First().Drink == Drink.Water).First().Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = Enumerable.Range(1, 5).Select(i => new
        {
            Color = (Color)Enum.GetValues(typeof(Color)).Skip(i - 1).First(),
            Nationality = (Nationality)Enum.GetValues(typeof(Nationality)).Skip(i - 1).First(),
            Pet = (Pet)Enum.GetValues(typeof(Pet)).Skip(i - 1).First(),
            Drink = (Drink)Enum.GetValues(typeof(Drink)).Skip(i - 1).First(),
            Smoke = (Smoke)Enum.GetValues(typeof(Smoke)).Skip(i - 1).First()
        }).ToList();

        var constraints = new List<Action<List<dynamic>>>
        {
            h => h.First().Nationality == Nationality.Englishman && h.First().Color == Color.Red,
            h => h.First().Nationality == Nationality.Spaniard && h.First().Pet == Pet.Dog,
            h => h.First().Drink == Drink.Coffee && h.First().Color == Color.Green,
            h => h.First().Nationality == Nationality.Ukrainian && h.First().Drink == Drink.Tea,
            h => h.Skip(1).First().Color == Color.Ivory && h.First().Color == Color.Green,
            h => h.First().Pet == Pet.Snails && h.First().Nationality == Nationality.Spaniard,
            h => h.First().Color == Color.Yellow && h.First().Nationality == Nationality.Painter,
            h => h.First().Drink == Drink.Milk && h.First().Nationality == Nationality.Norwegian,
            h => h.Skip(1).First().Pet == Pet.Fox && h.First().Pet == Pet.Horse,
            h => h.First().Nationality == Nationality.Norwegian && h.Skip(1).First().Color == Color.Blue,
            h => h.First().Nationality == Nationality.Japanese && h.First().Smoke == Smoke.Chess,
            h => h.First().Smoke == Smoke.LuckyStrike && h.First().Drink == Drink.OrangeJuice
        };

        foreach (var constraint in constraints)
        {
            constraint(houses);
        }

        return houses.First(h => h.First().Pet == Pet.Zebra).First().Nationality;
    }
}