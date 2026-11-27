import calendar
from datetime import datetime, timedelta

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
        first_day = datetime(year, month, 1)
        if first_day.day < 13:
            first_day += timedelta(days=14)
        else:
            first_day += timedelta(days=7)
        while first_day.month == month:
            if first_day.weekday() == day_index:
                return first_day
            first_day += timedelta(days=1)
        raise MeetupDayException("That day does not exist.")
    
    if week == "last":
        last_day = datetime(year, month, calendar.monthrange(year, month)[1])
        while last_day.month == month:
            if last_day.weekday() == day_index:
                return last_day
            last_day -= timedelta(days=1)
        raise MeetupDayException("That day does not exist.")
    
    if week in ["first", "second", "third", "fourth", "fifth"]:
        if week == "first":
            start_day = 1
        elif week == "second":
            start_day = 8
        elif week == "third":
            start_day = 15
        elif week == "fourth":
            start_day = 22
        elif week == "fifth":
            start_day = 29
        
        for day in range(start_day, start_day + 7):
            if day > calendar.monthrange(year, month)[1]:
                raise MeetupDayException("That day does not exist.")
            if datetime(year, month, day).weekday() == day_index:
                return datetime(year, month, day)
    
    raise MeetupDayException("That day does not exist.")