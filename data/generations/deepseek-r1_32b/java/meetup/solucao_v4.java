import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    private int year;
    private int month;

    Meetup(int monthOfYear, int year) {
        this.year = year;
        this.month = monthOfYear;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate firstDay = LocalDate.of(year, month, 1);
        LocalDate lastDay = firstDay.plusMonths(1).minusDays(1);

        switch (schedule) {
            case FIRST:
                return firstDay.with(dayOfWeek);
            case SECOND:
                return firstDay.with(dayOfWeek).plusDays(7);
            case THIRD:
                return firstDay.with(dayOfWeek).plusDays(14);
            case FOURTH:
                return firstDay.with(dayOfWeek).plusDays(21);
            case LAST:
                LocalDate current = lastDay;
                while (current.getDayOfWeek() != dayOfWeek) {
                    current = current.minusDays(1);
                }
                return current;
            case TEENTH:
                for (int day = 13; day <= 19; day++) {
                    LocalDate candidate = LocalDate.of(year, month, day);
                    if (candidate.getDayOfWeek() == dayOfWeek) {
                        return candidate;
                    }
                }
                throw new IllegalStateException("No teenth day found");
            default:
                throw new IllegalArgumentException("Invalid schedule");
        }
    }
}

enum MeetupSchedule {
    FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
}