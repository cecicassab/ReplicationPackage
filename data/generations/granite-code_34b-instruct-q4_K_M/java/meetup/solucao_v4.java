import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    Meetup(int month, int year) {
        this.month = month;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        int meetupDay = 0;
        int day = 1;
        int week = 1;
        while (week <= 4) {
            if (LocalDate.of(year, month, day).getDayOfWeek() == dayOfWeek) {
                meetupDay = day;
                if (schedule == MeetupSchedule.FIRST) {
                    break;
                } else if (schedule == MeetupSchedule.LAST) {
                    if (week == 4) {
                        break;
                    }
                } else if (schedule == MeetupSchedule.TEENTH) {
                    if (day >= 13 && day <= 19) {
                        break;
                    }
                } else {
                    if (week == schedule.getWeek()) {
                        break;
                    }
                }
            }
            day++;
            if (day > daysInMonth(year, month)) {
                day = 1;
                week++;
            }
        }
        return LocalDate.of(year, month, meetupDay);
    }

    private int daysInMonth(int year, int month) {
        return LocalDate.of(year, month, 1).lengthOfMonth();
    }
}

enum MeetupSchedule {
    FIRST(1),
    SECOND(2),
    THIRD(3),
    FOURTH(4),
    LAST(-1),
    TEENTH(-1);

    private final int week;

    MeetupSchedule(int week) {
        this.week = week;
    }

    int getWeek() {
        return week;
    }
}