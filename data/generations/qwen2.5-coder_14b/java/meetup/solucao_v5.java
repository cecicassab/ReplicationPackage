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
        LocalDate date = firstDayOfMonth.with(TemporalAdjusters.firstInMonth(dayOfWeek));

        switch (schedule) {
            case FIRST:
                return date;
            case SECOND:
                return date.plusWeeks(1);
            case THIRD:
                return date.plusWeeks(2);
            case FOURTH:
                return date.plusWeeks(3);
            case LAST:
                LocalDate lastDayOfMonth = firstDayOfMonth.with(TemporalAdjusters.lastDayOfMonth());
                while (lastDayOfMonth.getDayOfWeek() != dayOfWeek) {
                    lastDayOfMonth = lastDayOfMonth.minusDays(1);
                }
                return lastDayOfMonth;
            case TEENTH:
                LocalDate teenth = firstDayOfMonth.with(TemporalAdjusters.dayOfWeekInMonth(2, dayOfWeek));
                if (teenth.getDayOfMonth() < 13) {
                    teenth = teenth.plusWeeks(1);
                }
                return teenth;
            default:
                throw new IllegalArgumentException("Invalid schedule");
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