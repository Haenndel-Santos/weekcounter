using System.Globalization;

namespace WeekCounter;

internal static class WeekCalculator
{
    public static WeekInfo GetCurrentWeek()
    {
        return GetWeek(DateTime.Now);
    }

    public static WeekInfo GetWeek(DateTime dateTime)
    {
        DateTime date = dateTime.Date;
        int isoYear = ISOWeek.GetYear(date);
        int weekNumber = ISOWeek.GetWeekOfYear(date);

        DateTime monday = ISOWeek.ToDateTime(isoYear, weekNumber, DayOfWeek.Monday);
        DateTime sunday = ISOWeek.ToDateTime(isoYear, weekNumber, DayOfWeek.Sunday);

        return new WeekInfo(
            isoYear,
            weekNumber,
            DateOnly.FromDateTime(monday),
            DateOnly.FromDateTime(sunday));
    }
}
