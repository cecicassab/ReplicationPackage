import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    private final LocalDate meetupDate;

    Meetup(int month, int year) {
        meetupDate = LocalDate.of(year, month, 1);
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        int meetupDay = meetupDate.getDayOfMonth();
        int meetupWeek = 1;
        while (meetupDate.getDayOfWeek() != dayOfWeek) {
            meetupDay++;
            if (meetupDate.lengthOfMonth() == meetupDay) {
                meetupDay = 1;
                meetupWeek++;
            }
        }
        if (schedule == MeetupSchedule.LAST) {
            meetupWeek = 5;
        } else if (schedule == MeetupSchedule.TEENTH) {
            meetupDay = 13;
        }
        return LocalDate.of(meetupDate.getYear(), meetupDate.getMonthValue(), meetupDay + 7 * (meetupWeek - 1));
    }

}