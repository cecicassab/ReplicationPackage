import java.time.DayOfWeek;
import java.time.LocalDate;
import java.util.ArrayList;
import java.util.List;

class Meetup {

    private int month;
    private int year;
    private LocalDate firstDay;
    private LocalDate lastDay;

    Meetup(int monthOfYear, int year) {
        this.month = monthOfYear;
        this.year = year;
        firstDay = LocalDate.of(year, monthOfYear, 1);
        lastDay = firstDay.plusMonths(1).minusDays(1);
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        List<LocalDate> matchingDays = new ArrayList<>();
        LocalDate current = firstDay;
        while (!current.isAfter(lastDay)) {
            if (current.getDayOfWeek() == dayOfWeek) {
                matchingDays.add(current);
            }
            current = current.plusDays(1);
        }

        switch (schedule) {
            case FIRST:
                return matchingDays.get(0);
            case SECOND:
                return matchingDays.get(1);
            case THIRD:
                return matchingDays.get(2);
            case FOURTH:
                return matchingDays.get(3);
            case LAST:
                return matchingDays.get(matchingDays.size() - 1);
            case TEENTH:
                for (LocalDate d : matchingDays) {
                    int day = d.getDayOfMonth();
                    if (day >= 13 && day <= 19) {
                        return d;
                    }
                }
            default:
                throw new IllegalArgumentException("Invalid schedule.");
        }
    }
}