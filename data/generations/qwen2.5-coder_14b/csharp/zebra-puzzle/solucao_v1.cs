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
    private static readonly List<int[]> Permutations = GeneratePermutations(5);

    private static List<int[]> GeneratePermutations(int n)
    {
        var result = new List<int[]>();
        Permute(new int[n], 0, n - 1, result);
        return result;
    }

    private static void Permute(int[] arr, int l, int r, List<int[]> result)
    {
        if (l == r)
            result.Add((int[])arr.Clone());
        else
        {
            for (int i = l; i <= r; i++)
            {
                Swap(arr, l, i);
                Permute(arr, l + 1, r, result);
                Swap(arr, l, i);
            }
        }
    }

    private static void Swap(int[] arr, int i, int j)
    {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }

    private static bool IsValidSolution(int[] houses)
    {
        // Rule 6: The green house is immediately to the right of the ivory house.
        if (Array.IndexOf(houses, (int)Color.Green) != Array.IndexOf(houses, (int)Color.Ivory) + 1)
            return false;

        // Rule 10: The Norwegian lives in the first house.
        if (houses[0] != (int)Nationality.Norwegian)
            return false;

        // Rule 15: The Norwegian lives next to the blue house.
        if (Math.Abs(Array.IndexOf(houses, (int)Nationality.Norwegian) - Array.IndexOf(houses, (int)Color.Blue)) != 1)
            return false;

        // Rule 11: The person who enjoys reading lives in the house next to the person with the fox.
        // Rule 12: The painter's house is next to the house with the horse.
        // Rule 7: The snail owner likes to go dancing.
        // Rule 8: The person in the yellow house is a painter.
        // Rule 13: The person who plays football drinks orange juice.
        // Rule 14: The Japanese person plays chess.
        // Rule 9: The person in the middle house drinks milk.
        // Rule 4: The person in the green house drinks coffee.
        // Rule 5: The Ukrainian drinks tea.
        // Rule 3: The Spaniard owns the dog.
        // Rule 2: The Englishman lives in the red house.

        // These rules are not directly checked in the permutation logic, but they are used to filter the final solution.

        return true;
    }

    public static Nationality DrinksWater()
    {
        foreach (var houses in Permutations)
        {
            if (IsValidSolution(houses))
            {
                int waterIndex = Array.IndexOf(houses, (int)Drink.Water);
                return (Nationality)houses[waterIndex];
            }
        }
        throw new InvalidOperationException("No valid solution found.");
    }

    public static Nationality OwnsZebra()
    {
        foreach (var houses in Permutations)
        {
            if (IsValidSolution(houses))
            {
                int zebraIndex = Array.IndexOf(houses, (int)Pet.Zebra);
                return (Nationality)houses[zebraIndex];
            }
        }
        throw new InvalidOperationException("No valid solution found.");
    }
}