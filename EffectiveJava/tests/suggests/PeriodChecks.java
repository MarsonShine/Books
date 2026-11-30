package suggests;

import java.sql.Date;

public final class PeriodChecks {
    public static void main(String[] args) {
        Date start = new Date(1000);
        Date end = new Date(2000);
        Period period = new Period(start, end);
        start.setTime(3000);
        period.start().setTime(3000);
        period.getStart().setTime(3000);
        if (period.start().getTime() != 1000 || period.getStart().getTime() != 1000) {
            throw new AssertionError("Changing a supplied or returned date changed the period's start");
        }

        new Period(end, end); // An interval may have equal endpoints.
        expectInvalidPeriod(new Date(3000), end);

        // Model an input that changes just after the constructor takes its end snapshot.
        Date changingEnd = new Date(1000) {
            @Override
            public long getTime() {
                long snapshot = super.getTime();
                setTime(3000);
                return snapshot;
            }
        };
        expectInvalidPeriod(new Date(2000), changingEnd);
        System.out.println("Period copies and validates its own date snapshots.");
    }

    private static void expectInvalidPeriod(Date start, Date end) {
        try {
            new Period(start, end);
        } catch (IllegalArgumentException expected) {
            return;
        }
        throw new AssertionError("Accepted a period whose copied start is after its copied end");
    }
}
