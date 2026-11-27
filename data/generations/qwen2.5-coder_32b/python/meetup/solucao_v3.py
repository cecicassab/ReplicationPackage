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

    weekdays = {
        'Monday': 0,
        'Tuesday': 1,
        'Wednesday': 2,
        'Thursday': 3,
        'Friday': 4,
        'Saturday': 5,
        'Sunday': 6
    }

    if day_of_week not in weekdays:
        raise MeetupDayException(f"Invalid day of the week: {day_of_week}")

    day_index = weekdays[day_of_week]
    month_calendar = calendar.monthcalendar(year, month)

    if week == 'teenth':
        for day in month_calendar[1:4]:  # Days 13-19
            if day[day_index] != 0:
                return date(year, month, day[day_index])
    elif week == 'first':
        for day in month_calendar:
            if day[day_index] != 0:
                return date(year, month, day[day_index])
    elif week == 'second':
        count = 0
        for day in month_calendar:
            if day[day_index] != 0:
                count += 1
                if count == 2:
                    return date(year, month, day[day_index])
    elif week == 'third':
        count = 0
        for day in month_calendar:
            if day[day_index] != 0:
                count += 1
                if count == 3:
                    return date(year, month, day[day_index])
    elif week == 'fourth':
        count = 0
        for day in month_calendar:
            if day[day_index] != 0:
                count += 1
                if count == 4:
                    return date(year, month, day[day_index])
    elif week == 'fifth':
        count = 0
        for day in month_calendar:
            if day[day_index] != 0:
                count += 1
                if count == 5:
                    return date(year, month, day[day_index])
        raise MeetupDayException(f"There is no fifth {day_of_week} in {month}/{year}")
    elif week == 'last':
        last_day = None
        for day in month_calendar:
            if day[day_index] != 0:
                last_day = day[day_index]
        if last_day is not None:
            return date(year, month, last_day)
        raise MeetupDayException(f"No {day_of_week} found in {month}/{year}")
    else:
        raise MeetupDayException(f"Invalid week descriptor: {week}")