from datetime import date, timedelta

class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date.

    message: explanation of the error.

    """
    def __init__(self, message):
        self.message = message
        super().__init__(self.message)

def meetup(year, month, week, day_of_week):
    days = {
        'Monday': 0,
        'Tuesday': 1,
        'Wednesday': 2,
        'Thursday': 3,
        'Friday': 4,
        'Saturday': 5,
        'Sunday': 6
    }
    
    if day_of_week not in days:
        raise MeetupDayException(f"Invalid day of week: {day_of_week}")
    
    first_day_of_month = date(year, month, 1)
    last_day_of_month = date(year, month + 1, 1) - timedelta(days=1)
    
    day_index = days[day_of_week]
    first_weekday_of_month = first_day_of_month.weekday()
    
    if week == 'teenth':
        for day in range(13, 20):
            if date(year, month, day).weekday() == day_index:
                return date(year, month, day)
    else:
        week_map = {
            'first': 1,
            'second': 2,
            'third': 3,
            'fourth': 4,
            'fifth': 5,
            'last': -1
        }
        
        if week not in week_map:
            raise MeetupDayException(f"Invalid week descriptor: {week}")
        
        week_number = week_map[week]
        if week_number == -1:
            # Find the last occurrence of the day_of_week
            for day in range(last_day_of_month.day, 0, -1):
                if date(year, month, day).weekday() == day_index:
                    return date(year, month, day)
        else:
            # Find the nth occurrence of the day_of_week
            count = 0
            for day in range(1, last_day_of_month.day + 1):
                if date(year, month, day).weekday() == day_index:
                    count += 1
                    if count == week_number:
                        return date(year, month, day)
    
    raise MeetupDayException(f"No valid date found for {week} {day_of_week} in {month}/{year}")