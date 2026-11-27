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
                // Start from the last day of the month and work backwards
                targetDate = new DateTime(_firstDayOfMonth.Year, _firstDayOfMonth.Month, DateTime.DaysInMonth(_firstDayOfMonth.Year, _firstDayOfMonth.Month));
                while (targetDate.DayOfWeek != dayOfWeek)
                {
                    targetDate = targetDate.AddDays(-1);
                }
                return targetDate;
            case Schedule.Teenth:
                return targetDate.AddDays((13 - (int)targetDate.DayOfWeek) % 7);
            default:
                throw new ArgumentOutOfRangeException(nameof(schedule), schedule, null);
        }
    }
}