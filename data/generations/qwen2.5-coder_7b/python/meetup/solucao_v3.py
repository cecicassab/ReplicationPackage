from datetime import datetime, timedelta
from calendar import monthrange

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message

def meetup(year, month, week, day_of_week):
    days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"]
    day_index = days.index(day_of_week)
    
    if week == "teenth":
        for day in range(13, 20):
            if datetime(year, month, day).weekday() == day_index:
                return datetime(year, month, day)
    elif week == "last":
        for day in range(monthrange(year, month)[1], 0, -1):
            if datetime(year, month, day).weekday() == day_index:
                return datetime(year, month, day)
    else:
        start_day = 1 + (week - 1) * 7
        end_day = start_day + 6
        for day in range(start_day, end_day + 1):
            if datetime(year, month, day).weekday() == day_index:
                return datetime(year, month, day)
    
    raise MeetupDayException(f"There is no {week} {day_of_week} in {month}/{year}")