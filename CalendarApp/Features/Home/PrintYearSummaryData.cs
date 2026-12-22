using System.Globalization;
using CalendarApp.Enums;
using HomeCalendar = CalendarApp.Features.Home.Data.HebrewCalendar;

namespace CalendarApp.Features.Home;

public static class PrintYearSummaryData
{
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
				if (feast == FeastDay.Omer)
				{
					continue;
				}

				var date = feast.DateFor(hebrewYear);
				if (date == DateOnly.MinValue || date.Year != year)
				{
					continue;
				}

				rows.Add(ToFeast(feast, date));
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
		var end = new DateOnly(year, 12, 31);
		for (var date = new DateOnly(year, 1, 1); date <= end; date = date.AddDays(1))
		{
			var day = HomeCalendar.For(date);
			if (day.MoonId is not int moonId
				|| !day.Events.Any(item => item.Text == EventFlag.RoshKodesh.Title))
			{
				continue;
			}

			rows.Add(new PrintYearSummaryMoon(
				date,
				DateText(date),
				EventFlag.RoshKodesh.Title,
				EventFlag.RoshKodesh.Icon,
				pair.Icon,
				pair.Title,
				moonId));
		}

		return rows;
	}

	private static PrintYearSummaryFeast ToFeast(FeastDay feast, DateOnly date)
	{
		var (iconCss, titleCss) = BadgeCss(feast);
		return new PrintYearSummaryFeast(
			date,
			DateText(date),
			feast.Title,
			feast.Icon,
			iconCss,
			titleCss);
	}

	private static (string IconCss, string TitleCss) BadgeCss(FeastDay feast)
	{
		var pair = FeastGroupBadgeColor.ForTitle(feast.Title)
			?? (feast.Group == FeastGroup.PassoverSeason ? FeastGroupBadgeColor.Matzot : null);
		if (pair is not null)
		{
			return (pair.Icon, pair.Title);
		}

		return (feast.BadgeCss, feast.BadgeCss);
	}

	private static string DateText(DateOnly date) =>
		date.ToString("MMMM d", CultureInfo.InvariantCulture);
}

public sealed record PrintYearSummaryFeast(
	DateOnly Date,
	string DateText,
	string Title,
	string Icon,
	string IconCss,
	string TitleCss);

public sealed record PrintYearSummaryMoon(
	DateOnly Date,
	string DateText,
	string Title,
	string Icon,
	string IconCss,
	string TitleCss,
	int MoonId);
