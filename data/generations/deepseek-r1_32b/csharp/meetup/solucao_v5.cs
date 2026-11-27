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
    private int _month;
    private int _year;

    public Meetup(int month, int year)
    {
        _month = month;
        _year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        List<DateTime> dates = new List<DateTime>();
        int daysInMonth = DateTime.DaysInMonth(_year, _month);
        for (int day = 1; day <= daysInMonth; day++)
        {
            DateTime date = new DateTime(_year, _month, day);
            if (date.DayOfWeek == dayOfWeek)
            {
                dates.Add(date);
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
            case Schedule.Teenth:
                foreach (DateTime d in dates)
                {
                    if (d.Day >= 13 && d.Day <= 19)
                    {
                        return d;
                    }
                }
                throw new InvalidOperationException("No teenth date found.");
            default:
                throw new ArgumentOutOfRangeException(nameof(schedule));
        }
    }
}