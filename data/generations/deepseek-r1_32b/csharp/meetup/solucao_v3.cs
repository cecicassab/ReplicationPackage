using System;
using System.Collections.Generic;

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
    private int _year;
    private int _month;

    public Meetup(int year, int month)
    {
        _year = year;
        _month = month;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        if (schedule == Schedule.Teenth)
        {
            int daysInMonth = DateTime.DaysInMonth(_year, _month);
            for (int day = 13; day <= 19; day++)
            {
                if (day > daysInMonth)
                    continue;
                DateTime candidate = new DateTime(_year, _month, day);
                if (candidate.DayOfWeek == dayOfWeek)
                {
                    return candidate;
                }
            }
            throw new ArgumentException("No such date exists.");
        }
        else
        {
            List<DateTime> dates = new List<DateTime>();
            int daysInMonth = DateTime.DaysInMonth(_year, _month);
            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime current = new DateTime(_year, _month, day);
                if (current.DayOfWeek == dayOfWeek)
                {
                    dates.Add(current);
                }
            }
            switch (schedule)
            {
                case Schedule.First:
                    return dates[0];
                case Schedule.Second:
                    return dates[1];
                case Schedule.Third:
                    return dates[2];
                case Schedule.Fourth:
                    return dates[3];
                case Schedule.Last:
                    return dates[dates.Count - 1];
                default:
                    throw new ArgumentException("Invalid schedule");
            }
        }
    }
}