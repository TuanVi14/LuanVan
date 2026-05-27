namespace QuanLyTaiChinhCaNhan.Helpers;

public static class DateTimeHelper
{
    public static DateTime StartOfMonth(DateTime value) => new(value.Year, value.Month, 1);

    public static DateTime EndOfMonth(DateTime value) => StartOfMonth(value).AddMonths(1).AddTicks(-1);
}