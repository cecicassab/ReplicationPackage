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
        DateTime startDate = new DateTime(_year, _month, 1);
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
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                    {
                        return new DateTime(_year, _month, day);
                    }
                }
                break;
            case Schedule.Second:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                    {
                        int count = 1;
                        while (count < 2)
                        {
                            day++;
                            if (day > daysInMonth) break;
                            if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                            {
                                count++;
                            }
                        }
                        if (count == 2)
                        {
                            return new DateTime(_year, _month, day);
                        }
                    }
                }
                break;
            case Schedule.Third:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                    {
                        int count = 1;
                        while (count < 3)
                        {
                            day++;
                            if (day > daysInMonth) break;
                            if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                            {
                                count++;
                            }
                        }
                        if (count == 3)
                        {
                            return new DateTime(_year, _month, day);
                        }
                    }
                }
                break;
            case Schedule.Fourth:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                    {
                        int count = 1;
                        while (count < 4)
                        {
                            day++;
                            if (day > daysInMonth) break;
                            if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                            {
                                count++;
                            }
                        }
                        if (count == 4)
                        {
                            return new DateTime(_year, _month, day);
                        }
                    }
                }
                break;
            case Schedule.Last:
                for (int day = daysInMonth; day >= 1; day--)
                {
                    if (new DateTime(_year, _month, day).DayOfWeek == dayOfWeek)
                    {
                        return new DateTime(_year, _month, day);
                    }
                }
                break;
        }

        throw new InvalidOperationException("Could not find the specified meetup day.");
    }
}