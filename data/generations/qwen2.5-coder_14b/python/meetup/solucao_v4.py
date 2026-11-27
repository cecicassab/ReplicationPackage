from datetime import date, timedelta
import calendar

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message
        super().__init__(self.message)

def meetup(year, month, week, day_of_week):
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
    
    first_day_of_month, days_in_month = calendar.monthrange(year, month)
    target_weekday = weekdays[day_of_week]
    
    if week == 'teenth':
        for day in range(13, 20):
            if date(year, month, day).weekday() == target_weekday:
                return date(year, month, day)
    else:
        week_numbers = {
            'first': 1,
            'second': 2,
            'third': 3,
            'fourth': 4,
            'fifth': 5,
            'last': -1
        }
        
        if week not in week_numbers:
            raise MeetupDayException(f"Invalid week descriptor: {week}")
        
        week_number = week_numbers[week]
        if week_number == -1:
            start_day = days_in_month - 6
        else:
            start_day = (week_number - 1) * 7 + 1
        
        for day in range(start_day, start_day + 7):
            if date(year, month, day).weekday() == target_weekday:
                return date(year, month, day)
    
    raise MeetupDayException(f"No valid {day_of_week} found for {week} in {month}/{year}")