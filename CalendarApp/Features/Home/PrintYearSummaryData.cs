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

				if (feast == FeastDay.Omer)
				{
					AddCountEdges(
						rows,
						year,
						feast,
						date,
						DayCount.Omer.TotalDays,
						OmerBeginsIcon,
						OmerEndsIcon);
					continue;
				}

				if (feast == FeastDay.Hanukkah)
				{
					AddCountEdges(
						rows,
						year,
						feast,
						date,
						DayCount.MenorahCount.TotalDays,
						feast.Icon,
						feast.Icon);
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
		var extraDays = ExtraDays(feast);
		var lastSabbathYom = LastSabbathYom(feast, date);
		var day = HomeCalendar.For(date);
		return new PrintYearSummaryFeast(
			date,
			DateText(date),
			feast.Title,
			feast.Icon,
			iconCss,
			titleCss,
			HebrewMonthName(day),
			day.Yom,
			IsHighSabbath(feast),
			lastSabbathYom is not null,
			extraDays,
			lastSabbathYom,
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
			feast.Title,
			icon,
			iconCss,
			titleCss,
			HebrewMonthName(day),
			day.Yom,
			false,
			false,
			ExtraDays(feast),
			null,
			count);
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

	private static bool IsHighSabbath(FeastDay feast) =>
		feast == FeastDay.Matzot
		|| feast == FeastDay.Shavuot
		|| feast == FeastDay.YomTeruah
		|| feast == FeastDay.YomKippur
		|| feast == FeastDay.Sukkot;

	private static int ExtraDays(FeastDay feast)
	{
		if (feast == FeastDay.Matzot)
		{
			return DayCount.Matzot.TotalDays;
		}

		if (feast == FeastDay.Sukkot)
		{
			return DayCount.Sukkot.TotalDays;
		}

		if (feast == FeastDay.Hanukkah)
		{
			return DayCount.MenorahCount.TotalDays;
		}

		return 0;
	}

	private static int? LastSabbathYom(FeastDay feast, DateOnly date)
	{
		if (feast == FeastDay.Matzot)
		{
			return HomeCalendar.For(date.AddDays(DayCount.Matzot.TotalDays - 1)).Yom;
		}

		if (feast == FeastDay.Sukkot)
		{
			return HomeCalendar.For(date.AddDays(DayCount.Sukkot.TotalDays - 1)).Yom;
		}

		return null;
	}

	private static DateOnly ErevOf(DateOnly dayOf) => dayOf.AddDays(-1);

	private static string MoonName(int moonId) =>
		Moon.TryFromValue(moonId, out var moon) ? moon.FullName : string.Empty;

	private static string? HebrewMonthName(HebrewDay day) =>
		day.MoonId is int moonId ? MoonName(moonId) : day.MonthName;

	private static string DateText(DateOnly date) =>
		date.ToString("MMMM d", CultureInfo.InvariantCulture);
}

public sealed record PrintYearSummaryFeast(
	DateOnly Date,
	string DateText,
	string Title,
	string Icon,
	string IconCss,
	string TitleCss,
	string? HebrewMonth,
	int? Yom,
	bool IsSabbath,
	bool HasExtraDays,
	int ExtraDays,
	int? LastSabbathYom,
	int? Count);

public sealed record PrintYearSummaryMoon(
	DateOnly Date,
	string DateText,
	string Title,
	string Icon,
	string IconCss,
	string TitleCss,
	int MoonId,
	string MonthName,
	int Yom);
