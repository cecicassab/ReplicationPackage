using System;
using System.Collections.Generic;
using System.Linq;

public enum Schedule
{
    Teenth,
    First,
    Second,
    Third,
    Fourth,
    Last
}

public class Meetup
{
    private readonly int _month;
    private readonly int _year;

    public Meetup(int month, int year)
    {
        _month = month;
        _year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        var daysInMonth = DateTime.DaysInMonth(_year, _month);
        var dates = Enumerable.Range(1, daysInMonth)
                              .Select(day => new DateTime(_year, _month, day))
                              .Where(date => date.DayOfWeek == dayOfWeek)
                              .ToList();

        switch (schedule)
        {
            case Schedule.First:
                return dates.First();
            case Schedule.Second:
                return dates.Skip(1).First();
            case Schedule.Third:
                return dates.Skip(2).First();
            case Schedule.Fourth:
                return dates.Skip(3).First();
            case Schedule.Last:
                return dates.Last();
            case Schedule.Teenth:
                return dates.First(date => date.Day >= 13 && date.Day <= 19);
            default:
                throw new ArgumentException("Invalid schedule");
        }
    }
}