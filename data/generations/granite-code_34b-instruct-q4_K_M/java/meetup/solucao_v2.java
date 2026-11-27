import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    Meetup(int month, int year) {
        this.month = month;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        int meetupDay = 0;
        int count = 0;
        LocalDate date = LocalDate.of(year, month, 1);

        while (date.getDayOfWeek() != dayOfWeek) {
            date = date.plusDays(1);
        }

        if (schedule == MeetupSchedule.FIRST) {
            meetupDay = date.getDayOfMonth();
        } else if (schedule == MeetupSchedule.SECOND) {
            meetupDay = date.getDayOfMonth() + 7;
        } else if (schedule == MeetupSchedule.THIRD) {
            meetupDay = date.getDayOfMonth() + 14;
        } else if (schedule == MeetupSchedule.FOURTH) {
            meetupDay = date.getDayOfMonth() + 21;
        } else if (schedule == MeetupSchedule.LAST) {
            meetupDay = date.getDayOfMonth() + (31 - date.getDayOfMonth()) + 7;
        } else if (schedule == MeetupSchedule.TEENTH) {
            meetupDay = date.getDayOfMonth() + 10;
        }

        while (meetupDay > 31) {
            meetupDay -= 7;
            count++;
        }

        if (count == 0) {
            return LocalDate.of(year, month, meetupDay);
        } else if (count == 1) {
            return LocalDate.of(year, month + 1, meetupDay);
        } else if (count == 2) {
            return LocalDate.of(year, month + 2, meetupDay);
        } else {
            return LocalDate.of(year, month + 3, meetupDay);
        }
    }

}