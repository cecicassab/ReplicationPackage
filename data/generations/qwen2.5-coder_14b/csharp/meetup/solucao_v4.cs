using System;
using System.Globalization;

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
        DateTime firstDayOfMonth = new DateTime(_year, _month, 1);
        int daysInMonth = DateTime.DaysInMonth(_year, _month);

        switch (schedule)
        {
            case Schedule.Teenth:
                for (int day = 13; day <= 19; day++)
                {
                    if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                    {
                        return new DateTime(_year, _month, day);
                    }
                }
                break;
            case Schedule.First:
                return FindWeekdayInMonth(firstDayOfMonth, dayOfWeek, 1);
            case Schedule.Second:
                return FindWeekdayInMonth(firstDayOfMonth, dayOfWeek, 2);
            case Schedule.Third:
                return FindWeekdayInMonth(firstDayOfMonth, dayOfWeek, 3);
            case Schedule.Fourth:
                return FindWeekdayInMonth(firstDayOfMonth, dayOfWeek, 4);
            case Schedule.Last:
                return FindLastWeekdayInMonth(firstDayOfMonth, dayOfWeek, daysInMonth);
        }

        throw new ArgumentException("Invalid schedule.");
    }

    private DateTime FindWeekdayInMonth(DateTime firstDayOfMonth, DayOfWeek dayOfWeek, int occurrence)
    {
        int count = 0;
        for (int day = 1; day <= DateTime.DaysInMonth(_year, _month); day++)
        {
            DateTime currentDate = new DateTime(_year, _month, day);
            if (currentDate.DayOfWeek == dayOfWeek)
            {
                count++;
                if (count == occurrence)
                {
                    return currentDate;
                }
            }
        }
        throw new ArgumentException("Weekday not found.");
    }

    private DateTime FindLastWeekdayInMonth(DateTime firstDayOfMonth, DayOfWeek dayOfWeek, int daysInMonth)
    {
        for (int day = daysInMonth; day >= 1; day--)
        {
            DateTime currentDate = new DateTime(_year, _month, day);
            if (currentDate.DayOfWeek == dayOfWeek)
            {
                return currentDate;
            }
        }
        throw new ArgumentException("Weekday not found.");
    }
}