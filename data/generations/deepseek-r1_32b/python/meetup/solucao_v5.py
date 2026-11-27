import calendar
from datetime import date

class MeetupDayException(ValueError):
    def __init__(self, message):
        self.message = message
        super().__init__(message)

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

    try:
        target_weekday = days[day_of_week]
    except KeyError:
        raise MeetupDayException("That day does not exist.")

    last_day = calendar.monthrange(year, month)[1]

    dates_list = []
    for day in range(1, last_day + 1):
        d = date(year, month, day)
        if d.weekday() == target_weekday:
            dates_list.append(d)

    if week == 'first':
        if len(dates_list) < 1:
            raise MeetupDayException("That day does not exist.")
        return dates_list[0]
    elif week == 'second':
        if len(dates_list) < 2:
            raise MeetupDayException("That day does not exist.")
        return dates_list[1]
    elif week == 'third':
        if len(dates_list) < 3:
            raise MeetupDayException("That day does not exist.")
        return dates_list[2]
    elif week == 'fourth':
        if len(dates_list) < 4:
            raise MeetupDayException("That day does not exist.")
        return dates_list[3]
    elif week == 'fifth':
        if len(dates_list) < 5:
            raise MeetupDayException("That day does not exist.")
        return dates_list[4]
    elif week == 'last':
        return dates_list[-1]
    elif week == 'teenth':
        for d in dates_list:
            if 13 <= d.day <= 19:
                return d
        raise MeetupDayException("That day does not exist.")
    else:
        raise MeetupDayException("That day does not exist.")