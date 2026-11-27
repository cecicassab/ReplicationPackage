using System;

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
        var targetDay = GetTargetDay(dayOfWeek, schedule);
        var targetMonth = GetTargetMonth(schedule);

        var date = new DateTime(_year, targetMonth, 1);
        while (date.DayOfWeek != dayOfWeek)
        {
            date = date.AddDays(1);
        }

        if (date.Day > targetDay)
        {
            date = date.AddDays(-7);
        }

        return date;
    }

    private int GetTargetDay(DayOfWeek dayOfWeek, Schedule schedule)
    {
        return schedule switch
        {
            Schedule.Teenth => 13,
            Schedule.Last => DateTime.DaysInMonth(_year, _month),
            _ => (int)dayOfWeek + 7 * ((int)schedule - 1)
        };
    }

    private int GetTargetMonth(Schedule schedule)
    {
        return schedule switch
        {
            Schedule.Last => _month == 12 ? 1 : _month + 1,
            _ => _month
        };
    }
}