import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    Meetup(int month, int year) {
        this.month = month;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate meetupDate = LocalDate.of(year, month, 1);
        int meetupDay = 0;
        int count = 0;
        while (meetupDate.getDayOfWeek() != dayOfWeek) {
            meetupDate = meetupDate.plusDays(1);
        }
        switch (schedule) {
            case FIRST:
                count = 1;
                break;
            case SECOND:
                count = 2;
                break;
            case THIRD:
                count = 3;
                break;
            case FOURTH:
                count = 4;
                break;
            case LAST:
                count = -1;
                break;
            case TEENTH:
                count = 10;
                break;
        }
        while (count != 0) {
            meetupDate = meetupDate.plusDays(7);
            if (meetupDate.getDayOfMonth() <= meetupDay) {
                meetupDay = meetupDate.getDayOfMonth();
            }
            if (meetupDate.getDayOfWeek() == dayOfWeek) {
                count--;
            }
        }
        return meetupDate;
    }

}