import java.time.DayOfWeek;
import java.time.LocalDate;
import java.util.ArrayList;
import java.util.List;

class Meetup {

    private int month;
    private int year;

    Meetup(int monthOfYear, int year) {
        this.month = monthOfYear;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        if (schedule != MeetupSchedule.TEENTH) {
            List<LocalDate> dates = getAllDaysOfWeekInMonth(dayOfWeek);
            switch (schedule) {
                case FIRST:
                    return dates.get(0);
                case SECOND:
                    return dates.get(1);
                case THIRD:
                    return dates.get(2);
                case FOURTH:
                    return dates.get(3);
                case LAST:
                    return dates.get(dates.size() - 1);
                default:
                    throw new IllegalArgumentException("Invalid schedule");
            }
        } else {
            int lastDay = LocalDate.of(year, month, 1).lengthOfMonth();
            for (int day = 13; day <= 19; day++) {
                if (day > lastDay) {
                    break;
                }
                LocalDate candidate = LocalDate.of(year, month, day);
                if (candidate.getDayOfWeek() == dayOfWeek) {
                    return candidate;
                }
            }
            throw new IllegalStateException("No such date found.");
        }
    }

    private List<LocalDate> getAllDaysOfWeekInMonth(DayOfWeek dayOfWeek) {
        List<LocalDate> dates = new ArrayList<>();
        int lastDay = LocalDate.of(year, month, 1).lengthOfMonth();
        for (int day = 1; day <= lastDay; day++) {
            LocalDate candidate = LocalDate.of(year, month, day);
            if (candidate.getDayOfWeek() == dayOfWeek) {
                dates.add(candidate);
            }
        }
        return dates;
    }
}