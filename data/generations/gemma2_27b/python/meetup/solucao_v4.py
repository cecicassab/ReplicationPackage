# subclassing the built-in ValueError to create MeetupDayException
class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        super().__init__(message)

def meetup(year, month, week, day_of_week):
    from calendar import weekday
    days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday']
    if day_of_week not in days:
        raise MeetupDayException(f"Invalid day of the week: {day_of_week}")

    # Determine the first day of the month
    first_day = weekday(year, month, 1)

    # Calculate the day of the month for the first occurrence of the specified weekday
    day_of_month = 1 + (days.index(day_of_week) - first_day) % 7

    # Adjust for week number
    if week == 'first':
        pass
    elif week == 'second':
        day_of_month += 7
    elif week == 'third':
        day_of_month += 14
    elif week == 'fourth':
        day_of_month += 21
    elif week == 'fifth':
        day_of_month += 28
        if day_of_month > 31:
            raise MeetupDayException(f"There is no fifth {day_of_week} in {days[first_day]} {month}, {year}")
    elif week == 'last':
        # Find the last day of the month
        last_day = (month + 1) % 12
        last_day_of_month = 31 if last_day == 1 else 28
        # Calculate the day of the month for the last occurrence of the specified weekday
        day_of_month = last_day_of_month - (weekday(year, last_day, last_day_of_month) - days.index(day_of_week)) % 7
    elif week == 'teenth':
        day_of_month = 13

    return datetime.date(year, month, day_of_month)