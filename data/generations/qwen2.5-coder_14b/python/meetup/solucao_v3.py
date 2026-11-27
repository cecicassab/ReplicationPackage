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
    # Mapping of day names to weekday numbers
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
    
    # Find the first day of the month
    first_day = date(year, month, 1)
    first_day_of_week = first_day.weekday()
    
    # Calculate the offset to the first occurrence of the target weekday
    offset = (weekdays[day_of_week] - first_day_of_week) % 7
    
    # Calculate the dates for each week
    dates = []
    for i in range(5):
        candidate_date = first_day + timedelta(days=offset + i * 7)
        if candidate_date.month == month:
            dates.append(candidate_date)
    
    # Handle the 'teenth' week
    if week == 'teenth':
        for candidate_date in dates:
            if 13 <= candidate_date.day <= 19:
                return candidate_date
    else:
        # Map week descriptors to indices
        week_map = {
            'first': 0,
            'second': 1,
            'third': 2,
            'fourth': 3,
            'fifth': 4,
            'last': -1
        }
        
        if week not in week_map:
            raise MeetupDayException(f"Invalid week descriptor: {week}")
        
        index = week_map[week]
        if index < len(dates):
            return dates[index]
        else:
            raise MeetupDayException(f"No fifth {day_of_week} in {month}/{year}")
    
    raise MeetupDayException(f"No valid date found for {week} {day_of_week} in {month}/{year}")