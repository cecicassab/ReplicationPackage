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
    private static bool IsValidSolution(Color[] colors, Nationality[] nationalities, Pet[] pets, Drink[] drinks, Smoke[] smokes)
    {
        // Rule 1: The Englishman lives in the red house.
        if (nationalities[Array.IndexOf(colors, Color.Red)] != Nationality.Englishman) return false;

        // Rule 2: The Spaniard owns the dog.
        if (pets[Array.IndexOf(nationalities, Nationality.Spaniard)] != Pet.Dog) return false;

        // Rule 3: The person in the green house drinks coffee.
        if (drinks[Array.IndexOf(colors, Color.Green)] != Drink.Coffee) return false;

        // Rule 4: The Ukrainian drinks tea.
        if (drinks[Array.IndexOf(nationalities, Nationality.Ukrainian)] != Drink.Tea) return false;

        // Rule 5: The green house is immediately to the right of the ivory house.
        if (Array.IndexOf(colors, Color.Green) != Array.IndexOf(colors, Color.Ivory) + 1) return false;

        // Rule 6: The snail owner likes to go dancing.
        if (pets[Array.IndexOf(smokes, Smoke.OldGold)] != Pet.Snails) return false;

        // Rule 7: The person in the yellow house is a painter.
        if (nationalities[Array.IndexOf(colors, Color.Yellow)] != Nationality.Japanese) return false;

        // Rule 8: The person in the middle house drinks milk.
        if (drinks[2] != Drink.Milk) return false;

        // Rule 9: The Norwegian lives in the first house.
        if (nationalities[0] != Nationality.Norwegian) return false;

        // Rule 10: The person who enjoys reading lives in the house next to the person with the fox.
        if (Math.Abs(Array.IndexOf(pets, Pet.Fox) - Array.IndexOf(smokes, Smoke.Kools)) != 1) return false;

        // Rule 11: The painter's house is next to the house with the horse.
        if (Math.Abs(Array.IndexOf(pets, Pet.Horse) - Array.IndexOf(nationalities, Nationality.Japanese)) != 1) return false;

        // Rule 12: The person who plays football drinks orange juice.
        if (drinks[Array.IndexOf(smokes, Smoke.LuckyStrike)] != Drink.OrangeJuice) return false;

        // Rule 13: The Japanese person plays chess.
        if (smokes[Array.IndexOf(nationalities, Nationality.Japanese)] != Smoke.Parliaments) return false;

        // Rule 14: The Norwegian lives next to the blue house.
        if (Math.Abs(Array.IndexOf(colors, Color.Blue) - Array.IndexOf(nationalities, Nationality.Norwegian)) != 1) return false;

        return true;
    }

    public static Nationality DrinksWater()
    {
        var colors = new Color[] { Color.Red, Color.Green, Color.Ivory, Color.Yellow, Color.Blue };
        var nationalities = new Nationality[] { Nationality.Englishman, Nationality.Spaniard, Nationality.Ukrainian, Nationality.Japanese, Nationality.Norwegian };
        var pets = new Pet[] { Pet.Dog, Pet.Snails, Pet.Fox, Pet.Horse, Pet.Zebra };
        var drinks = new Drink[] { Drink.Coffee, Drink.Tea, Drink.Milk, Drink.OrangeJuice, Drink.Water };
        var smokes = new Smoke[] { Smoke.OldGold, Smoke.Kools, Smoke.Chesterfields, Smoke.LuckyStrike, Smoke.Parliaments };

        var allPermutations = Enumerable.Range(0, 5).SelectMany(i => Enumerable.Range(0, 5).Where(j => j != i).SelectMany(j => Enumerable.Range(0, 5).Where(k => k != i && k != j).SelectMany(k => Enumerable.Range(0, 5).Where(l => l != i && l != j && l != k).SelectMany(l => Enumerable.Range(0, 5).Where(m => m != i && m != j && m != k && m != l).Select(m => new { colors = new[] { colors[i], colors[j], colors[k], colors[l], colors[m] }, nationalities = new[] { nationalities[i], nationalities[j], nationalities[k], nationalities[l], nationalities[m] }, pets = new[] { pets[i], pets[j], pets[k], pets[l], pets[m] }, drinks = new[] { drinks[i], drinks[j], drinks[k], drinks[l], drinks[m] }, smokes = new[] { smokes[i], smokes[j], smokes[k], smokes[l], smokes[m] } }))))).ToList();

        foreach (var permutation in allPermutations)
        {
            if (IsValidSolution(permutation.colors, permutation.nationalities, permutation.pets, permutation.drinks, permutation.smokes))
            {
                return permutation.nationalities[Array.IndexOf(permutation.drinks, Drink.Water)];
            }
        }

        throw new Exception("No solution found.");
    }

    public static Nationality OwnsZebra()
    {
        var colors = new Color[] { Color.Red, Color.Green, Color.Ivory, Color.Yellow, Color.Blue };
        var nationalities = new Nationality[] { Nationality.Englishman, Nationality.Spaniard, Nationality.Ukrainian, Nationality.Japanese, Nationality.Norwegian };
        var pets = new Pet[] { Pet.Dog, Pet.Snails, Pet.Fox, Pet.Horse, Pet.Zebra };
        var drinks = new Drink[] { Drink.Coffee, Drink.Tea, Drink.Milk, Drink.OrangeJuice, Drink.Water };
        var smokes = new Smoke[] { Smoke.OldGold, Smoke.Kools, Smoke.Chesterfields, Smoke.LuckyStrike, Smoke.Parliaments };

        var allPermutations = Enumerable.Range(0, 5).SelectMany(i => Enumerable.Range(0, 5).Where(j => j != i).SelectMany(j => Enumerable.Range(0, 5).Where(k => k != i && k != j).SelectMany(k => Enumerable.Range(0, 5).Where(l => l != i && l != j && l != k).SelectMany(l => Enumerable.Range(0, 5).Where(m => m != i && m != j && m != k && m != l).Select(m => new { colors = new[] { colors[i], colors[j], colors[k], colors[l], colors[m] }, nationalities = new[] { nationalities[i], nationalities[j], nationalities[k], nationalities[l], nationalities[m] }, pets = new[] { pets[i], pets[j], pets[k], pets[l], pets[m] }, drinks = new[] { drinks[i], drinks[j], drinks[k], drinks[l], drinks[m] }, smokes = new[] { smokes[i], smokes[j], smokes[k], smokes[l], smokes[m] } }))))).ToList();

        foreach (var permutation in allPermutations)
        {
            if (IsValidSolution(permutation.colors, permutation.nationalities, permutation.pets, permutation.drinks, permutation.smokes))
            {
                return permutation.nationalities[Array.IndexOf(permutation.pets, Pet.Zebra)];
            }
        }

        throw new Exception("No solution found.");
    }
}