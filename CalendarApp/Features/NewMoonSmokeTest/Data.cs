using CalendarApp.Constants;
using CalendarApp.Enums;
using CalendarApp.Features.NewMoonSmokeTest.Enums;

namespace CalendarApp.Features.NewMoonSmokeTest;

public sealed record Row(
	string Moon,
	int HebrewYear,
	DateOnly MoonDate,
	DateOnly ErevDate,
	DateOnly? InvisibleDate,
	int? DaysDifferentErev);

public static class Data
{
	public static IReadOnlyList<Row> Rows()
	{
		List<Row> rows = [];
		foreach (Moon moon in Moon.List.OrderBy(item => item.Value))
		{
			foreach (KeyValuePair<int, DateOnly> entry in moon.Dates.OrderBy(item => item.Value))
			{
				if (entry.Value == DateOnly.MinValue)
				{
					continue;
				}

				DateOnly moonDate = entry.Value;
				DateOnly erevDate = moonDate.AddDays(-1);
				if (NewMoon.InvisibleMoonIndex.TryGetValue(moonDate, out InvisibleMoon? invisible)
					|| NewMoon.InvisibleMoonIndex.TryGetValue(erevDate, out invisible))
				{
					int erevDays = erevDate.DayNumber - invisible.Date.DayNumber;
					rows.Add(new Row(moon.Name, entry.Key, moonDate, erevDate, invisible.Date, erevDays));
				}
				else
				{
					rows.Add(new Row(moon.Name, entry.Key, moonDate, erevDate, null, null));
				}
			}
		}

		return rows.OrderBy(row => row.MoonDate).ToList();
	}

	public static IReadOnlyList<int> GregorianYears { get; } =
		[.. Enumerable.Range(YearHelper.MinDate.Year, YearHelper.MaxDate.Year - YearHelper.MinDate.Year + 1)];

	public static int DefaultGregorianYear
	{
		get
		{
			int year = DateTime.Now.Year;
			if (year < GregorianYears[0])
			{
				return GregorianYears[0];
			}

			if (year > GregorianYears[^1])
			{
				return GregorianYears[^1];
			}

			return year;
		}
	}

	public static IReadOnlyList<Row> Filter(IReadOnlyList<Row> rows, DiffFilter filter, int gregorianYear = 0)
	{
		IEnumerable<Row> filtered = rows;
		if (gregorianYear != 0)
		{
			filtered = filtered.Where(row => row.MoonDate.Year == gregorianYear);
		}

		if (filter != DiffFilter.All)
		{
			filtered = filtered.Where(static row => row.DaysDifferentErev is int erevDays && erevDays != 0);
		}

		return filtered.ToList();
	}
}