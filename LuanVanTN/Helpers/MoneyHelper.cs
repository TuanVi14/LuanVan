using System.Globalization;

namespace QuanLyTaiChinhCaNhan.Helpers;

public static class MoneyHelper
{
    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static string FormatVnd(decimal amount) => string.Format(VietnameseCulture, "{0:C0}", amount);
}