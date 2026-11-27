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
        raise MeetupDayException(f"Invalid day of the week: {day_of_week}")
    
    first_day_of_month = date(year, month, 1)
    last_day_of_month = date(year, month + 1, 1) - timedelta(days=1)
    
    def find_weekday_in_month(day_of_week, week_number):
        current_day = first_day_of_month
        count = 0
        while current_day <= last_day_of_month:
            if current_day.weekday() == days[day_of_week]:
                count += 1
                if count == week_number:
                    return current_day
            current_day += timedelta(days=1)
        return None
    
    if week == 'teenth':
        for day in range(13, 20):
            current_day = date(year, month, day)
            if current_day.weekday() == days[day_of_week]:
                return current_day
    elif week == 'first':
        return find_weekday_in_month(day_of_week, 1)
    elif week == 'second':
        return find_weekday_in_month(day_of_week, 2)
    elif week == 'third':
        return find_weekday_in_month(day_of_week, 3)
    elif week == 'fourth':
        return find_weekday_in_month(day_of_week, 4)
    elif week == 'fifth':
        fifth_day = find_weekday_in_month(day_of_week, 5)
        if fifth_day is None:
            raise MeetupDayException(f"There is no fifth {day_of_week} in {month}/{year}")
        return fifth_day
    elif week == 'last':
        current_day = last_day_of_month
        while current_day >= first_day_of_month:
            if current_day.weekday() == days[day_of_week]:
                return current_day
            current_day -= timedelta(days=1)
    else:
        raise MeetupDayException(f"Invalid week descriptor: {week}")