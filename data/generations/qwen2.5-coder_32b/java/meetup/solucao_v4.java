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
        LocalDate date = null;

        switch (schedule) {
            case FIRST:
                date = yearMonth.atDay(1).with(TemporalAdjusters.nextOrSame(dayOfWeek));
                break;
            case SECOND:
                date = yearMonth.atDay(8).with(TemporalAdjusters.nextOrSame(dayOfWeek));
                break;
            case THIRD:
                date = yearMonth.atDay(15).with(TemporalAdjusters.nextOrSame(dayOfWeek));
                break;
            case FOURTH:
                date = yearMonth.atDay(22).with(TemporalAdjusters.nextOrSame(dayOfWeek));
                break;
            case LAST:
                date = yearMonth.atEndOfMonth().with(TemporalAdjusters.previousOrSame(dayOfWeek));
                break;
            case TEENTH:
                for (int i = 13; i <= 19; i++) {
                    LocalDate tempDate = yearMonth.atDay(i);
                    if (tempDate.getDayOfWeek() == dayOfWeek) {
                        date = tempDate;
                        break;
                    }
                }
                break;
        }

        return date;
    }

    enum MeetupSchedule {
        FIRST, SECOND, THIRD, FOURTH, LAST, TEENTH
    }
}