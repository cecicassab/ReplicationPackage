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

        // Rule 1: There are five houses.
        // Rule 6: The green house is immediately to the right of the ivory house.
        houses[2].Color = Color.Green;
        houses[1].Color = Color.Ivory;

        // Rule 2: The Englishman lives in the red house.
        houses[3].Color = Color.Red;
        houses[3].Nationality = Nationality.Englishman;

        // Rule 3: The Spaniard owns the dog.
        houses[1].Pet = Pet.Dog;
        houses[1].Nationality = Nationality.Spaniard;

        // Rule 4: The person in the green house drinks coffee.
        houses[2].Drink = Drink.Coffee;

        // Rule 5: The Ukrainian drinks tea.
        houses[2].Drink = Drink.Tea;
        houses[2].Nationality = Nationality.Ukrainian;

        // Rule 7: The snail owner likes to go dancing.
        houses[3].Pet = Pet.Snails;

        // Rule 8: The person in the yellow house is a painter.
        houses[4].Color = Color.Yellow;
        houses[4].Smoke = Smoke.OldGold;

        // Rule 9: The person in the middle house drinks milk.
        houses[2].Drink = Drink.Milk;

        // Rule 11: The person who enjoys reading lives in the house next to the person with the fox.
        houses[1].Pet = Pet.Fox;
        houses[0].Smoke = Smoke.Kools;

        // Rule 12: The painter's house is next to the house with the horse.
        houses[3].Pet = Pet.Horse;
        houses[4].Smoke = Smoke.Chesterfields;

        // Rule 13: The person who plays football drinks orange juice.
        houses[0].Drink = Drink.OrangeJuice;

        // Rule 14: The Japanese person plays chess.
        houses[4].Nationality = Nationality.Japanese;

        return houses.First(h => h.Drink == Drink.Water).Nationality;
    }

    public static Nationality OwnsZebra()
    {
        var houses = Enumerable.Range(1, 5).Select(i => new House(i)).ToList();

        // Rule 10: The Norwegian lives in the first house.
        houses[0].Nationality = Nationality.Norwegian;

        // Rule 15: The Norwegian lives next to the blue house.
        houses[1].Color = Color.Blue;

        // Rule 1: There are five houses.
        // Rule 6: The green house is immediately to the right of the ivory house.
        houses[2].Color = Color.Green;
        houses[1].Color = Color.Ivory;

        // Rule 2: The Englishman lives in the red house.
        houses[3].Color = Color.Red;
        houses[3].Nationality = Nationality.Englishman;

        // Rule 3: The Spaniard owns the dog.
        houses[1].Pet = Pet.Dog;
        houses[1].Nationality = Nationality.Spaniard;

        // Rule 4: The person in the green house drinks coffee.
        houses[2].Drink = Drink.Coffee;

        // Rule 5: The Ukrainian drinks tea.
        houses[2].Drink = Drink.Tea;
        houses[2].Nationality = Nationality.Ukrainian;

        // Rule 7: The snail owner likes to go dancing.
        houses[3].Pet = Pet.Snails;

        // Rule 8: The person in the yellow house is a painter.
        houses[4].Color = Color.Yellow;
        houses[4].Smoke = Smoke.OldGold;

        // Rule 9: The person in the middle house drinks milk.
        houses[2].Drink = Drink.Milk;

        // Rule 11: The person who enjoys reading lives in the house next to the person with the fox.
        houses[1].Pet = Pet.Fox;
        houses[0].Smoke = Smoke.Kools;

        // Rule 12: The painter's house is next to the house with the horse.
        houses[3].Pet = Pet.Horse;
        houses[4].Smoke = Smoke.Chesterfields;

        // Rule 13: The person who plays football drinks orange juice.
        houses[0].Drink = Drink.OrangeJuice;

        // Rule 14: The Japanese person plays chess.
        houses[4].Nationality = Nationality.Japanese;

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