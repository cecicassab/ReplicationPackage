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

        int startDay = (firstDayOfWeekOfMonth > (int)dayOfWeek) ? (int)dayOfWeek - firstDayOfWeekOfMonth + 7 : (int)dayOfWeek - firstDayOfWeekOfMonth;

        for (int i = 0; i < daysInMonth; i++)
        {
            DateTime date = firstDayOfMonth.AddDays(startDay + i);
            if (date.DayOfWeek == dayOfWeek)
            {
                switch (schedule)
                {
                    case Schedule.First:
                        return date;
                    case Schedule.Second:
                        if (i >= 7) return date;
                        break;
                    case Schedule.Third:
                        if (i >= 14) return date;
                        break;
                    case Schedule.Fourth:
                        if (i >= 21) return date;
                        break;
                    case Schedule.Last:
                        if (i >= 28) return date;
                        break;
                    case Schedule.Teenth:
                        if (date.Day >= 13 && date.Day <= 19) return date;
                        break;
                }
            }
        }

        throw new ArgumentException("No valid date found for the given schedule.");
    }
}