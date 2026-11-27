from datetime import date, timedelta

WEEKS = {
    "first": 0,
    "second": 1,
    "third": 2,
    "fourth": 3,
    "fifth": 4,
    "last": -1,
    "teenth": 12,
}

def meetup(year, month, week, day_of_week):
    try:
        week_of_month = WEEKS[week]
    except KeyError:
        raise MeetupDayException()
    target_weekday = date(year, month, 1).weekday()
    target_offset = (week_of_month * 7) + (target_weekday - WEEKS[day_of_week])
    if target_offset < 0:
        target_offset += 7
    target_date = date(year, month, 1) + timedelta(days=target_offset)
    if target_date.month != month:
        raise MeetupDayException()
    return target_date