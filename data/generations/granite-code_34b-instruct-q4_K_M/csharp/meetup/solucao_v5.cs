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
        var difference = dayOfWeek - firstDayOfWeek;
        var offset = 0;

        if (difference < 0)
        {
            difference += 7;
        }

        switch (schedule)
        {
            case Schedule.Teenth:
                offset = 13;
                break;
            case Schedule.Last:
                offset = -6;
                break;
            default:
                offset = (int)schedule + 1;
                break;
        }

        return firstDay.AddDays(difference + (7 * offset));
    }
}