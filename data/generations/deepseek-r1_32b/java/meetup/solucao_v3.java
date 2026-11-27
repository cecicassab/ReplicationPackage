import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    private int month;
    private int year;

    Meetup(int monthOfYear, int year) {
        this.month = monthOfYear;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        int desiredValue = dayOfWeek.getValue();
        LocalDate firstDay = LocalDate.of(year, month, 1);
        DayOfWeek firstDayOfWeek = firstDay.getDayOfWeek();
        int firstDayValue = firstDayOfWeek.getValue();
        int daysToAdd = (desiredValue - firstDayValue + 7) % 7;
        LocalDate firstOccurrence = firstDay.plusDays(daysToAdd);

        switch (schedule) {
            case FIRST:
                return firstOccurrence;
            case SECOND:
                return firstOccurrence.plusDays(7);
            case THIRD:
                return firstOccurrence.plusDays(14);
            case FOURTH:
                return firstOccurrence.plusDays(21);
            case LAST:
                LocalDate lastDay = firstDay.plusMonths(1).minusDays(1);
                DayOfWeek lastDayOfWeek = lastDay.getDayOfWeek();
                int lastDayValue = lastDayOfWeek.getValue();
                int daysToSubtract = (lastDayValue - desiredValue + 7) % 7;
                return lastDay.minusDays(daysToSubtract);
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