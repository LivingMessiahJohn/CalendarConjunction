using CalendarApp.Enums;
using CalendarApp.Features.Home.Data;

namespace CalendarApp.Tests.Features.Home;

public class LunarDateSmokeTests
{
	[Fact]
	public void Appointed_times_fall_on_the_biblical_lunar_days()
	{
		var problems = new List<string>();
		var checkedYears = 0;

		foreach (var year in YearHelper.AnchorYears)
		{
			var checkedThisYear = false;
			checkedThisYear |= Expect(problems, year, FeastDay.LambSelected.DateFor(year), Moon.Nisan, 10, "Lamb selected");
			checkedThisYear |= Expect(problems, year, FeastDay.Seder.DateFor(year), Moon.Nisan, 14, "Seder");
			checkedThisYear |= Expect(problems, year, FeastDay.Omer.DateFor(year), Moon.Nisan, 16, "Omer");
			checkedThisYear |= Expect(problems, year, FeastDay.Matzot.DateFor(year), Moon.Nisan, 15, "Matzot day 1");

			var matzot = FeastDay.Matzot.DateFor(year);
			if (matzot != DateOnly.MinValue)
			{
				checkedThisYear |= Expect(
					problems,
					year,
					matzot.AddDays(DayCount.Matzot.TotalDays - 1),
					Moon.Nisan,
					21,
					"Matzot day 7");
			}

			checkedThisYear |= ExpectShavuot(problems, year);
			checkedThisYear |= Expect(problems, year, FeastDay.YomTeruah.DateFor(year), Moon.Tishri, 1, "Yom Teruah");
			checkedThisYear |= Expect(problems, year, FeastDay.YomKippur.DateFor(year), Moon.Tishri, 10, "Yom Kippur");

			var sukkot = FeastDay.Sukkot.DateFor(year);
			checkedThisYear |= Expect(problems, year, sukkot, Moon.Tishri, 15, "Sukkot day 1");
			if (sukkot != DateOnly.MinValue)
			{
				checkedThisYear |= Expect(
					problems,
					year,
					sukkot.AddDays(DayCount.Sukkot.TotalDays - 1),
					Moon.Tishri,
					22,
					"Sukkot day 8");
			}

			if (checkedThisYear)
			{
				checkedYears++;
			}
		}

		Assert.True(checkedYears > 0, "No Hebrew year had an anchor to check.");
		Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
	}

	private static bool Expect(List<string> problems, int year, DateOnly date, Moon month, int yom, string label)
	{
		if (date == DateOnly.MinValue || month.DateFor(year) == DateOnly.MinValue)
		{
			return false;
		}

		var day = HebrewCalendar.For(date);
		if (day.MonthName == month.Name && day.Yom == yom)
		{
			return true;
		}

		problems.Add($"{year} {label} {date:yyyy-MM-dd} is {Actual(day)}; expected {yom} {month.Name}.");
		return true;
	}

	private static bool ExpectShavuot(List<string> problems, int year)
	{
		var date = FeastDay.Shavuot.DateFor(year);
		if (date == DateOnly.MinValue || Moon.Sivan.DateFor(year) == DateOnly.MinValue)
		{
			return false;
		}

		var day = HebrewCalendar.For(date);
		if (day.MonthName == Moon.Sivan.Name && day.Yom is 6 or 7)
		{
			return true;
		}

		problems.Add($"{year} Shavuot {date:yyyy-MM-dd} is {Actual(day)}; expected 6 or 7 {Moon.Sivan.Name}.");
		return true;
	}

	private static string Actual(HebrewDay day) =>
		day.MonthName is null || day.Yom is null ? "no Hebrew month" : $"{day.Yom} {day.MonthName}";
}