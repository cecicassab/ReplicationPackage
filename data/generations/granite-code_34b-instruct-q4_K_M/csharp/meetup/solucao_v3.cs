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
        var date = new DateTime(_year, _month, 1);
        var daysForward = (int)dayOfWeek - (int)date.DayOfWeek;
        if (daysForward < 0)
            daysForward += 7;
        if (schedule == Schedule.Teenth)
            daysForward += 10;
        else if (schedule == Schedule.Last)
            daysForward += 14;
        else if (schedule == Schedule.First)
            daysForward += 7;
        else if (schedule == Schedule.Second)
            daysForward += 14;
        else if (schedule == Schedule.Third)
            daysForward += 21;
        else if (schedule == Schedule.Fourth)
            daysForward += 28;
        return date.AddDays(daysForward);
    }
}