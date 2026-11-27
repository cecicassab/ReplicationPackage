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
    week_numbers = {'first': 1, 'second': 2, 'third': 3, 'fourth': 4, 'last': -1, 'fifth': 5}
    try:
        target_week = week_numbers[week]
    except KeyError:
        raise MeetupDayException(f"Invalid week descriptor: {week}")

    # Find the first day of the month
    first_day = datetime.date(year, month, 1)
    # Calculate the day of the week for the first day
    first_weekday = weekday(year, month, 1)

    # Calculate the day of the month for the target weekday in the target week
    target_day = (target_week - 1) * 7 + (day_index - first_weekday) % 7 + 1

    # Adjust the target day if it falls outside the month
    if target_day < 1:
        target_day += 7
    elif target_day > datetime.date(year, month + 1, 1).day:
        target_day -= 7

    return datetime.date(year, month, target_day)