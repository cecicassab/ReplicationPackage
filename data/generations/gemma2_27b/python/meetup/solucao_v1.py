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

    day_index = days.index(day_of_week)

    # Handle 'teenth' week
    if week == 'teenth':
        for day in range(13, 20):
            if weekday(year, month, day) == day_index:
                return datetime.date(year, month, day)
        raise MeetupDayException(f"No {day_of_week} in the teenth week of {month}/{year}")

    # Handle other weeks
    try:
        week_num = {'first': 1, 'second': 2, 'third': 3, 'fourth': 4, 'last': -1, 'fifth': 5}[week]
    except KeyError:
        raise MeetupDayException(f"Invalid week descriptor: {week}")

    # Find the first day of the month
    first_day = datetime.date(year, month, 1)
    # Adjust for weekday difference
    day_offset = (day_index - weekday(year, month, 1)) % 7
    target_date = first_day + datetime.timedelta(days=day_offset + (week_num - 1) * 7)

    # Handle cases where the target date is beyond the month
    if target_date.month != month:
        raise MeetupDayException(f"No {day_of_week} on the {week} week of {month}/{year}")

    return target_date