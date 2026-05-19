using System.Globalization;

namespace WeekCounter;

internal sealed record WeekInfo(
    int IsoYear,
    int WeekNumber,
    DateOnly Monday,
    DateOnly Sunday)
{
    public string IconText => WeekNumber.ToString(CultureInfo.InvariantCulture);

    public string ShortText => $"W{WeekNumber:00}";

    public string MenuText => $"Current week: {ShortText}";

    public string ToolTipText =>
        $"Week {WeekNumber:00} - {IsoYear}{Environment.NewLine}" +
        $"{Monday.ToString("dddd dd MMM yyyy", CultureInfo.InvariantCulture)} to " +
        $"{Sunday.ToString("dddd dd MMM yyyy", CultureInfo.InvariantCulture)}";
}
