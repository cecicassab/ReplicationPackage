import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    Meetup(int month, int year) {
        this.month = month;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        int meetupDay = 0;
        int dayCount = 0;
        for (int i = 1; i <= 31; i++) {
            LocalDate date = LocalDate.of(year, month, i);
            if (date.getDayOfWeek() == dayOfWeek) {
                dayCount++;
                if (schedule.equals(MeetupSchedule.FIRST) && dayCount == 1) {
                    meetupDay = i;
                    break;
                } else if (schedule.equals(MeetupSchedule.SECOND) && dayCount == 2) {
                    meetupDay = i;
                    break;
                } else if (schedule.equals(MeetupSchedule.THIRD) && dayCount == 3) {
                    meetupDay = i;
                    break;
                } else if (schedule.equals(MeetupSchedule.FOURTH) && dayCount == 4) {
                    meetupDay = i;
                    break;
                } else if (schedule.equals(MeetupSchedule.LAST) && dayCount == 5) {
                    meetupDay = i;
                    break;
                } else if (schedule.equals(MeetupSchedule.TEENTH)) {
                    if (i >= 13 && i <= 19) {
                        meetupDay = i;
                        break;
                    }
                }
            }
        }
        return LocalDate.of(year, month, meetupDay);
    }

    private int month;
    private int year;
}

enum MeetupSchedule {
    FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
}