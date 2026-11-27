import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.temporal.TemporalAdjusters;

class Meetup {

    Meetup(int monthOfYear, int year) {
        // Constructor implementation is not required for this problem
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate firstDayOfMonth = LocalDate.of(year, monthOfYear, 1);
        LocalDate lastDayOfMonth = LocalDate.of(year, monthOfYear, firstDayOfMonth.lengthOfMonth());

        switch (schedule) {
            case FIRST:
                return firstDayOfMonth.with(TemporalAdjusters.nextOrSame(dayOfWeek));
            case SECOND:
                return firstDayOfMonth.with(TemporalAdjusters.nextOrSame(dayOfWeek)).plusWeeks(1);
            case THIRD:
                return firstDayOfMonth.with(TemporalAdjusters.nextOrSame(dayOfWeek)).plusWeeks(2);
            case FOURTH:
                return firstDayOfMonth.with(TemporalAdjusters.nextOrSame(dayOfWeek)).plusWeeks(3);
            case LAST:
                return lastDayOfMonth.with(TemporalAdjusters.previousOrSame(dayOfWeek));
            case TEENTH:
                return firstDayOfMonth.withDayOfMonth(13).with(TemporalAdjusters.nextOrSame(dayOfWeek));
            default:
                throw new IllegalArgumentException("Invalid schedule");
        }
    }

}

enum MeetupSchedule {
    FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
}