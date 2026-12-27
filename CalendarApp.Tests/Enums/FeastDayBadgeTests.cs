using CalendarApp.Enums;

namespace CalendarApp.Tests.Enums;

public class FeastDayBadgeTests
{
	[Fact]
	public void BadgeCss_outlines_only_sabbath_titles()
	{
		Assert.False(IsOutlined(FeastDay.LambSelected.BadgeCss));
		Assert.False(IsOutlined(FeastDay.Seder.BadgeCss));
		Assert.False(IsOutlined(FeastDay.Hanukkah.BadgeCss));
		Assert.False(IsOutlined(FeastDay.Purim.BadgeCss));
		Assert.False(IsOutlined(FeastDay.Omer.BadgeCss));
		Assert.Contains("text-black", FeastDay.Omer.BadgeCss, StringComparison.Ordinal);
		Assert.DoesNotContain("text-black-50", FeastDay.Omer.BadgeCss, StringComparison.Ordinal);

		Assert.True(IsOutlined(FeastDay.Matzot.BadgeCss));
		Assert.True(IsOutlined(FeastDay.Shavuot.BadgeCss));
		Assert.True(IsOutlined(FeastDay.YomTeruah.BadgeCss));
		Assert.True(IsOutlined(FeastDay.YomKippur.BadgeCss));
		Assert.True(IsOutlined(FeastDay.Sukkot.BadgeCss));
	}

	[Fact]
	public void EventFlag_badge_css_matches_feast_day()
	{
		Assert.Equal(FeastDay.LambSelected.BadgeCss, EventFlag.LambSelected.BadgeCss);
		Assert.Equal(FeastDay.Seder.BadgeCss, EventFlag.Seder.BadgeCss);
		Assert.Equal(FeastDay.Hanukkah.BadgeCss, EventFlag.Hanukkah.BadgeCss);
		Assert.Equal(FeastDay.Purim.BadgeCss, EventFlag.Purim.BadgeCss);
		Assert.Equal(FeastGroupBadgeColor.Purim.Icon, FeastGroupBadgeColor.Purim.Title);
	}

	private static bool IsOutlined(string css) =>
		css.Contains("bg-transparent", StringComparison.Ordinal);
}
