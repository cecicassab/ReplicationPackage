import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.temporal.TemporalAdjusters;

class Meetup {

    private final int monthOfYear;
    private final int year;

    Meetup(int monthOfYear, int year) {
        this.monthOfYear = monthOfYear;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate date = LocalDate.of(year, monthOfYear, 1);
        switch (schedule) {
            case FIRST:
                return date.with(TemporalAdjusters.firstInMonth(dayOfWeek));
            case SECOND:
                return date.with(TemporalAdjusters.dayOfWeekInMonth(2, dayOfWeek));
            case THIRD:
                return date.with(TemporalAdjusters.dayOfWeekInMonth(3, dayOfWeek));
            case FOURTH:
                return date.with(TemporalAdjusters.dayOfWeekInMonth(4, dayOfWeek));
            case LAST:
                return date.with(TemporalAdjusters.lastInMonth(dayOfWeek));
            case TEENTH:
                for (int i = 13; i <= 19; i++) {
                    LocalDate candidate = LocalDate.of(year, monthOfYear, i);
                    if (candidate.getDayOfWeek() == dayOfWeek) {
                        return candidate;
                    }
                }
                break;
        }
        throw new IllegalArgumentException("Invalid schedule");
    }

    enum MeetupSchedule {
        FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
    }
}