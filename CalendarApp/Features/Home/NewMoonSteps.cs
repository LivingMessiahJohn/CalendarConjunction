using System.Globalization;
using CalendarApp.Constants;
using MoonLookup = CalendarApp.Constants.NewMoon;

namespace CalendarApp.Features.Home;

public sealed record NewMoonStep(string Step, string Date, string Time, string Azimuth, string Illum);

public static class NewMoonSteps
{
	private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
	internal const string NotApplicable = "N/A";
	internal const string Sunset = "sunset";

	public static IReadOnlyList<NewMoonStep> ForErev(DateOnly erev)
	{
		LastVisible? last = FirstOrNull(MoonLookup.ForLastVisible(erev))
			?? FirstOrNull(MoonLookup.ForLastVisible(erev.AddDays(1)));
		InvisibleMoon? invisible = FirstOrNull(MoonLookup.ForInvisibleMoon(erev))
			?? FirstOrNull(MoonLookup.ForInvisibleMoon(erev.AddDays(1)));

		return
		[
			new(
				"1. Last Visible Moon",
				FormatDate(last?.Date),
				FormatTime(last?.Astronomical.DateTime),
				FormatAzimuth(last?.Astronomical.Azimuth),
				FormatIllum(last?.Astronomical.PercentVisible)),
			new(
				"2. Invisible Moon",
				FormatDate(invisible?.Date),
				FormatTime(invisible?.Astronomical.DateTime),
				FormatAzimuth(invisible?.Astronomical.Azimuth),
				FormatIllum(invisible?.Astronomical.PercentVisible)),
			new(
				"3. New Moon Declared",
				FormatDate(erev),
				Sunset,
				NotApplicable,
				NotApplicable)
		];
	}

	private static T? FirstOrNull<T>(IReadOnlyList<T> rows) where T : class =>
		rows.Count > 0 ? rows[0] : null;

	private static string FormatDate(DateOnly? date) =>
		date is DateOnly value ? value.ToString("MMM d", Culture) : NotApplicable;

	private static string FormatTime(DateTime? dateTime) =>
		dateTime is DateTime value ? value.ToString("hh:mm tt", Culture).ToLowerInvariant() : NotApplicable;

	private static string FormatAzimuth(double? degrees) =>
		degrees is double value ? $"{value.ToString("0", Culture)}°" : NotApplicable;

	private static string FormatIllum(double? percent) =>
		percent is double value ? $"{value.ToString("0.0", Culture)}%" : NotApplicable;
}