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
        var houses = GenerateHouses();
        return houses.First(house => house.Drink == Drink.Water).Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = GenerateHouses();
        return houses.First(house => house.Pet == Pet.Zebra).Nationality;
    }

    private static List<House> GenerateHouses()
    {
        var colors = Enum.GetValues(typeof(Color)).Cast<Color>().ToList();
        var nationalities = Enum.GetValues(typeof(Nationality)).Cast<Nationality>().ToList();
        var pets = Enum.GetValues(typeof(Pet)).Cast<Pet>().ToList();
        var drinks = Enum.GetValues(typeof(Drink)).Cast<Drink>().ToList();
        var smokes = Enum.GetValues(typeof(Smoke)).Cast<Smoke>().ToList();

        var houses = Enumerable.Range(0, 5).Select(i => new House
        {
            Color = colors[i],
            Nationality = nationalities[i],
            Pet = pets[i],
            Drink = drinks[i],
            Smoke = smokes[i]
        }).ToList();

        ApplyConstraints(houses);

        return houses;
    }

    private static void ApplyConstraints(List<House> houses)
    {
        // Constraint 1: There are five houses.
        // Already ensured by the initialization

        // Constraint 2: The Englishman lives in the red house.
        ApplyConstraint(houses, h => h.Nationality == Nationality.Englishman, h => h.Color == Color.Red);

        // Constraint 3: The Spaniard owns the dog.
        ApplyConstraint(houses, h => h.Nationality == Nationality.Spaniard, h => h.Pet == Pet.Dog);

        // Constraint 4: The person in the green house drinks coffee.
        ApplyConstraint(houses, h => h.Color == Color.Green, h => h.Drink == Drink.Coffee);

        // Constraint 5: The Ukrainian drinks tea.
        ApplyConstraint(houses, h => h.Nationality == Nationality.Ukrainian, h => h.Drink == Drink.Tea);

        // Constraint 6: The green house is immediately to the right of the ivory house.
        ApplyConstraint(houses, h => h.Color == Color.Green, h => h.Color == Color.Ivory && h.Index == h.Index + 1);

        // Constraint 7: The snail owner likes to go dancing.
        ApplyConstraint(houses, h => h.Pet == Pet.Snails, h => h.Hobby == Hobby.Dancing);

        // Constraint 8: The person in the yellow house is a painter.
        ApplyConstraint(houses, h => h.Color == Color.Yellow, h => h.Hobby == Hobby.Painting);

        // Constraint 9: The person in the middle house drinks milk.
        ApplyConstraint(houses, h => h.Index == 2, h => h.Drink == Drink.Milk);

        // Constraint 10: The Norwegian lives in the first house.
        ApplyConstraint(houses, h => h.Nationality == Nationality.Norwegian, h => h.Index == 0);

        // Constraint 11: The person who enjoys reading lives in the house next to the person with the fox.
        ApplyConstraint(houses, h => h.Hobby == Hobby.Reading, h => h.Index == h.Index + 1 && houses[h.Index].Pet == Pet.Fox);

        // Constraint 12: The painter's house is next to the house with the horse.
        ApplyConstraint(houses, h => h.Hobby == Hobby.Painting, h => h.Index == h.Index + 1 && houses[h.Index].Pet == Pet.Horse);

        // Constraint 13: The person who plays football drinks orange juice.
        ApplyConstraint(houses, h => h.Hobby == Hobby.Football, h => h.Drink == Drink.OrangeJuice);

        // Constraint 14: The Japanese person plays chess.
        ApplyConstraint(houses, h => h.Nationality == Nationality.Japanese, h => h.Hobby == Hobby.Chess);

        // Constraint 15: The Norwegian lives next to the blue house.
        ApplyConstraint(houses, h => h.Nationality == Nationality.Norwegian, h => h.Index == h.Index + 1 && houses[h.Index].Color == Color.Blue);
    }

    private static void ApplyConstraint(List<House> houses, Func<House, bool> condition1, Func<House, bool> condition2)
    {
        var house1 = houses.FirstOrDefault(condition1);
        var house2 = houses.FirstOrDefault(condition2);

        if (house1 != null && house2 != null)
        {
            houses.Remove(house1);
            houses.Remove(house2);
            houses.Insert(house1.Index, house1);
            houses.Insert(house2.Index, house2);
        }
    }
}

public class House
{
    public Color Color { get; set; }
    public Nationality Nationality { get; set; }
    public Pet Pet { get; set; }
    public Drink Drink { get; set; }
    public Smoke Smoke { get; set; }
    public Hobby Hobby { get; set; }
    public int Index { get; set; }

    public House()
    {
        Index = Color switch
        {
            Color.Red => 0,
            Color.Green => 1,
            Color.Ivory => 2,
            Color.Yellow => 3,
            Color.Blue => 4,
            _ => throw new InvalidOperationException("Invalid color")
        };
    }
}

public enum Hobby
{
    Dancing,
    Painting,
    Reading,
    Football,
    Chess
}