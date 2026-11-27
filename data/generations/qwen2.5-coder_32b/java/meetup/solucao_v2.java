import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.YearMonth;
import java.time.temporal.TemporalAdjusters;

class Meetup {

    private final int monthOfYear;
    private final int year;

    Meetup(int monthOfYear, int year) {
        this.monthOfYear = monthOfYear;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        YearMonth yearMonth = YearMonth.of(year, monthOfYear);
        LocalDate firstDayOfMonth = yearMonth.atDay(1);
        LocalDate lastDayOfMonth = yearMonth.atEndOfMonth();

        switch (schedule) {
            case FIRST:
                return firstDayOfMonth.with(TemporalAdjusters.firstInMonth(dayOfWeek));
            case SECOND:
                return firstDayOfMonth.with(TemporalAdjusters.next(dayOfWeek));
            case THIRD:
                return firstDayOfMonth.with(TemporalAdjusters.nextOrSame(dayOfWeek)).with(TemporalAdjusters.next(dayOfWeek)).with(TemporalAdjusters.next(dayOfWeek));
            case FOURTH:
                return firstDayOfMonth.with(TemporalAdjusters.nextOrSame(dayOfWeek)).with(TemporalAdjusters.next(dayOfWeek)).with(TemporalAdjusters.next(dayOfWeek)).with(TemporalAdjusters.next(dayOfWeek));
            case LAST:
                return lastDayOfMonth.with(TemporalAdjusters.lastInMonth(dayOfWeek));
            case TEENTH:
                for (int day = 13; day <= 19; day++) {
                    LocalDate date = yearMonth.atDay(day);
                    if (date.getDayOfWeek() == dayOfWeek) {
                        return date;
                    }
                }
                throw new IllegalArgumentException("No teenth day found for the given day of week");
            default:
                throw new IllegalArgumentException("Unknown schedule type");
        }
    }

    enum MeetupSchedule {
        FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
    }
}