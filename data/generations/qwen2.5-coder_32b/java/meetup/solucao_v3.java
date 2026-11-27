import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.YearMonth;
import java.util.ArrayList;
import java.util.List;

class Meetup {

    private final int monthOfYear;
    private final int year;

    Meetup(int monthOfYear, int year) {
        this.monthOfYear = monthOfYear;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        YearMonth yearMonth = YearMonth.of(year, monthOfYear);
        List<LocalDate> days = new ArrayList<>();

        for (int day = 1; day <= yearMonth.lengthOfMonth(); day++) {
            LocalDate date = LocalDate.of(year, monthOfYear, day);
            if (date.getDayOfWeek() == dayOfWeek) {
                days.add(date);
            }
        }

        switch (schedule) {
            case FIRST:
                return days.get(0);
            case SECOND:
                return days.get(1);
            case THIRD:
                return days.get(2);
            case FOURTH:
                return days.get(3);
            case LAST:
                return days.get(days.size() - 1);
            case TEENTH:
                for (LocalDate d : days) {
                    if (d.getDayOfMonth() >= 13 && d.getDayOfMonth() <= 19) {
                        return d;
                    }
                }
        }
        throw new IllegalArgumentException("Invalid schedule");
    }

    enum MeetupSchedule {
        FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
    }
}