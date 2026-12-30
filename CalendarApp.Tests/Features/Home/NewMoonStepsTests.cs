using CalendarApp.Features.Home;

namespace CalendarApp.Tests.Features.Home;

public class NewMoonStepsTests
{
	[Fact]
	public void Iyar_2027_erev_matches_the_declared_new_moon_table()
	{
		IReadOnlyList<NewMoonStep> rows = NewMoonSteps.ForErev(new DateOnly(2027, 5, 6));
		Assert.Equal(3, rows.Count);

		NewMoonStep last = rows[0];
		Assert.Equal("1. Last Visible Moon", last.Step);
		Assert.Equal("May 5", last.Date);
		Assert.Equal("04:43 am", last.Time);
		Assert.Equal("70°", last.Azimuth);
		Assert.Equal("0.8%", last.Illum);

		NewMoonStep invisible = rows[1];
		Assert.Equal("2. Invisible Moon", invisible.Step);
		Assert.Equal("May 6", invisible.Date);
		Assert.Equal("05:22 am", invisible.Time);
		Assert.Equal("64°", invisible.Azimuth);
		Assert.Equal("0.4%", invisible.Illum);

		NewMoonStep declared = rows[2];
		Assert.Equal("3. New Moon Declared", declared.Step);
		Assert.Equal("May 6", declared.Date);
		Assert.Equal("sunset", declared.Time);
		Assert.Equal("N/A", declared.Azimuth);
		Assert.Equal("N/A", declared.Illum);
	}
}