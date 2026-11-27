from datetime import date
import calendar

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date."""
    def __init__(self, message):
        self.message = message

def meetup(year, month, week, day_of_week):
    day_map = {
        'Monday': 0,
        'Tuesday': 1,
        'Wednesday': 2,
        'Thursday': 3,
        'Friday': 4,
        'Saturday': 5,
        'Sunday': 6
    }
    target_day = day_map.get(day_of_week)
    if target_day is None:
        raise MeetupDayException("That day does not exist.")
    
    last_day = calendar.monthrange(year, month)[1]
    dates = []
    for day in range(1, last_day + 1):
        d = date(year, month, day)
        if d.weekday() == target_day:
            dates.append(d)
    
    if not dates:
        raise MeetupDayException("That day does not exist.")
    
    if week == 'first':
        return dates[0]
    elif week == 'second':
        if len(dates) < 2:
            raise MeetupDayException("That day does not exist.")
        return dates[1]
    elif week == 'third':
        if len(dates) < 3:
            raise MeetupDayException("That day does not exist.")
        return dates[2]
    elif week == 'fourth':
        if len(dates) < 4:
            raise MeetupDayException("That day does not exist.")
        return dates[3]
    elif week == 'fifth':
        if len(dates) < 5:
            raise MeetupDayException("That day does not exist.")
        return dates[4]
    elif week == 'last':
        return dates[-1]
    elif week == 'teenth':
        for d in dates:
            if 13 <= d.day <= 19:
                return d
        raise MeetupDayException("That day does not exist.")
    else:
        raise MeetupDayException("That day does not exist.")