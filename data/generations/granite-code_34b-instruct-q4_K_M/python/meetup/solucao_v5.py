from datetime import date, timedelta

WEEKS = {
    "first": 1,
    "second": 2,
    "third": 3,
    "fourth": 4,
    "last": -1,
    "teenth": 13,
    "fifth": 5,
}

DAYS = {
    "sunday": 6,
    "monday": 0,
    "tuesday": 1,
    "wednesday": 2,
    "thursday": 3,
    "friday": 4,
    "saturday": 5,
}


class MeetupDayException(ValueError):
    """Exception raised when the Meetup weekday and count do not result in a valid date."""
    pass


def meetup(year, month, week, day_of_week):
    if week not in WEEKS:
        raise MeetupDayException()
    if week == "teenth" and day_of_week not in ["tuesday", "thursday", "saturday"]:
        raise MeetupDayException()
    if week == "fifth" and date(year, month, 1).weekday() > DAYS[day_of_week]:
        raise MeetupDayException()
    meetup_date = date(year, month, 1) + timedelta(
        WEEKS[week] * 7 + DAYS[day_of_week] - date(year, month, 1).weekday() - 7
    )
    if meetup_date.month != month:
        meetup_date -= timedelta(7)
    return meetup_date