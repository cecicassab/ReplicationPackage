# subclassing the built-in ValueError to create MeetupDayException
class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        super().__init__(message)

def meetup(year, month, week, day_of_week):
    from datetime import datetime, timedelta
    
    weekdays = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday']
    
    if day_of_week not in weekdays:
        raise MeetupDayException(f"Invalid day of the week: {day_of_week}")
    
    # Determine the starting day of the month
    first_day = datetime(year, month, 1)
    
    # Calculate the weekday of the first day
    weekday_of_first_day = first_day.weekday()
    
    # Calculate the day of the month for the desired weekday
    day_of_month = 1 + (weekdays.index(day_of_week) - weekday_of_first_day) % 7
    
    # Adjust for weeks beyond the first
    if week == 'second':
        day_of_month += 7
    elif week == 'third':
        day_of_month += 14
    elif week == 'fourth':
        day_of_month += 21
    elif week == 'fifth':
        day_of_month += 28
        if datetime(year, month, day_of_month).weekday() != weekdays.index(day_of_week):
            raise MeetupDayException(f"There is no fifth {day_of_week} in {month}/{year}")
    elif week == 'last':
        # Find the last day of the month
        last_day = datetime(year, month + 1, 1) - timedelta(days=1)
        
        # Calculate the day of the month for the last weekday
        day_of_month = last_day.day - (last_day.weekday() - weekdays.index(day_of_week)) % 7
    elif week == 'teenth':
        day_of_month = 13
        while datetime(year, month, day_of_month).weekday() != weekdays.index(day_of_week):
            day_of_month += 1
    else:
        raise MeetupDayException(f"Invalid week: {week}")

    # Return the date
    return datetime(year, month, day_of_month)