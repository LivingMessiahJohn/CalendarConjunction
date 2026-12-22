using CalendarApp.Enums;
using CalendarApp.Features.Home;

namespace CalendarApp.Tests;

public class PrintYearSummaryTests
{
	[Fact]
	public void Title_for_2027_spans_hebrew_years_5862_and_5863()
	{
		Assert.Equal("2027 | 5862-5863", PrintYearSummaryData.Title(2027));
	}

	[Fact]
	public void Feasts_for_2027_are_sorted_by_date_without_last_day_numbers()
	{
		var feasts = PrintYearSummaryData.Feasts(2027);

		Assert.Equal(feasts.Select(row => row.Date), feasts.OrderBy(row => row.Date).Select(row => row.Date));
		Assert.DoesNotContain(feasts, row => row.Title == FeastDay.Omer.Title);

		var matzot = Assert.Single(feasts, row => row.Title == FeastDay.Matzot.Title);
		Assert.Equal(new DateOnly(2027, 4, 22), matzot.Date);
		Assert.Equal("April 22", matzot.DateText);

		var sukkot = Assert.Single(feasts, row => row.Title == FeastDay.Sukkot.Title);
		Assert.Equal("Sukkot", sukkot.Title);

		var hanukkah = Assert.Single(feasts, row => row.Title == FeastDay.Hanukkah.Title);
		Assert.Equal("December 25", hanukkah.DateText);
	}

	[Fact]
	public void RoshKodesh_for_2027_is_sorted_and_appends_hebrew_month_numbers()
	{
		var moons = PrintYearSummaryData.RoshKodesh(2027);

		Assert.Equal(moons.Select(row => row.Date), moons.OrderBy(row => row.Date).Select(row => row.Date));
		Assert.All(moons, row => Assert.Equal(2027, row.Date.Year));

		var nisan = Assert.Single(moons, row => row.MoonId == Moon.Nisan.Value);
		Assert.Equal(new DateOnly(2027, 4, 8), nisan.Date);
		Assert.Equal("April 8", nisan.DateText);
		Assert.Equal(EventFlag.RoshKodesh.Title, nisan.Title);
		Assert.Contains(moons, row => row.MoonId == Moon.Adar2.Value);
	}
}
