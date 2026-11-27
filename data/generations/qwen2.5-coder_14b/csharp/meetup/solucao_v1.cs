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
    private int month;
    private int year;

    public Meetup(int month, int year)
    {
        this.month = month;
        this.year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        DateTime firstDayOfMonth = new DateTime(year, month, 1);
        int daysInMonth = DateTime.DaysInMonth(year, month);

        switch (schedule)
        {
            case Schedule.Teenth:
                for (int day = 13; day <= 19; day++)
                {
                    if (new DateTime(year, month, day).DayOfWeek == dayOfWeek)
                    {
                        return new DateTime(year, month, day);
                    }
                }
                break;
            case Schedule.First:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(year, month, day).DayOfWeek == dayOfWeek)
                    {
                        return new DateTime(year, month, day);
                    }
                }
                break;
            case Schedule.Second:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(year, month, day).DayOfWeek == dayOfWeek)
                    {
                        DateTime firstOccurrence = new DateTime(year, month, day);
                        for (int i = day + 1; i <= daysInMonth; i++)
                        {
                            if (new DateTime(year, month, i).DayOfWeek == dayOfWeek)
                            {
                                return new DateTime(year, month, i);
                            }
                        }
                        return firstOccurrence;
                    }
                }
                break;
            case Schedule.Third:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(year, month, day).DayOfWeek == dayOfWeek)
                    {
                        DateTime firstOccurrence = new DateTime(year, month, day);
                        for (int i = day + 1; i <= daysInMonth; i++)
                        {
                            if (new DateTime(year, month, i).DayOfWeek == dayOfWeek)
                            {
                                DateTime secondOccurrence = new DateTime(year, month, i);
                                for (int j = i + 1; j <= daysInMonth; j++)
                                {
                                    if (new DateTime(year, month, j).DayOfWeek == dayOfWeek)
                                    {
                                        return new DateTime(year, month, j);
                                    }
                                }
                                return secondOccurrence;
                            }
                        }
                        return firstOccurrence;
                    }
                }
                break;
            case Schedule.Fourth:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    if (new DateTime(year, month, day).DayOfWeek == dayOfWeek)
                    {
                        DateTime firstOccurrence = new DateTime(year, month, day);
                        for (int i = day + 1; i <= daysInMonth; i++)
                        {
                            if (new DateTime(year, month, i).DayOfWeek == dayOfWeek)
                            {
                                DateTime secondOccurrence = new DateTime(year, month, i);
                                for (int j = i + 1; j <= daysInMonth; j++)
                                {
                                    if (new DateTime(year, month, j).DayOfWeek == dayOfWeek)
                                    {
                                        DateTime thirdOccurrence = new DateTime(year, month, j);
                                        for (int k = j + 1; k <= daysInMonth; k++)
                                        {
                                            if (new DateTime(year, month, k).DayOfWeek == dayOfWeek)
                                            {
                                                return new DateTime(year, month, k);
                                            }
                                        }
                                        return thirdOccurrence;
                                    }
                                }
                                return secondOccurrence;
                            }
                        }
                        return firstOccurrence;
                    }
                }
                break;
            case Schedule.Last:
                for (int day = daysInMonth; day >= 1; day--)
                {
                    if (new DateTime(year, month, day).DayOfWeek == dayOfWeek)
                    {
                        return new DateTime(year, month, day);
                    }
                }
                break;
        }

        throw new InvalidOperationException("Invalid schedule or day of week.");
    }
}