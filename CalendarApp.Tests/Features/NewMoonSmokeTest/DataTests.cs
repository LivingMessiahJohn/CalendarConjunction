using CalendarApp.Enums;
using CalendarApp.Features.NewMoonSmokeTest;
using CalendarApp.Features.NewMoonSmokeTest.Enums;

namespace CalendarApp.Tests.Features.NewMoonSmokeTest;

public class DataTests
{
	[Fact]
	public void Shevat_2027_erev_matches_invisible_moon()
	{
		Row row = Assert.Single(Data.Rows(), item => item.MoonDate == new DateOnly(2027, 1, 8));
		Assert.Equal("Shevat", row.Moon);
		Assert.Equal(new DateOnly(2027, 1, 7), row.InvisibleDate);
		Assert.Equal(new DateOnly(2027, 1, 7), row.ErevDate);
		Assert.Equal(0, row.DaysDifferentErev);
	}

	[Fact]
	public void Iyar_2027_erev_matches_invisible_moon()
	{
		Row row = Assert.Single(Data.Rows(), item => item.MoonDate == new DateOnly(2027, 5, 7));
		Assert.Equal("Iyar", row.Moon);
		Assert.Equal(new DateOnly(2027, 5, 6), row.InvisibleDate);
		Assert.Equal(new DateOnly(2027, 5, 6), row.ErevDate);
		Assert.Equal(0, row.DaysDifferentErev);
	}

	[Fact]
	public void Every_moon_date_has_an_invisible_index_row()
	{
		IReadOnlyList<Row> rows = Data.Rows();
		Assert.Equal(136, rows.Count);
		Assert.All(rows, row => Assert.NotNull(row.InvisibleDate));
		Row nisan = Assert.Single(rows, item => item.MoonDate == new DateOnly(2026, 3, 20));
		Assert.Equal("Nisan", nisan.Moon);
		Assert.Equal(new DateOnly(2026, 3, 19), nisan.ErevDate);
		Assert.Equal(new DateOnly(2026, 3, 18), nisan.InvisibleDate);
		Assert.Equal(1, nisan.DaysDifferentErev);
	}

	[Fact]
	public void NonZero_filter_keeps_only_nonzero_erev_gaps()
	{
		IReadOnlyList<Row> filtered = Data.Filter(Data.Rows(), DiffFilter.NonZero);
		Assert.NotEmpty(filtered);
		Assert.DoesNotContain(filtered, row => row.MoonDate == new DateOnly(2027, 5, 7));
		Assert.DoesNotContain(filtered, row => row.MoonDate == new DateOnly(2027, 8, 3));
		Assert.All(filtered, row => Assert.NotEqual(0, row.DaysDifferentErev));
		Assert.Contains(filtered, row => row.DaysDifferentErev == 1);
	}

	[Fact]
	public void Rows_are_ordered_by_gregorian_date()
	{
		IReadOnlyList<Row> rows = Data.Rows();
		Assert.Equal(rows.Select(row => row.MoonDate), rows.OrderBy(row => row.MoonDate).Select(row => row.MoonDate));
	}

	[Fact]
	public void NonZero_filter_keeps_gregorian_order()
	{
		IReadOnlyList<Row> filtered = Data.Filter(Data.Rows(), DiffFilter.NonZero);
		Assert.Equal(filtered.Select(row => row.MoonDate), filtered.OrderBy(row => row.MoonDate).Select(row => row.MoonDate));
	}

	[Fact]
	public void Gregorian_2033_includes_sivan_through_tevet()
	{
		IReadOnlyList<Row> filtered = Data.Filter(Data.Rows(), DiffFilter.All, 2033);
		Assert.Equal(13, filtered.Count);
		Row sivan = Assert.Single(filtered, item => item.MoonDate == new DateOnly(2033, 5, 29));
		Assert.Equal("Sivan", sivan.Moon);
		Assert.Equal(new DateOnly(2033, 5, 28), sivan.InvisibleDate);
		Assert.Equal(0, sivan.DaysDifferentErev);
		Row tevet = Assert.Single(filtered, item => item.MoonDate == new DateOnly(2033, 12, 22));
		Assert.Equal("Tevet", tevet.Moon);
		Assert.Equal(new DateOnly(2033, 12, 21), tevet.InvisibleDate);
		Assert.Equal(0, tevet.DaysDifferentErev);
	}

	[Fact]
	public void Gregorian_year_filter_keeps_only_that_year()
	{
		IReadOnlyList<Row> filtered = Data.Filter(Data.Rows(), DiffFilter.All, 2026);
		Assert.NotEmpty(filtered);
		Assert.All(filtered, row => Assert.Equal(2026, row.MoonDate.Year));
		Assert.Contains(filtered, row => row.MoonDate == new DateOnly(2026, 3, 20));
		Assert.DoesNotContain(filtered, row => row.MoonDate.Year == 2027);
	}

	[Fact]
	public void Gregorian_year_zero_keeps_all_years()
	{
		IReadOnlyList<Row> all = Data.Rows();
		Assert.Equal(all.Count, Data.Filter(all, DiffFilter.All, 0).Count);
	}

	[Fact]
	public void Gregorian_year_and_nonzero_compose()
	{
		IReadOnlyList<Row> filtered = Data.Filter(Data.Rows(), DiffFilter.NonZero, 2026);
		Assert.NotEmpty(filtered);
		Assert.All(filtered, row =>
		{
			Assert.Equal(2026, row.MoonDate.Year);
			Assert.NotEqual(0, row.DaysDifferentErev);
		});
		Assert.Contains(filtered, row => row.MoonDate == new DateOnly(2026, 3, 20));
	}

	[Fact]
	public void Default_gregorian_year_is_current_year_in_range()
	{
		int now = DateTime.Now.Year;
		if (now >= YearHelper.MinDate.Year && now <= YearHelper.MaxDate.Year)
		{
			Assert.Equal(now, Data.DefaultGregorianYear);
		}

		Assert.Contains(Data.DefaultGregorianYear, Data.GregorianYears);
		Assert.Equal(YearHelper.MinDate.Year, Data.GregorianYears[0]);
		Assert.Equal(YearHelper.MaxDate.Year, Data.GregorianYears[^1]);
	}
}