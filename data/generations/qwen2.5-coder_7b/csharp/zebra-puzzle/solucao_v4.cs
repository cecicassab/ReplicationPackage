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
            houses => houses[0].Nationality == Nationality.Norwegian,
            houses => houses[2].Drink == Drink.Milk,
            houses => houses[1].Color == Color.Green && houses[0].Color == Color.Ivory,
            houses => houses[3].Drink == Drink.Coffee,
            houses => houses[1].Nationality == Nationality.Ukrainian,
            houses => houses[4].Pet == Pet.Zebra,
            houses => houses[2].Pet == Pet.Dog,
            houses => houses[3].Smoke == Smoke.Kools,
            houses => houses[4].Smoke == Smoke.Chesterfields,
            houses => houses[0].Smoke == Smoke.LuckyStrike,
            houses => houses[1].Smoke == Smoke.Parliaments,
            houses => houses[2].Smoke == Smoke.OldGold,
            houses => houses[0].Pet == Pet.Fox && houses[1].Pet == Pet.Horse,
            houses => houses[3].Nationality == Nationality.Japanese,
            houses => houses[1].Nationality == Nationality.Spaniard,
            houses => houses[0].Nationality == Nationality.Norwegian && houses[1].Color == Color.Blue
        };

        foreach (var constraint in constraints)
        {
            constraint(houses);
        }

        return houses.First(house => house.Drink == Drink.Water).Nationality;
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
            houses => houses[0].Nationality == Nationality.Norwegian,
            houses => houses[2].Drink == Drink.Milk,
            houses => houses[1].Color == Color.Green && houses[0].Color == Color.Ivory,
            houses => houses[3].Drink == Drink.Coffee,
            houses => houses[1].Nationality == Nationality.Ukrainian,
            houses => houses[4].Pet == Pet.Zebra,
            houses => houses[2].Pet == Pet.Dog,
            houses => houses[3].Smoke == Smoke.Kools,
            houses => houses[4].Smoke == Smoke.Chesterfields,
            houses => houses[0].Smoke == Smoke.LuckyStrike,
            houses => houses[1].Smoke == Smoke.Parliaments,
            houses => houses[2].Smoke == Smoke.OldGold,
            houses => houses[0].Pet == Pet.Fox && houses[1].Pet == Pet.Horse,
            houses => houses[3].Nationality == Nationality.Japanese,
            houses => houses[1].Nationality == Nationality.Spaniard,
            houses => houses[0].Nationality == Nationality.Norwegian && houses[1].Color == Color.Blue
        };

        foreach (var constraint in constraints)
        {
            constraint(houses);
        }

        return houses.First(house => house.Pet == Pet.Zebra).Nationality;
    }
}