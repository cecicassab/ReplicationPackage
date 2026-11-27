from datetime import datetime, timedelta

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message

def meetup(year, month, week, day_of_week):
    meetup_day = datetime(year, month, 1)
    while meetup_day.weekday() != 0:
        meetup_day += timedelta(days=1)
    if week == 'first':
        meetup_day += timedelta(days=7)
    elif week == 'second':
        meetup_day += timedelta(days=14)
    elif week == 'third':
        meetup_day += timedelta(days=21)
    elif week == 'fourth':
        meetup_day += timedelta(days=28)
    elif week == 'last':
        meetup_day += timedelta(days=35)
    elif week == 'teenth':
        meetup_day += timedelta(days=13)
    elif week == 'fifth':
        meetup_day += timedelta(days=35)
    else:
        raise MeetupDayException("That day does not exist.")
    if meetup_day.weekday() != day_of_week:
        raise MeetupDayException("That day does not exist.")
    return meetup_day.strftime("%m/%d/%Y")