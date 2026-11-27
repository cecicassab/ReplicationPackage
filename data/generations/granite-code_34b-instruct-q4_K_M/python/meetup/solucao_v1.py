from datetime import date, timedelta

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message

def meetup(year, month, week, day_of_week):
    if week not in ['first', 'second', 'third', 'fourth', 'last', 'teenth', 'fifth']:
        raise MeetupDayException("That week does not exist.")
    if week == 'teenth':
        if day_of_week == 'Sunday':
            return date(year, month, 13)
        elif day_of_week == 'Monday':
            return date(year, month, 14)
        elif day_of_week == 'Tuesday':
            return date(year, month, 15)
        elif day_of_week == 'Wednesday':
            return date(year, month, 16)
        elif day_of_week == 'Thursday':
            return date(year, month, 17)
        elif day_of_week == 'Friday':
            return date(year, month, 18)
        elif day_of_week == 'Saturday':
            return date(year, month, 19)
    else:
        if day_of_week == 'Sunday':
            return date(year, month, 1)
        elif day_of_week == 'Monday':
            return date(year, month, 2)
        elif day_of_week == 'Tuesday':
            return date(year, month, 3)
        elif day_of_week == 'Wednesday':
            return date(year, month, 4)
        elif day_of_week == 'Thursday':
            return date(year, month, 5)
        elif day_of_week == 'Friday':
            return date(year, month, 6)
        elif day_of_week == 'Saturday':
            return date(year, month, 7)
    if week == 'first':
        return date(year, month, 1)
    elif week == 'second':
        return date(year, month, 8)
    elif week == 'third':
        return date(year, month, 15)
    elif week == 'fourth':
        return date(year, month, 22)
    elif week == 'last':
        return date(year, month, 31)
    elif week == 'fifth':
        return date(year, month, 30)