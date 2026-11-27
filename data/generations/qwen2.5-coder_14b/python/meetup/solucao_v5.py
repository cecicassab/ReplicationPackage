from datetime import date, timedelta

# subclassing the built-in ValueError to create MeetupDayException
class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message
        super().__init__(self.message)

def meetup(year, month, week, day_of_week):
    # Mapping of day names to their corresponding weekday numbers
    weekdays = {
        'Monday': 0,
        'Tuesday': 1,
        'Wednesday': 2,
        'Thursday': 3,
        'Friday': 4,
        'Saturday': 5,
        'Sunday': 6
    }
    
    if day_of_week not in weekdays:
        raise MeetupDayException(f"Invalid day of the week: {day_of_week}")
    
    target_weekday = weekdays[day_of_week]
    
    # Find the first day of the month
    first_day_of_month = date(year, month, 1)
    first_weekday_of_month = first_day_of_month.weekday()
    
    # Calculate the offset to the first occurrence of the target weekday
    offset_to_first_target_weekday = (target_weekday - first_weekday_of_month) % 7
    
    # Calculate the date of the first occurrence of the target weekday
    first_target_weekday = first_day_of_month + timedelta(days=offset_to_first_target_weekday)
    
    # Determine the date based on the week descriptor
    if week == 'teenth':
        # Find the first teenth day of the month
        teenth_start = date(year, month, 13)
        teenth_end = date(year, month, 19)
        current_day = teenth_start
        while current_day <= teenth_end:
            if current_day.weekday() == target_weekday:
                return current_day
            current_day += timedelta(days=1)
        raise MeetupDayException(f"No {day_of_week} in the teenth of {month}/{year}")
    
    # Calculate the date for the first, second, third, fourth, or fifth occurrence
    week_count = 1
    current_day = first_target_weekday
    while True:
        if week == 'first' and week_count == 1:
            return current_day
        elif week == 'second' and week_count == 2:
            return current_day
        elif week == 'third' and week_count == 3:
            return current_day
        elif week == 'fourth' and week_count == 4:
            return current_day
        elif week == 'fifth' and week_count == 5:
            return current_day
        elif week == 'last' and (current_day + timedelta(days=7)).month != month:
            return current_day
        week_count += 1
        current_day += timedelta(days=7)
    
    raise MeetupDayException(f"No valid {week} {day_of_week} found in {month}/{year}")