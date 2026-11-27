import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.temporal.TemporalAdjusters;

class Meetup {

    private int monthOfYear;
    private int year;

    Meetup(int monthOfYear, int year) {
        this.monthOfYear = monthOfYear;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate firstDayOfMonth = LocalDate.of(year, monthOfYear, 1);
        LocalDate date = firstDayOfMonth.with(TemporalAdjusters.firstDayOfMonth());

        switch (schedule) {
            case FIRST:
                return date.with(TemporalAdjusters.nextOrSame(dayOfWeek));
            case SECOND:
                return date.with(TemporalAdjusters.nextOrSame(dayOfWeek)).plusWeeks(1);
            case THIRD:
                return date.with(TemporalAdjusters.nextOrSame(dayOfWeek)).plusWeeks(2);
            case FOURTH:
                return date.with(TemporalAdjusters.nextOrSame(dayOfWeek)).plusWeeks(3);
            case LAST:
                return date.with(TemporalAdjusters.lastDayOfMonth()).with(TemporalAdjusters.previousOrSame(dayOfWeek));
            case TEENTH:
                return date.with(TemporalAdjusters.nextOrSame(dayOfWeek)).withDayOfMonth(13);
            default:
                throw new IllegalArgumentException("Invalid schedule type");
        }
    }
}

enum MeetupSchedule {
    FIRST,
    SECOND,
    THIRD,
    FOURTH,
    LAST,
    TEENTH
}