import calendar
from datetime import datetime, timedelta

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message

def meetup(year, month, week, day_of_week):
    days = {
        'Monday': 0,
        'Tuesday': 1,
        'Wednesday': 2,
        'Thursday': 3,
        'Friday': 4,
        'Saturday': 5,
        'Sunday': 6
    }

    if week == 'teenth':
        first_day, num_days = calendar.monthrange(year, month)
        for day in range(13, num_days + 1):
            if calendar.weekday(year, month, day) == days[day_of_week]:
                return datetime(year, month, day)
    elif week == 'fifth':
        first_day, num_days = calendar.monthrange(year, month)
        count = 0
        for day in range(1, num_days + 1):
            if calendar.weekday(year, month, day) == days[day_of_week]:
                count += 1
                if count == 5:
                    return datetime(year, month, day)
        raise MeetupDayException("That day does not exist.")
    else:
        first_day, num_days = calendar.monthrange(year, month)
        target_week = 0
        for day in range(1, num_days + 1):
            if calendar.weekday(year, month, day) == days[day_of_week]:
                target_week += 1
                if target_week == (['first', 'second', 'third', 'fourth', 'last'].index(week) + 1):
                    return datetime(year, month, day)
        raise MeetupDayException("That day does not exist.")