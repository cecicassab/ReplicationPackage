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
    public Meetup(int month, int year)
    {
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        DateTime firstDayOfMonth = new DateTime(Year, Month, 1);
        DateTime targetDay = firstDayOfMonth.AddDays((int)dayOfWeek - (int)firstDayOfMonth.DayOfWeek);

        switch (schedule)
        {
            case Schedule.First:
                return targetDay;
            case Schedule.Second:
                return targetDay.AddDays(7);
            case Schedule.Third:
                return targetDay.AddDays(14);
            case Schedule.Fourth:
                return targetDay.AddDays(21);
            case Schedule.Last:
                while (targetDay.Month == Month)
                {
                    targetDay = targetDay.AddDays(7);
                }
                return targetDay.AddDays(-7);
            case Schedule.Teenth:
                return targetDay.AddDays(13 - (int)targetDay.Day);
            default:
                throw new ArgumentException("Invalid schedule value.");
        }
    }
}