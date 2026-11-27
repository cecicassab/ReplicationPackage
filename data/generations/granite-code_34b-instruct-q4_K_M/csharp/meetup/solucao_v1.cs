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
        var firstDayOfNextMonth = firstDay.AddMonths(1);

        var teenth = new DateTime(_year, _month, 13);
        var teenthDay = teenth.DayOfWeek;

        var day = 0;

        switch (schedule)
        {
            case Schedule.Teenth:
                if (teenthDay != dayOfWeek)
                    throw new ArgumentException("There is no teenth " + dayOfWeek + " in the month " + _month);
                return teenth;
            case Schedule.First:
                day = 1;
                break;
            case Schedule.Second:
                day = 8;
                break;
            case Schedule.Third:
                day = 15;
                break;
            case Schedule.Fourth:
                day = 22;
                break;
            case Schedule.Last:
                day = DateTime.DaysInMonth(_year, _month);
                break;
            default:
                throw new ArgumentException("Invalid schedule");
        }

        var meetupDate = new DateTime(_year, _month, day);
        if (meetupDate.DayOfWeek != dayOfWeek)
        {
            var daysAhead = (int)dayOfWeek - (int)meetupDate.DayOfWeek;
            if (daysAhead < 0)
                daysAhead += 7;
            meetupDate = meetupDate.AddDays(daysAhead);
        }

        if (meetupDate > firstDayOfNextMonth)
            throw new ArgumentException("There is no " + dayOfWeek + " " + schedule + " in the month " + _month);

        return meetupDate;
    }
}