# subclassing the built-in ValueError to create MeetupDayException
class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        super().__init__(message)

def meetup(year, month, week, day_of_week):
    from datetime import datetime, timedelta
    
    weekdays = {
        'Monday': 0,
        'Tuesday': 1,
        'Wednesday': 2,
        'Thursday': 3,
        'Friday': 4,
        'Saturday': 5,
        'Sunday': 6
    }

    # Handle 'teenth' week
    if week == 'teenth':
        start_date = datetime(year, month, 13)
        while start_date.weekday() != weekdays[day_of_week]:
            start_date += timedelta(days=1)
        return start_date.date()

    # Handle other weeks
    week_numbers = {'first': 1, 'second': 2, 'third': 3, 'fourth': 4, 'last': -1, 'fifth': 5}
    target_week = week_numbers[week]

    start_date = datetime(year, month, 1)
    while start_date.weekday() != weekdays[day_of_week]:
        start_date += timedelta(days=1)

    # Calculate target date based on week number
    if target_week == -1:
        target_date = start_date + timedelta(days=(31 - start_date.day) % 7) * 7
    else:
        target_date = start_date + timedelta(days=(target_week - 1) * 7)

    # Raise exception if target date is outside the month
    if target_date.month != month:
        raise MeetupDayException(f"There is no {week} {day_of_week} in {month}/{year}")

    return target_date.date()