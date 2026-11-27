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
        first_day_of_month = datetime(year, month, 1)
        if first_day_of_month.day < 13:
            first_teenth = first_day_of_month.replace(day=13)
        else:
            first_teenth = first_day_of_month.replace(day=20)
        while first_teenth.weekday() != days[day_of_week]:
            first_teenth += timedelta(days=1)
        return first_teenth

    if week == 'fifth':
        last_day_of_month = calendar.monthrange(year, month)[1]
        fifth_day = last_day_of_month - (last_day_of_month % 7) + days[day_of_week]
        if fifth_day > last_day_of_month:
            raise MeetupDayException("That day does not exist.")
        return datetime(year, month, fifth_day)

    weeks = {
        'first': 1,
        'second': 2,
        'third': 3,
        'fourth': 4,
        'last': -1
    }

    first_day_of_month = datetime(year, month, 1)
    days_in_month = calendar.monthrange(year, month)[1]
    start_day = first_day_of_month.weekday()
    target_day = days[day_of_week]

    if week == 'last':
        last_weekday = days_in_month - (days_in_month % 7) + target_day
        if last_weekday > days_in_month:
            raise MeetupDayException("That day does not exist.")
        return datetime(year, month, last_weekday)

    if start_day <= target_day:
        first_occurrence = start_day + (target_day - start_day)
    else:
        first_occurrence = 7 - (start_day - target_day) + target_day

    if week == 'first':
        return datetime(year, month, first_occurrence)
    elif week == 'second':
        return datetime(year, month, first_occurrence + 7)
    elif week == 'third':
        return datetime(year, month, first_occurrence + 14)
    elif week == 'fourth':
        return datetime(year, month, first_occurrence + 21)