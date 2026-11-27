import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.temporal.TemporalAdjusters;

enum MeetupSchedule {
    FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
}

class Meetup {

    Meetup(int monthOfYear, int year) {
        // Constructor implementation is not required for this problem
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate firstDayOfMonth = LocalDate.of(year, monthOfYear, 1);
        LocalDate lastDayOfMonth = firstDayOfMonth.with(TemporalAdjusters.lastDayOfMonth());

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
                for (int day = 13; day <= 19; day++) {
                    LocalDate date = LocalDate.of(year, monthOfYear, day);
                    if (date.getDayOfWeek() == dayOfWeek) {
                        return date;
                    }
                }
                throw new IllegalArgumentException("No teenth " + dayOfWeek + " in " + monthOfYear + "/" + year);
            default:
                throw new IllegalArgumentException("Unknown schedule: " + schedule);
        }
    }

}