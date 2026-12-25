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
	public void Feasts_for_2027_include_omer_range_yom_sabbath_and_extra_days()
	{
		var feasts = PrintYearSummaryData.Feasts(2027);

		Assert.Equal(feasts.Select(row => row.Date), feasts.OrderBy(row => row.Date).Select(row => row.Date));

		var matzot = Assert.Single(feasts, row => row.Title == FeastDay.Matzot.Title);
		Assert.Equal(new DateOnly(2027, 4, 21), matzot.Date);
		Assert.Equal("April 21", matzot.DateText);
		Assert.Equal(Moon.Nisan.FullName, matzot.HebrewMonth);
		Assert.Equal(14, matzot.Yom);
		Assert.True(matzot.IsSabbath);
		Assert.True(matzot.HasExtraDays);
		Assert.Equal(DayCount.Matzot.TotalDays, matzot.ExtraDays);
		Assert.Equal(20, matzot.LastSabbathYom);

		var omers = feasts.Where(row => row.Title == FeastDay.Omer.Title).OrderBy(row => row.Date).ToList();
		Assert.Equal(2, omers.Count);
		Assert.Equal(new DateOnly(2027, 4, 22), omers[0].Date);
		Assert.Equal("April 22", omers[0].DateText);
		Assert.Equal(PrintYearSummaryData.OmerBeginsIcon, omers[0].Icon);
		Assert.Equal(Moon.Nisan.FullName, omers[0].HebrewMonth);
		Assert.Equal(1, omers[0].Count);
		Assert.False(omers[0].IsSabbath);
		Assert.False(omers[0].HasExtraDays);
		Assert.Equal(new DateOnly(2027, 6, 10), omers[1].Date);
		Assert.Equal("June 10", omers[1].DateText);
		Assert.Equal(PrintYearSummaryData.OmerEndsIcon, omers[1].Icon);
		Assert.Equal(Moon.Sivan.FullName, omers[1].HebrewMonth);
		Assert.Equal(DayCount.Omer.TotalDays, omers[1].Count);

		var shavuot = Assert.Single(feasts, row => row.Title == FeastDay.Shavuot.Title);
		Assert.True(shavuot.IsSabbath);
		Assert.False(shavuot.HasExtraDays);

		var sukkot = Assert.Single(feasts, row => row.Title == FeastDay.Sukkot.Title);
		Assert.Equal("Sukkot", sukkot.Title);
		Assert.True(sukkot.IsSabbath);
		Assert.True(sukkot.HasExtraDays);
		Assert.Equal(21, sukkot.LastSabbathYom);

		var hanukkahs = feasts.Where(row => row.Title == FeastDay.Hanukkah.Title).OrderBy(row => row.Date).ToList();
		Assert.Equal(2, hanukkahs.Count);
		Assert.Equal("December 24", hanukkahs[0].DateText);
		Assert.Equal(1, hanukkahs[0].Count);
		Assert.False(hanukkahs[0].IsSabbath);
		Assert.False(hanukkahs[0].HasExtraDays);
		Assert.Null(hanukkahs[0].LastSabbathYom);
		Assert.Equal("December 31", hanukkahs[1].DateText);
		Assert.Equal(DayCount.MenorahCount.TotalDays, hanukkahs[1].Count);
		Assert.False(hanukkahs[1].IsSabbath);
		Assert.Equal(DayCount.MenorahCount.TotalDays, hanukkahs[1].ExtraDays);

		var lamb = Assert.Single(feasts, row => row.Title == FeastDay.LambSelected.Title);
		Assert.Equal(new DateOnly(2027, 4, 17), lamb.Date);
		Assert.Equal("April 17", lamb.DateText);
		Assert.Equal(Moon.Nisan.FullName, lamb.HebrewMonth);
		Assert.Equal(10, lamb.Yom);
		Assert.False(lamb.IsSabbath);

		var seder = Assert.Single(feasts, row => row.Title == FeastDay.Seder.Title);
		Assert.Equal(new DateOnly(2027, 4, 21), seder.Date);
		Assert.Equal("April 21", seder.DateText);
		Assert.Equal(Moon.Nisan.FullName, seder.HebrewMonth);
		Assert.Equal(14, seder.Yom);
		Assert.False(seder.IsSabbath);

		Assert.False(Assert.Single(feasts, row => row.Title == FeastDay.Purim.Title).IsSabbath);
		Assert.True(Assert.Single(feasts, row => row.Title == FeastDay.YomTeruah.Title).IsSabbath);
		Assert.True(Assert.Single(feasts, row => row.Title == FeastDay.YomKippur.Title).IsSabbath);
	}

	[Fact]
	public void RoshKodesh_for_2027_includes_hebrew_month_names()
	{
		var moons = PrintYearSummaryData.RoshKodesh(2027);

		Assert.Equal(moons.Select(row => row.Date), moons.OrderBy(row => row.Date).Select(row => row.Date));
		Assert.All(moons, row => Assert.Equal(2027, row.Date.Year));

		var nisan = Assert.Single(moons, row => row.MoonId == Moon.Nisan.Value);
		Assert.Equal(new DateOnly(2027, 4, 7), nisan.Date);
		Assert.Equal("April 7", nisan.DateText);
		Assert.Equal(EventFlag.RoshKodesh.Title, nisan.Title);
		Assert.Equal(Moon.Nisan.FullName, nisan.MonthName);
		Assert.Equal(1, nisan.Yom);
		Assert.All(moons, row => Assert.Equal(1, row.Yom));
		Assert.Contains(moons, row => row.MoonId == Moon.Adar2.Value && row.MonthName == Moon.Adar2.FullName);
	}

	[Fact]
	public void Feast_title_badges_outline_only_sabbaths()
	{
		var feasts = PrintYearSummaryData.Feasts(2027);

		Assert.False(IsOutlined(TitleCss(feasts, FeastDay.LambSelected.Title)));
		Assert.False(IsOutlined(TitleCss(feasts, FeastDay.Seder.Title)));
		Assert.False(IsOutlined(TitleCss(feasts, FeastDay.Purim.Title)));
		Assert.All(
			feasts.Where(row => row.Title == FeastDay.Hanukkah.Title),
			row => Assert.False(IsOutlined(row.TitleCss)));
		Assert.All(
			feasts.Where(row => row.Title == FeastDay.Omer.Title),
			row => Assert.False(IsOutlined(row.TitleCss)));

		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.Matzot.Title)));
		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.Shavuot.Title)));
		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.YomTeruah.Title)));
		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.YomKippur.Title)));
		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.Sukkot.Title)));
	}

	[Fact]
	public void Nav_print_year_summary_links_to_2027()
	{
		Assert.Equal("/2027/summary", Nav.PrintYearSummary.Index);
		Assert.Equal("Year Summary", Nav.PrintYearSummary.Title);
		Assert.Equal("fa-solid fa-print", Nav.PrintYearSummary.Icon);
	}

	private static string TitleCss(IReadOnlyList<PrintYearSummaryFeast> feasts, string title) =>
		Assert.Single(feasts, row => row.Title == title).TitleCss;

	private static bool IsOutlined(string css) =>
		css.Contains("bg-transparent", StringComparison.Ordinal);
}
