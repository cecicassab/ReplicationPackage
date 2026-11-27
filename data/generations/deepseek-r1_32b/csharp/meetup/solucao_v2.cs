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
    private int month;
    private int year;

    public Meetup(int month, int year)
    {
        this.month = month;
        this.year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        switch (schedule)
        {
            case Schedule.First:
            case Schedule.Second:
            case Schedule.Third:
            case Schedule.Fourth:
                int target = 0;
                switch (schedule)
                {
                    case Schedule.First:
                        target = 1;
                        break;
                    case Schedule.Second:
                        target = 2;
                        break;
                    case Schedule.Third:
                        target = 3;
                        break;
                    case Schedule.Fourth:
                        target = 4;
                        break;
                }
                int count = 0;
                int daysInMonth = DateTime.DaysInMonth(year, month);
                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime current = new DateTime(year, month, day);
                    if (current.DayOfWeek == dayOfWeek)
                    {
                        count++;
                        if (count == target)
                        {
                            return current;
                        }
                    }
                }
                break;

            case Schedule.Last:
                int lastDay = DateTime.DaysInMonth(year, month);
                for (int day = lastDay; day >= 1; day--)
                {
                    DateTime current = new DateTime(year, month, day);
                    if (current.DayOfWeek == dayOfWeek)
                    {
                        return current;
                    }
                }
                break;

            case Schedule.Teenth:
                for (int day = 13; day <= 19; day++)
                {
                    DateTime current = new DateTime(year, month, day);
                    if (current.DayOfWeek == dayOfWeek)
                    {
                        return current;
                    }
                }
                break;
        }

        throw new InvalidOperationException("No such date found.");
    }
}