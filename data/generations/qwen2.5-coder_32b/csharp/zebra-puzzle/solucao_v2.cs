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

        var permutations = Permutations<Color>(Enum.GetValues(typeof(Color)).Cast<Color>().ToList());
        var solutions = from color in permutations
                        where color[1] == Color.Green && color[0] == Color.Ivory
                        select new { houses, color };

        solutions = from s in solutions
                    let nationalities = Permutations<Nationality>(Enum.GetValues(typeof(Nationality)).Cast<Nationality>().ToList())
                    where nationalities[0] == Nationality.Norwegian
                    select new { s.houses, s.color, nationalities };

        solutions = from s in solutions
                    let drinks = Permutations<Drink>(Enum.GetValues(typeof(Drink)).Cast<Drink>().ToList())
                    where drinks[2] == Drink.Milk
                    select new { s.houses, s.color, s.nationalities, drinks };

        solutions = from s in solutions
                    let pets = Permutations<Pet>(Enum.GetValues(typeof(Pet)).Cast<Pet>().ToList())
                    select new { s.houses, s.color, s.nationalities, s.drinks, pets };

        solutions = from s in solutions
                    let smokes = Permutations<Smoke>(Enum.GetValues(typeof(Smoke)).Cast<Smoke>().ToList())
                    select new { s.houses, s.color, s.nationalities, s.drinks, s.pets, smokes };

        solutions = from s in solutions
                    select new
                    {
                        s.houses,
                        s.color,
                        s.nationalities,
                        s.drinks,
                        s.pets,
                        s.smokes,
                        valid = s.houses.Zip(s.color, (h, c) => { h.Color = c; return h; })
                            .Zip(s.nationalities, (h, n) => { h.Nationality = n; return h; })
                            .Zip(s.drinks, (h, d) => { h.Drink = d; return h; })
                            .Zip(s.pets, (h, p) => { h.Pet = p; return h; })
                            .Zip(s.smokes, (h, sm) => { h.Smoke = sm; return h; })
                            .All(h => h.IsValid())
                    };

        return solutions
            .Where(s => s.valid)
            .SelectMany(s => s.houses)
            .ToList();
    }

    private static IEnumerable<IEnumerable<T>> Permutations<T>(List<T> list)
    {
        if (list.Count == 1)
            return new List<IEnumerable<T>> { list };

        var result = new List<IEnumerable<T>>();
        for (int i = 0; i < list.Count; i++)
        {
            var remaining = list.Where((e, index) => index != i).ToList();
            var remainingPermutations = Permutations(remaining);
            result.AddRange(remainingPermutations.Select(p => new List<T> { list[i] }.Concat(p)));
        }
        return result;
    }

    private class House
    {
        public int Position { get; set; }
        public Color Color { get; set; }
        public Nationality Nationality { get; set; }
        public Drink Drink { get; set; }
        public Pet Pet { get; set; }
        public Smoke Smoke { get; set; }

        public bool IsValid()
        {
            if (Nationality == Nationality.Englishman && Color != Color.Red) return false;
            if (Nationality == Nationality.Spaniard && Pet != Pet.Dog) return false;
            if (Color == Color.Green && Drink != Drink.Coffee) return false;
            if (Nationality == Nationality.Ukrainian && Drink != Drink.Tea) return false;
            if (Nationality == Nationality.Norwegian && Position != 0) return false;
            if (Math.Abs(Position - houses.First(h => h.Pet == Pet.Fox).Position) != 1) return false;
            if (Math.Abs(Position - houses.First(h => h.Pet == Pet.Horse).Position) != 1) return false;
            if (Smoke == Smoke.OldGold && Pet != Pet.Snails) return false;
            if (Color == Color.Yellow && Smoke != Smoke.Kools) return false;
            if (Drink == Drink.OrangeJuice && Smoke != Smoke.LuckyStrike) return false;
            if (Smoke == Smoke.Parliaments && Nationality != Nationality.Japanese) return false;
            if (Math.Abs(Position - houses.First(h => h.Color == Color.Blue).Position) != 1) return false;
            return true;
        }

        private static List<House> houses = Enumerable.Range(0, 5).Select(i => new House { Position = i }).ToList();
    }
}