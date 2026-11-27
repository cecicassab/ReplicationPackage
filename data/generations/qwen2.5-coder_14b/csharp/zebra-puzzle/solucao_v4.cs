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
        var houses = Enumerable.Range(1, 5).Select(i => new House(i)).ToList();

        // Rule 10: The Norwegian lives in the first house.
        houses[0].Nationality = Nationality.Norwegian;

        // Rule 15: The Norwegian lives next to the blue house.
        houses[1].Color = Color.Blue;

        // Rule 2: The Englishman lives in the red house.
        houses.First(h => h.Color == Color.Red).Nationality = Nationality.Englishman;

        // Rule 3: The Spaniard owns the dog.
        houses.First(h => h.Nationality == Nationality.Spaniard).Pet = Pet.Dog;

        // Rule 4: The person in the green house drinks coffee.
        houses.First(h => h.Color == Color.Green).Drink = Drink.Coffee;

        // Rule 5: The Ukrainian drinks tea.
        houses.First(h => h.Drink == Drink.Tea).Nationality = Nationality.Ukrainian;

        // Rule 6: The green house is immediately to the right of the ivory house.
        var greenHouse = houses.First(h => h.Color == Color.Green);
        var ivoryHouse = houses.First(h => h.Color == Color.Ivory);
        if (greenHouse.Number != ivoryHouse.Number + 1)
        {
            throw new Exception("Rule 6 violated");
        }

        // Rule 7: The snail owner likes to go dancing.
        houses.First(h => h.Pet == Pet.Snails).Smoke = Smoke.OldGold;

        // Rule 8: The person in the yellow house is a painter.
        houses.First(h => h.Color == Color.Yellow).Smoke = Smoke.Kools;

        // Rule 9: The person in the middle house drinks milk.
        houses[2].Drink = Drink.Milk;

        // Rule 11: The person who enjoys reading lives in the house next to the person with the fox.
        var foxHouse = houses.First(h => h.Pet == Pet.Fox);
        var readingHouse = houses.First(h => h.Smoke == Smoke.Chesterfields);
        if (Math.Abs(foxHouse.Number - readingHouse.Number) != 1)
        {
            throw new Exception("Rule 11 violated");
        }

        // Rule 12: The painter's house is next to the house with the horse.
        var painterHouse = houses.First(h => h.Smoke == Smoke.Kools);
        var horseHouse = houses.First(h => h.Pet == Pet.Horse);
        if (Math.Abs(painterHouse.Number - horseHouse.Number) != 1)
        {
            throw new Exception("Rule 12 violated");
        }

        // Rule 13: The person who plays football drinks orange juice.
        houses.First(h => h.Smoke == Smoke.LuckyStrike).Drink = Drink.OrangeJuice;

        // Rule 14: The Japanese person plays chess.
        houses.First(h => h.Smoke == Smoke.Parliaments).Nationality = Nationality.Japanese;

        return houses.First(h => h.Drink == Drink.Water).Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = Enumerable.Range(1, 5).Select(i => new House(i)).ToList();

        // Rule 10: The Norwegian lives in the first house.
        houses[0].Nationality = Nationality.Norwegian;

        // Rule 15: The Norwegian lives next to the blue house.
        houses[1].Color = Color.Blue;

        // Rule 2: The Englishman lives in the red house.
        houses.First(h => h.Color == Color.Red).Nationality = Nationality.Englishman;

        // Rule 3: The Spaniard owns the dog.
        houses.First(h => h.Nationality == Nationality.Spaniard).Pet = Pet.Dog;

        // Rule 4: The person in the green house drinks coffee.
        houses.First(h => h.Color == Color.Green).Drink = Drink.Coffee;

        // Rule 5: The Ukrainian drinks tea.
        houses.First(h => h.Drink == Drink.Tea).Nationality = Nationality.Ukrainian;

        // Rule 6: The green house is immediately to the right of the ivory house.
        var greenHouse = houses.First(h => h.Color == Color.Green);
        var ivoryHouse = houses.First(h => h.Color == Color.Ivory);
        if (greenHouse.Number != ivoryHouse.Number + 1)
        {
            throw new Exception("Rule 6 violated");
        }

        // Rule 7: The snail owner likes to go dancing.
        houses.First(h => h.Pet == Pet.Snails).Smoke = Smoke.OldGold;

        // Rule 8: The person in the yellow house is a painter.
        houses.First(h => h.Color == Color.Yellow).Smoke = Smoke.Kools;

        // Rule 9: The person in the middle house drinks milk.
        houses[2].Drink = Drink.Milk;

        // Rule 11: The person who enjoys reading lives in the house next to the person with the fox.
        var foxHouse = houses.First(h => h.Pet == Pet.Fox);
        var readingHouse = houses.First(h => h.Smoke == Smoke.Chesterfields);
        if (Math.Abs(foxHouse.Number - readingHouse.Number) != 1)
        {
            throw new Exception("Rule 11 violated");
        }

        // Rule 12: The painter's house is next to the house with the horse.
        var painterHouse = houses.First(h => h.Smoke == Smoke.Kools);
        var horseHouse = houses.First(h => h.Pet == Pet.Horse);
        if (Math.Abs(painterHouse.Number - horseHouse.Number) != 1)
        {
            throw new Exception("Rule 12 violated");
        }

        // Rule 13: The person who plays football drinks orange juice.
        houses.First(h => h.Smoke == Smoke.LuckyStrike).Drink = Drink.OrangeJuice;

        // Rule 14: The Japanese person plays chess.
        houses.First(h => h.Smoke == Smoke.Parliaments).Nationality = Nationality.Japanese;

        return houses.First(h => h.Pet == Pet.Zebra).Nationality;
    }
}

public class House
{
    public int Number { get; }
    public Color? Color { get; set; }
    public Nationality? Nationality { get; set; }
    public Pet? Pet { get; set; }
    public Drink? Drink { get; set; }
    public Smoke? Smoke { get; set; }

    public House(int number)
    {
        Number = number;
    }
}