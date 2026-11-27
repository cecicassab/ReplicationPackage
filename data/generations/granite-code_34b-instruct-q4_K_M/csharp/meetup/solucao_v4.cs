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
        var firstDay = new DateTime(_year, _month, 1);
        var firstDayOfWeek = firstDay.DayOfWeek;
        var difference = (int)dayOfWeek - (int)firstDayOfWeek;
        if (difference < 0)
        {
            difference += 7;
        }
        if (schedule == Schedule.Teenth)
        {
            difference += 10;
        }
        else if (schedule == Schedule.Last)
        {
            difference += 28 - 7 * 3;
        }
        else
        {
            difference += 7 * ((int)schedule - 1);
        }
        return firstDay.AddDays(difference);
    }
}