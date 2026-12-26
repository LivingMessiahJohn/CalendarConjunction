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
	public void Feasts_for_2027_include_first_and_last_count_edges()
	{
		var feasts = PrintYearSummaryData.Feasts(2027);

		Assert.Equal(feasts.Select(row => row.Date), feasts.OrderBy(row => row.Date).Select(row => row.Date));

		var matzots = feasts.Where(row => row.Title == FeastDay.Matzot.Title).OrderBy(row => row.Date).ToList();
		Assert.Equal(2, matzots.Count);
		Assert.Equal(new DateOnly(2027, 4, 21), matzots[0].Date);
		Assert.Equal("April 21", matzots[0].DateText);
		Assert.Equal("Apr 21", matzots[0].DateTextShort);
		Assert.Equal(FeastDay.Matzot.Icon, matzots[0].Icon);
		Assert.Equal(Moon.Nisan.FullName, matzots[0].HebrewMonth);
		Assert.Equal(14, matzots[0].Yom);
		Assert.Equal(1, matzots[0].Count);
		Assert.Equal(new DateOnly(2027, 4, 27), matzots[1].Date);
		Assert.Equal("April 27", matzots[1].DateText);
		Assert.Equal(FeastDay.Matzot.Icon, matzots[1].Icon);
		Assert.Equal(Moon.Nisan.FullName, matzots[1].HebrewMonth);
		Assert.Equal(20, matzots[1].Yom);
		Assert.Equal(DayCount.Matzot.TotalDays, matzots[1].Count);

		var omers = feasts.Where(row => row.Title == FeastDay.Omer.Title).OrderBy(row => row.Date).ToList();
		Assert.Equal(2, omers.Count);
		Assert.Equal(new DateOnly(2027, 4, 22), omers[0].Date);
		Assert.Equal("April 22", omers[0].DateText);
		Assert.Equal(PrintYearSummaryData.OmerBeginsIcon, omers[0].Icon);
		Assert.Equal(Moon.Nisan.FullName, omers[0].HebrewMonth);
		Assert.Equal(1, omers[0].Count);
		Assert.Equal(new DateOnly(2027, 6, 10), omers[1].Date);
		Assert.Equal("June 10", omers[1].DateText);
		Assert.Equal(PrintYearSummaryData.OmerEndsIcon, omers[1].Icon);
		Assert.Equal(Moon.Sivan.FullName, omers[1].HebrewMonth);
		Assert.Equal(DayCount.Omer.TotalDays, omers[1].Count);

		var sukkots = feasts.Where(row => row.Title == FeastDay.Sukkot.Title).OrderBy(row => row.Date).ToList();
		Assert.Equal(2, sukkots.Count);
		Assert.Equal(new DateOnly(2027, 10, 14), sukkots[0].Date);
		Assert.Equal("October 14", sukkots[0].DateText);
		Assert.Equal("Oct 14", sukkots[0].DateTextShort);
		Assert.Equal(FeastDay.Sukkot.Icon, sukkots[0].Icon);
		Assert.Equal(Moon.Tishri.FullName, sukkots[0].HebrewMonth);
		Assert.Equal(1, sukkots[0].Count);
		Assert.Equal(new DateOnly(2027, 10, 21), sukkots[1].Date);
		Assert.Equal("October 21", sukkots[1].DateText);
		Assert.Equal(FeastDay.Sukkot.Icon, sukkots[1].Icon);
		Assert.Equal(Moon.Tishri.FullName, sukkots[1].HebrewMonth);
		Assert.Equal(21, sukkots[1].Yom);
		Assert.Equal(DayCount.Sukkot.TotalDays, sukkots[1].Count);

		var hanukkahs = feasts.Where(row => row.Title == FeastDay.Hanukkah.Title).OrderBy(row => row.Date).ToList();
		Assert.Equal(2, hanukkahs.Count);
		Assert.Equal("December 24", hanukkahs[0].DateText);
		Assert.Equal(1, hanukkahs[0].Count);
		Assert.Equal("December 31", hanukkahs[1].DateText);
		Assert.Equal(DayCount.MenorahCount.TotalDays, hanukkahs[1].Count);

		var lamb = Assert.Single(feasts, row => row.Title == FeastDay.LambSelected.Title);
		Assert.Equal(new DateOnly(2027, 4, 17), lamb.Date);
		Assert.Equal("April 17", lamb.DateText);
		Assert.Equal(Moon.Nisan.FullName, lamb.HebrewMonth);
		Assert.Equal(10, lamb.Yom);

		var seder = Assert.Single(feasts, row => row.Title == FeastDay.Seder.Title);
		Assert.Equal(new DateOnly(2027, 4, 21), seder.Date);
		Assert.Equal("April 21", seder.DateText);
		Assert.Equal(Moon.Nisan.FullName, seder.HebrewMonth);
		Assert.Equal(14, seder.Yom);

		var april21 = feasts.Where(row => row.Date == new DateOnly(2027, 4, 21)).ToList();
		Assert.Equal(FeastDay.Seder.Title, april21[0].Title);
		Assert.Equal(FeastDay.Matzot.Title, april21[1].Title);

		Assert.Single(feasts, row => row.Title == FeastDay.Shavuot.Title);
		Assert.Single(feasts, row => row.Title == FeastDay.Purim.Title);
		Assert.Single(feasts, row => row.Title == FeastDay.YomTeruah.Title);
		Assert.Single(feasts, row => row.Title == FeastDay.YomKippur.Title);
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
		Assert.Equal("Apr 7", nisan.DateTextShort);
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

		Assert.All(
			feasts.Where(row => row.Title == FeastDay.Matzot.Title),
			row => Assert.True(IsOutlined(row.TitleCss)));
		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.Shavuot.Title)));
		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.YomTeruah.Title)));
		Assert.True(IsOutlined(TitleCss(feasts, FeastDay.YomKippur.Title)));
		Assert.All(
			feasts.Where(row => row.Title == FeastDay.Sukkot.Title),
			row => Assert.True(IsOutlined(row.TitleCss)));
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
