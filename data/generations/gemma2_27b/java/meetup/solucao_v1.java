import java.time.DayOfWeek;
import java.time.LocalDate;

class Meetup {

    Meetup(int monthOfYear, int year) {
        this.monthOfYear = monthOfYear;
        this.year = year;
    }

    LocalDate day(DayOfWeek dayOfWeek, MeetupSchedule schedule) {
        LocalDate date = LocalDate.of(year, monthOfYear, 1);
        
        switch (schedule) {
            case FIRST:
                while (date.getDayOfWeek() != dayOfWeek) {
                    date = date.plusDays(1);
                }
                break;
            case SECOND:
                date = date.plusDays(7);
                while (date.getDayOfWeek() != dayOfWeek) {
                    date = date.plusDays(1);
                }
                break;
            case THIRD:
                date = date.plusDays(14);
                while (date.getDayOfWeek() != dayOfWeek) {
                    date = date.plusDays(1);
                }
                break;
            case FOURTH:
                date = date.plusDays(21);
                while (date.getDayOfWeek() != dayOfWeek) {
                    date = date.plusDays(1);
                }
                break;
            case LAST:
                date = LocalDate.of(year, monthOfYear, 1).plusMonths(1).minusDays(1);
                while (date.getDayOfWeek() != dayOfWeek) {
                    date = date.minusDays(1);
                }
                break;
            case TEENTH:
                date = LocalDate.of(year, monthOfYear, 13);
                while (date.getDayOfWeek() != dayOfWeek) {
                    date = date.plusDays(1);
                }
                break;
        }

        return date;
    }

    private int monthOfYear;
    private int year;
}

enum MeetupSchedule {
    FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
}