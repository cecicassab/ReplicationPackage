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
    else:
        first_day, num_days = calendar.monthrange(year, month)
        target_weekday = days[day_of_week]
        start_day = (first_day + target_weekday) % 7
        if week == 'first':
            day = start_day + 7 * (1 - (start_day // 7))
        elif week == 'second':
            day = start_day + 7 * (2 - (start_day // 7))
        elif week == 'third':
            day = start_day + 7 * (3 - (start_day // 7))
        elif week == 'fourth':
            day = start_day + 7 * (4 - (start_day // 7))
        elif week == 'last':
            day = start_day + 7 * (5 - (start_day // 7))
        elif week == 'fifth':
            day = start_day + 7 * (6 - (start_day // 7))
            if day >= num_days:
                raise MeetupDayException("That day does not exist.")
        else:
            raise MeetupDayException("Invalid week descriptor.")
        
        return datetime(year, month, day)