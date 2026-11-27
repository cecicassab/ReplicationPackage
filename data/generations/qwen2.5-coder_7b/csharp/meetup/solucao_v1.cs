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
        int dayOfWeekValue = (int)dayOfWeek;
        int firstDayOfWeekValue = (int)firstDayOfMonth.DayOfWeek;

        int offset = (dayOfWeekValue - firstDayOfWeekValue + 7) % 7;

        if (schedule == Schedule.Teenth)
        {
            for (int i = 13; i <= daysInMonth; i += 7)
            {
                if (new DateTime(year, month, i).DayOfWeek == dayOfWeek)
                {
                    return new DateTime(year, month, i);
                }
            }
        }
        else if (schedule == Schedule.First)
        {
            return new DateTime(year, month, 1 + offset);
        }
        else if (schedule == Schedule.Second)
        {
            return new DateTime(year, month, 8 + offset);
        }
        else if (schedule == Schedule.Third)
        {
            return new DateTime(year, month, 15 + offset);
        }
        else if (schedule == Schedule.Fourth)
        {
            return new DateTime(year, month, 22 + offset);
        }
        else if (schedule == Schedule.Last)
        {
            for (int i = daysInMonth; i >= 1; i -= 7)
            {
                if (new DateTime(year, month, i).DayOfWeek == dayOfWeek)
                {
                    return new DateTime(year, month, i);
                }
            }
        }

        throw new ArgumentException("Invalid schedule");
    }
}