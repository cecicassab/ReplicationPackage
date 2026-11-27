# subclassing the built-in ValueError to create MeetupDayException
class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message
        super().__init__(self.message)

def meetup(year, month, week, day_of_week):
    import calendar
    from datetime import date, timedelta

    # Mapping of day names to weekday numbers
    days = {
        'Monday': 0,
        'Tuesday': 1,
        'Wednesday': 2,
        'Thursday': 3,
        'Friday': 4,
        'Saturday': 5,
        'Sunday': 6
    }

    if day_of_week not in days:
        raise MeetupDayException(f"Invalid day of the week: {day_of_week}")

    day_number = days[day_of_week]
    cal = calendar.Calendar()
    month_days = list(cal.itermonthdays2(year, month))

    # Filter days that match the requested weekday
    matching_days = [day for day, weekday in month_days if weekday == day_number and day != 0]

    if week == 'first':
        return date(year, month, matching_days[0])
    elif week == 'second':
        return date(year, month, matching_days[1])
    elif week == 'third':
        return date(year, month, matching_days[2])
    elif week == 'fourth':
        return date(year, month, matching_days[3])
    elif week == 'fifth':
        if len(matching_days) < 5:
            raise MeetupDayException(f"There is no fifth {day_of_week} in {month}/{year}")
        return date(year, month, matching_days[4])
    elif week == 'last':
        return date(year, month, matching_days[-1])
    elif week == 'teenth':
        teenth_days = [day for day in matching_days if 13 <= day <= 19]
        if not teenth_days:
            raise MeetupDayException(f"No teenth {day_of_week} in {month}/{year}")
        return date(year, month, teenth_days[0])
    else:
        raise MeetupDayException(f"Invalid week descriptor: {week}")