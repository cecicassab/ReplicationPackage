import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.Month;

class Meetup {

    Meetup(int monthOfYear, int year) {
        // Constructor implementation is not needed for this problem
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate firstDayOfMonth = LocalDate.of(year, Month.of(monthOfYear), 1);
        DayOfWeek firstDayOfWeek = firstDayOfMonth.getDayOfWeek();
        int daysOffset = (dayOfWeek.getValue() - firstDayOfWeek.getValue() + 7) % 7;
        LocalDate firstTargetDay = firstDayOfMonth.plusDays(daysOffset);

        switch (schedule) {
            case FIRST:
                return firstTargetDay;
            case SECOND:
                return firstTargetDay.plusWeeks(1);
            case THIRD:
                return firstTargetDay.plusWeeks(2);
            case FOURTH:
                return firstTargetDay.plusWeeks(3);
            case LAST:
                LocalDate lastDayOfMonth = firstDayOfMonth.withDayOfMonth(firstDayOfMonth.lengthOfMonth());
                int daysUntilLastTargetDay = (lastDayOfMonth.getDayOfWeek().getValue() - dayOfWeek.getValue() + 7) % 7;
                return lastDayOfMonth.minusDays(daysUntilLastTargetDay);
            case TEENTH:
                int dayOfMonth = 13;
                while (LocalDate.of(year, Month.of(monthOfYear), dayOfMonth).getDayOfWeek() != dayOfWeek) {
                    dayOfMonth++;
                }
                return LocalDate.of(year, Month.of(monthOfYear), dayOfMonth);
            default:
                throw new IllegalArgumentException("Unknown schedule: " + schedule);
        }
    }

    enum MeetupSchedule {
        FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
    }
}