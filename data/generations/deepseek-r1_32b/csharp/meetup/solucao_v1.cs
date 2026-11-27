using System;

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
        switch (schedule)
        {
            case Schedule.First:
            case Schedule.Second:
            case Schedule.Third:
            case Schedule.Fourth:
                {
                    DateTime firstDay = new DateTime(year, month, 1);
                    while (firstDay.DayOfWeek != dayOfWeek)
                    {
                        firstDay = firstDay.AddDays(1);
                    }
                    int weeksToAdd = 0;
                    switch (schedule)
                    {
                        case Schedule.First:
                            weeksToAdd = 0;
                            break;
                        case Schedule.Second:
                            weeksToAdd = 1;
                            break;
                        case Schedule.Third:
                            weeksToAdd = 2;
                            break;
                        case Schedule.Fourth:
                            weeksToAdd = 3;
                            break;
                    }
                    return firstDay.AddDays(weeksToAdd * 7);
                }
            case Schedule.Last:
                {
                    int daysInMonth = DateTime.DaysInMonth(year, month);
                    DateTime lastDay = new DateTime(year, month, daysInMonth);
                    while (lastDay.DayOfWeek != dayOfWeek)
                    {
                        lastDay = lastDay.AddDays(-1);
                    }
                    return lastDay;
                }
            case Schedule.Teenth:
                {
                    int daysInMonth = DateTime.DaysInMonth(year, month);
                    for (int day = 13; day <= 19; day++)
                    {
                        if (day > daysInMonth)
                            continue;
                        DateTime candidate = new DateTime(year, month, day);
                        if (candidate.DayOfWeek == dayOfWeek)
                        {
                            return candidate;
                        }
                    }
                    throw new InvalidOperationException("No teenth day found.");
                }
            default:
                throw new ArgumentException("Invalid schedule");
        }
    }
}