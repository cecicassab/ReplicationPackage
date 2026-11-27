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
        var houses = Enumerable.Range(0, 5).ToArray();
        var solutions = from h in houses
                        from c in houses
                        from i in houses
                        from y in houses
                        from b in houses
                        where Different(h, c, i, y, b)
                        from e in houses
                        from s in houses
                        from u in houses
                        from j in houses
                        from n in houses
                        where Different(e, s, u, j, n)
                        from d in houses
                        from sn in houses
                        from f in houses
                        from ho in houses
                        from z in houses
                        where Different(d, sn, f, ho, z)
                        from co in houses
                        from t in houses
                        from m in houses
                        from oj in houses
                        from w in houses
                        where Different(co, t, m, oj, w)
                        from og in houses
                        from k in houses
                        from cf in houses
                        from ls in houses
                        from p in houses
                        where Different(og, k, cf, ls, p)
                        where e == h
                        where s == d
                        where g == co
                        where u == t
                        where g == i + 1
                        where y == m
                        where n == 0
                        where Math.Abs(r - f) == 1
                        where Math.Abs(y - ho) == 1
                        where ls == oj
                        where j == p
                        where Math.Abs(n - b) == 1
                        select new { Nationality = n, Drink = m, Pet = z };

        var solution = solutions.First();
        return solution.Nationality == n ? Nationality.Norwegian : solution.Nationality == s ? Nationality.Spaniard : solution.Nationality == u ? Nationality.Ukrainian : solution.Nationality == j ? Nationality.Japanese : Nationality.Englishman;
    }

    public static Nationality OwnsZebra()
    {
        var houses = Enumerable.Range(0, 5).ToArray();
        var solutions = from h in houses
                        from c in houses
                        from i in houses
                        from y in houses
                        from b in houses
                        where Different(h, c, i, y, b)
                        from e in houses
                        from s in houses
                        from u in houses
                        from j in houses
                        from n in houses
                        where Different(e, s, u, j, n)
                        from d in houses
                        from sn in houses
                        from f in houses
                        from ho in houses
                        from z in houses
                        where Different(d, sn, f, ho, z)
                        from co in houses
                        from t in houses
                        from m in houses
                        from oj in houses
                        from w in houses
                        where Different(co, t, m, oj, w)
                        from og in houses
                        from k in houses
                        from cf in houses
                        from ls in houses
                        from p in houses
                        where Different(og, k, cf, ls, p)
                        where e == h
                        where s == d
                        where g == co
                        where u == t
                        where g == i + 1
                        where y == m
                        where n == 0
                        where Math.Abs(r - f) == 1
                        where Math.Abs(y - ho) == 1
                        where ls == oj
                        where j == p
                        where Math.Abs(n - b) == 1
                        select new { Nationality = n, Drink = m, Pet = z };

        var solution = solutions.First();
        return solution.Pet == z ? solution.Nationality == n ? Nationality.Norwegian : solution.Nationality == s ? Nationality.Spaniard : solution.Nationality == u ? Nationality.Ukrainian : solution.Nationality == j ? Nationality.Japanese : Nationality.Englishman : Nationality.Norwegian;
    }

    private static bool Different(params int[] values)
    {
        return values.Distinct().Count() == values.Length;
    }
}