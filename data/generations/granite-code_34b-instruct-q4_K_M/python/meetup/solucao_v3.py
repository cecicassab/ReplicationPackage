from datetime import date, timedelta

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message

def meetup(year, month, week, day_of_week):
    """
    Return the date of a meetup.

    Parameters:
    - year: int, the year of the meetup
    - month: int, the month of the meetup
    - week: str, the week of the meetup
    - day_of_week: str, the day of the week of the meetup

    Returns:
    - date: date, the date of the meetup

    Raises:
    - ValueError: if the meetup date does not exist
    - MeetupDayException: if the meetup date does not exist

    """
    if week == 'first':
        meetup_day = 1
    elif week == 'second':
        meetup_day = 8
    elif week == 'third':
        meetup_day = 15
    elif week == 'fourth':
        meetup_day = 22
    elif week == 'last':
        meetup_day = -1
    elif week == 'teenth':
        meetup_day = 13
    elif week == 'fifth':
        meetup_day = -5
    else:
        raise ValueError("Invalid week")

    meetup_date = date(year, month, meetup_day)
    meetup_weekday = meetup_date.weekday()
    if day_of_week == 'Sunday':
        meetup_weekday = 6
    elif day_of_week == 'Monday':
        meetup_weekday = 0
    elif day_of_week == 'Tuesday':
        meetup_weekday = 1
    elif day_of_week == 'Wednesday':
        meetup_weekday = 2
    elif day_of_week == 'Thursday':
        meetup_weekday = 3
    elif day_of_week == 'Friday':
        meetup_weekday = 4
    elif day_of_week == 'Saturday':
        meetup_weekday = 5
    else:
        raise ValueError("Invalid weekday")

    if week == 'teenth':
        if meetup_date.day < 13 or meetup_date.day > 19:
            raise MeetupDayException("That day does not exist.")
    elif week == 'last':
        if meetup_date.day < 1 or meetup_date.day > 31:
            raise MeetupDayException("That day does not exist.")
    elif week == 'fifth':
        if meetup_date.day < 1 or meetup_date.day > 31:
            raise MeetupDayException("That day does not exist.")
    else:
        if meetup_date.weekday() != meetup_weekday:
            raise MeetupDayException("That day does not exist.")

    return meetup_date