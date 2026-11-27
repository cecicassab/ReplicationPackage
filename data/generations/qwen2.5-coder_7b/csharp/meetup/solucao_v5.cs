using System;
using System.Globalization;

public class Meetup
{
    public Meetup(int month, int year)
    {
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        DateTime firstDayOfMonth = new DateTime(year, month, 1);
        int daysInMonth = DateTime.DaysInMonth(year, month);
        int startDayOfWeek = (int)firstDayOfMonth.DayOfWeek;

        int targetDay = (int)dayOfWeek;
        int offset = targetDay - startDayOfWeek;
        if (offset < 0) offset += 7;

        DateTime firstTargetDay = firstDayOfMonth.AddDays(offset);

        switch (schedule)
        {
            case Schedule.First:
                return firstTargetDay;
            case Schedule.Second:
                return firstTargetDay.AddDays(7);
            case Schedule.Third:
                return firstTargetDay.AddDays(14);
            case Schedule.Fourth:
                return firstTargetDay.AddDays(21);
            case Schedule.Last:
                DateTime lastDayOfMonth = new DateTime(year, month, daysInMonth);
                int lastDayOfWeek = (int)lastDayOfMonth.DayOfWeek;
                int lastOffset = targetDay - lastDayOfWeek;
                if (lastOffset < 0) lastOffset += 7;
                return lastDayOfMonth.AddDays(-lastOffset);
            case Schedule.Teenth:
                for (int i = 13; i <= 19; i++)
                {
                    DateTime date = new DateTime(year, month, i);
                    if (date.DayOfWeek == dayOfWeek)
                    {
                        return date;
                    }
                }
                throw new InvalidOperationException("No teenth day found.");
            default:
                throw new ArgumentException("Invalid schedule.");
        }
    }
}