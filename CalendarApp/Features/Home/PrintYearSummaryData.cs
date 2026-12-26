using System.Globalization;
using CalendarApp.Enums;
using CalendarApp.Features.Home.Data;
using HomeCalendar = CalendarApp.Features.Home.Data.HebrewCalendar;

namespace CalendarApp.Features.Home;

public static class PrintYearSummaryData
{
	public const string OmerBeginsIcon = "fa-solid fa-right-from-bracket";
	public const string OmerEndsIcon = "fa-solid fa-right-to-bracket";

	public static bool IsYearInRange(int year) =>
		year >= YearHelper.MinDate.Year && year <= YearHelper.MaxDate.Year;

	public static string Title(int year)
	{
		var first = HomeCalendar.For(new DateOnly(year, 1, 1)).HebrewYear;
		var last = HomeCalendar.For(new DateOnly(year, 12, 31)).HebrewYear;
		if (first is int earlier && last is int later && earlier != later)
		{
			return $"{year} | {earlier}-{later}";
		}

		var hebrew = last ?? first;
		return hebrew is int value ? $"{year} | {value}" : $"{year}";
	}

	public static IReadOnlyList<PrintYearSummaryFeast> Feasts(int year)
	{
		var rows = new List<PrintYearSummaryFeast>();
		foreach (var hebrewYear in YearHelper.AnchorYears)
		{
			foreach (var feast in FeastDay.List)
			{
				var date = feast.DateFor(hebrewYear);
				if (date == DateOnly.MinValue)
				{
					continue;
				}

				if (CountEdges(feast) is { } edges)
				{
					AddCountEdges(
						rows,
						year,
						feast,
						date,
						edges.TotalDays,
						edges.StartIcon,
						edges.EndIcon);
					continue;
				}

				var display = ShowsOnDayOf(feast) ? date : ErevOf(date);
				if (display.Year != year)
				{
					continue;
				}

				rows.Add(ToFeast(feast, display));
			}
		}

		return rows
			.OrderBy(row => row.Date)
			.ThenBy(row => row.Title == FeastDay.Seder.Title ? 0 : 1)
			.ThenBy(row => row.Title, StringComparer.Ordinal)
			.ToList();
	}

	public static IReadOnlyList<PrintYearSummaryMoon> RoshKodesh(int year)
	{
		var rows = new List<PrintYearSummaryMoon>();
		var pair = FeastGroupBadgeColor.RoshKodesh;
		var start = new DateOnly(year, 1, 1);
		var end = year < YearHelper.MaxDate.Year
			? new DateOnly(year + 1, 1, 1)
			: new DateOnly(year, 12, 31);
		for (var date = start; date <= end; date = date.AddDays(1))
		{
			var day = HomeCalendar.For(date);
			if (day.MoonId is not int moonId
				|| !day.Events.Any(item => item.Text == EventFlag.RoshKodesh.Title))
			{
				continue;
			}

			var erev = ErevOf(date);
			if (erev.Year != year)
			{
				continue;
			}

			rows.Add(new PrintYearSummaryMoon(
				erev,
				DateText(erev),
				DateTextShort(erev),
				EventFlag.RoshKodesh.Title,
				EventFlag.RoshKodesh.Icon,
				pair.Icon,
				pair.Title,
				moonId,
				MoonName(moonId),
				day.Yom ?? 1));
		}

		return rows;
	}

	private static PrintYearSummaryFeast ToFeast(FeastDay feast, DateOnly date)
	{
		var (iconCss, titleCss) = BadgeCss(feast);
		var day = HomeCalendar.For(date);
		return new PrintYearSummaryFeast(
			date,
			DateText(date),
			DateTextShort(date),
			feast.Title,
			feast.Icon,
			iconCss,
			titleCss,
			HebrewMonthName(day),
			day.Yom,
			null);
	}

	private static void AddCountEdges(
		List<PrintYearSummaryFeast> rows,
		int year,
		FeastDay feast,
		DateOnly startDayOf,
		int totalDays,
		string startIcon,
		string endIcon)
	{
		var start = ErevOf(startDayOf);
		var end = ErevOf(startDayOf.AddDays(totalDays - 1));
		if (start.Year == year)
		{
			rows.Add(ToCountEdge(feast, start, startIcon, 1));
		}

		if (end.Year == year)
		{
			rows.Add(ToCountEdge(feast, end, endIcon, totalDays));
		}
	}

	private static PrintYearSummaryFeast ToCountEdge(FeastDay feast, DateOnly date, string icon, int count)
	{
		var (iconCss, titleCss) = BadgeCss(feast);
		var day = HomeCalendar.For(date);
		return new PrintYearSummaryFeast(
			date,
			DateText(date),
			DateTextShort(date),
			feast.Title,
			icon,
			iconCss,
			titleCss,
			HebrewMonthName(day),
			day.Yom,
			count);
	}

	private static (int TotalDays, string StartIcon, string EndIcon)? CountEdges(FeastDay feast)
	{
		if (feast == FeastDay.Omer)
		{
			return (DayCount.Omer.TotalDays, OmerBeginsIcon, OmerEndsIcon);
		}

		if (feast == FeastDay.Matzot)
		{
			return (DayCount.Matzot.TotalDays, feast.Icon, feast.Icon);
		}

		if (feast == FeastDay.Sukkot)
		{
			return (DayCount.Sukkot.TotalDays, feast.Icon, feast.Icon);
		}

		if (feast == FeastDay.Hanukkah)
		{
			return (DayCount.MenorahCount.TotalDays, feast.Icon, feast.Icon);
		}

		return null;
	}

	private static (string IconCss, string TitleCss) BadgeCss(FeastDay feast)
	{
		var pair = FeastGroupBadgeColor.ForTitle(feast.Title);
		if (pair is not null)
		{
			return (pair.Icon, pair.Title);
		}

		return (feast.BadgeCss, feast.BadgeCss);
	}

	private static bool ShowsOnDayOf(FeastDay feast) =>
		feast == FeastDay.LambSelected || feast == FeastDay.Seder;

	private static DateOnly ErevOf(DateOnly dayOf) => dayOf.AddDays(-1);

	private static string MoonName(int moonId) =>
		Moon.TryFromValue(moonId, out var moon) ? moon.FullName : string.Empty;

	private static string? HebrewMonthName(HebrewDay day) =>
		day.MoonId is int moonId ? MoonName(moonId) : day.MonthName;

	private static string DateText(DateOnly date) =>
		date.ToString("MMMM d", CultureInfo.InvariantCulture);

	private static string DateTextShort(DateOnly date) =>
		date.ToString("MMM d", CultureInfo.InvariantCulture);
}

public sealed record PrintYearSummaryFeast(
	DateOnly Date,
	string DateText,
	string DateTextShort,
	string Title,
	string Icon,
	string IconCss,
	string TitleCss,
	string? HebrewMonth,
	int? Yom,
	int? Count);

public sealed record PrintYearSummaryMoon(
	DateOnly Date,
	string DateText,
	string DateTextShort,
	string Title,
	string Icon,
	string IconCss,
	string TitleCss,
	int MoonId,
	string MonthName,
	int Yom);
