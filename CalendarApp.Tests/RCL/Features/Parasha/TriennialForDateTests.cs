using RCL.Features.Parasha.Enums;

namespace CalendarApp.Tests.RCL.Features.Parasha;

public class TriennialForDateTests
{
	[Theory]
	[InlineData(2024, 10, 26, 1)]
	[InlineData(2026, 11, 21, 109)]
	[InlineData(2027, 10, 9, 155)]
	[InlineData(2027, 10, 16, 1)]
	[InlineData(2027, 10, 23, 2)]
	public void ForDate_maps_cycle_Saturdays_including_the_restart_after_Deu_34(int year, int month, int day, int value)
	{
		var reading = Triennial.ForDate(new DateOnly(year, month, day));

		Assert.NotNull(reading);
		Assert.Equal(value, reading.Value);
	}

	[Fact]
	public void ForDate_restarts_at_Gen_1_1_to_2_3_on_the_Saturday_after_Deu_34()
	{
		var last = Triennial.ForDate(new DateOnly(2027, 10, 9));
		var next = Triennial.ForDate(new DateOnly(2027, 10, 16));

		Assert.Equal(Triennial.Deu_34, last);
		Assert.Equal(Triennial.Gen_01, next);
		Assert.Equal("1:1-2:3", next!.TorahVerse.ChapterVerse);
	}

	[Fact]
	public void ForDate_matches_every_first_cycle_DateOnly_and_the_following_cycle()
	{
		var weeks = Triennial.List.Count;
		foreach (var item in Triennial.List)
		{
			Assert.Equal(item, Triennial.ForDate(item.DateOnly));
			Assert.Equal(item, Triennial.ForDate(item.DateOnly.AddDays(weeks * 7)));
		}
	}

	[Theory]
	[InlineData(2024, 10, 19)]
	[InlineData(2027, 10, 10)]
	[InlineData(2027, 10, 15)]
	public void ForDate_returns_null_before_the_seed_or_off_the_weekly_cadence(int year, int month, int day)
	{
		Assert.Null(Triennial.ForDate(new DateOnly(year, month, day)));
	}
}
