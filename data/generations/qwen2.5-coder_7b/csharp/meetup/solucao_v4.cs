using System;

public class Meetup
{
    public Meetup(int month, int year)
    {
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        DateTime firstDayOfMonth = new DateTime(year, month, 1);
        int daysInMonth = DateTime.DaysInMonth(year, month);
        int firstDayOfWeekOfMonth = (int)firstDayOfMonth.DayOfWeek;

        int offset = (int)dayOfWeek - firstDayOfWeekOfMonth;
        if (offset < 0) offset += 7;

        DateTime targetDay = firstDayOfMonth.AddDays(offset);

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
                return targetDay.AddDays(28).AddDays(daysInMonth - targetDay.AddDays(28).Day);
            case Schedule.Teenth:
                while (targetDay.Day < 13)
                {
                    targetDay = targetDay.AddDays(1);
                }
                return targetDay;
            default:
                throw new ArgumentException("Invalid schedule");
        }
    }
}