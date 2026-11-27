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
    private readonly DateTime _firstDayOfMonth;

    public Meetup(int month, int year)
    {
        _firstDayOfMonth = new DateTime(year, month, 1);
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        DateTime targetDate = _firstDayOfMonth;

        // Find the first occurrence of the desired weekday
        while (targetDate.DayOfWeek != dayOfWeek)
        {
            targetDate = targetDate.AddDays(1);
        }

        switch (schedule)
        {
            case Schedule.First:
                return targetDate;
            case Schedule.Second:
                return targetDate.AddDays(7);
            case Schedule.Third:
                return targetDate.AddDays(14);
            case Schedule.Fourth:
                return targetDate.AddDays(21);
            case Schedule.Last:
                // Find the last occurrence of the weekday in the month
                while (targetDate.Month == _firstDayOfMonth.Month)
                {
                    targetDate = targetDate.AddDays(7);
                }
                return targetDate.AddDays(-7);
            case Schedule.Teenth:
                // Find the teenth occurrence of the weekday
                while (targetDate.Day < 13)
                {
                    targetDate = targetDate.AddDays(1);
                }
                return targetDate;
            default:
                throw new ArgumentException("Invalid schedule value.");
        }
    }
}