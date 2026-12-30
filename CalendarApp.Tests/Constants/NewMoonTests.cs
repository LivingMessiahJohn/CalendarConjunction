using CalendarApp.Constants;

namespace CalendarApp.Tests.Constants;

public class NewMoonTests
{
	[Fact]
	public void ForLastVisible_yom1_and_erev_return_the_same_january_row()
	{
		LastVisible yom1 = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2027, 1, 9)));
		LastVisible erev = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2027, 1, 8)));
		Assert.Equal(yom1, erev);
		Assert.Equal(new DateOnly(2027, 1, 6), yom1.Date);
		Assert.Equal(6, yom1.Astronomical.DateTime.Hour);
		Assert.Equal(55, yom1.Astronomical.DateTime.Minute);
		Assert.Equal(123, yom1.Astronomical.Azimuth);
		Assert.Equal(1.1, yom1.Astronomical.PercentVisible);
	}

	[Fact]
	public void ForInvisibleMoon_january_matches_markdown()
	{
		InvisibleMoon row = Assert.Single(NewMoon.ForInvisibleMoon(new DateOnly(2027, 1, 9)));
		Assert.Equal(new DateOnly(2027, 1, 7), row.Date);
		Assert.Equal(7, row.Astronomical.DateTime.Hour);
		Assert.Equal(39, row.Astronomical.DateTime.Minute);
		Assert.Equal(121, row.Astronomical.Azimuth);
		Assert.Equal(0.1, row.Astronomical.PercentVisible);
	}

	[Fact]
	public void ForLastVisible_unrelated_date_is_empty()
	{
		Assert.Empty(NewMoon.ForLastVisible(new DateOnly(2027, 1, 10)));
		Assert.Empty(NewMoon.ForLastVisible(new DateOnly(2026, 4, 8)));
		Assert.Empty(NewMoon.ForInvisibleMoon(new DateOnly(2026, 4, 8)));
	}

	[Fact]
	public void ForLastVisible_shevat_2023_and_iyar_2033_are_indexed()
	{
		LastVisible shevat = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2023, 1, 22)));
		LastVisible shevatErev = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2023, 1, 21)));
		Assert.Equal(shevat, shevatErev);
		Assert.Equal(new DateOnly(2023, 1, 20), shevat.Date);
		Assert.Equal(6, shevat.Astronomical.DateTime.Hour);
		Assert.Equal(43, shevat.Astronomical.DateTime.Minute);
		LastVisible iyar = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2033, 4, 30)));
		Assert.Equal(new DateOnly(2033, 4, 27), iyar.Date);
		LastVisible tevet = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2033, 12, 22)));
		LastVisible tevetErev = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2033, 12, 21)));
		Assert.Equal(tevet, tevetErev);
		Assert.Equal(new DateOnly(2033, 12, 20), tevet.Date);
	}

	[Fact]
	public void ForInvisibleMoon_nisan_2026_matches_engine()
	{
		InvisibleMoon row = Assert.Single(NewMoon.ForInvisibleMoon(new DateOnly(2026, 3, 20)));
		Assert.Equal(new DateOnly(2026, 3, 18), row.Date);
		Assert.Equal(6, row.Astronomical.DateTime.Hour);
		Assert.Equal(17, row.Astronomical.DateTime.Minute);
		Assert.Equal(93, row.Astronomical.Azimuth);
		Assert.Equal(0.3, row.Astronomical.PercentVisible);
		Assert.Equal(new Uri("https://www.timeanddate.com/moon/usa/phoenix?month=3&year=2026"), row.Astronomical.Uri);
		LastVisible last = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2026, 3, 19)));
		Assert.Equal(new DateOnly(2026, 3, 17), last.Date);
	}

	[Fact]
	public void ForLastVisible_nisan_matches_markdown()
	{
		LastVisible row = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2027, 4, 8)));
		Assert.Equal(new DateOnly(2027, 4, 5), row.Date);
		Assert.Equal(5, row.Astronomical.DateTime.Hour);
		Assert.Equal(15, row.Astronomical.DateTime.Minute);
		Assert.Equal(88, row.Astronomical.Azimuth);
		Assert.Equal(1.8, row.Astronomical.PercentVisible);
		Assert.Equal(new Uri("https://www.timeanddate.com/moon/usa/phoenix?month=4&year=2027"), row.Astronomical.Uri);
		InvisibleMoon invisible = Assert.Single(NewMoon.ForInvisibleMoon(new DateOnly(2027, 4, 7)));
		Assert.Equal(new DateOnly(2027, 4, 6), invisible.Date);
		Assert.Equal(5, invisible.Astronomical.DateTime.Hour);
		Assert.Equal(42, invisible.Astronomical.DateTime.Minute);
		Assert.Equal(81, invisible.Astronomical.Azimuth);
		Assert.Equal(0.2, invisible.Astronomical.PercentVisible);
	}

	[Fact]
	public void August_early_and_elul_are_distinct_lunations()
	{
		LastVisible av = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2027, 8, 3)));
		LastVisible elul = Assert.Single(NewMoon.ForLastVisible(new DateOnly(2027, 9, 2)));
		Assert.Equal(new DateOnly(2027, 8, 1), av.Date);
		Assert.Equal(new DateOnly(2027, 8, 30), elul.Date);
		InvisibleMoon avInv = Assert.Single(NewMoon.ForInvisibleMoon(new DateOnly(2027, 8, 2)));
		InvisibleMoon elulInv = Assert.Single(NewMoon.ForInvisibleMoon(new DateOnly(2027, 9, 1)));
		Assert.Equal(new DateOnly(2027, 8, 2), avInv.Date);
		Assert.Equal(new DateOnly(2027, 8, 31), elulInv.Date);
	}
}