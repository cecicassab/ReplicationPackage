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
    private int _month;
    private int _year;

    public Meetup(int month, int year)
    {
        _month = month;
        _year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        int daysInMonth = DateTime.DaysInMonth(_year, _month);

        switch (schedule)
        {
            case Schedule.First:
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(_year, _month, day);
                    if (date.DayOfWeek == dayOfWeek)
                    {
                        return date;
                    }
                }
                break;

            case Schedule.Second:
                int count = 0;
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(_year, _month, day);
                    if (date.DayOfWeek == dayOfWeek)
                    {
                        count++;
                        if (count == 2)
                        {
                            return date;
                        }
                    }
                }
                break;

            case Schedule.Third:
                count = 0;
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(_year, _month, day);
                    if (date.DayOfWeek == dayOfWeek)
                    {
                        count++;
                        if (count == 3)
                        {
                            return date;
                        }
                    }
                }
                break;

            case Schedule.Fourth:
                count = 0;
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(_year, _month, day);
                    if (date.DayOfWeek == dayOfWeek)
                    {
                        count++;
                        if (count == 4)
                        {
                            return date;
                        }
                    }
                }
                break;

            case Schedule.Last:
                for (int day = daysInMonth; day >= 1; day--)
                {
                    DateTime date = new DateTime(_year, _month, day);
                    if (date.DayOfWeek == dayOfWeek)
                    {
                        return date;
                    }
                }
                break;

            case Schedule.Teenth:
                for (int day = 13; day <= 19; day++)
                {
                    DateTime date = new DateTime(_year, _month, day);
                    if (date.DayOfWeek == dayOfWeek)
                    {
                        return date;
                    }
                }
                break;

            default:
                throw new ArgumentException("Invalid schedule");
        }

        throw new InvalidOperationException("No such date found.");
    }
}