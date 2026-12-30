namespace CalendarApp.Constants;

// Phoenix Sky Harbor, America/Phoenix (MST, UTC-7, no DST).
// Last visible waning-crescent moonrise and the next morning that is not visible.
// 2027 rows are from timeanddate.com; other years are CosineKitty.AstronomyEngine
// (last waning moonrise with illumination >= 1.0% while the sun is still down).
public static partial class NewMoon
{
	private static readonly Dictionary<DateOnly, LastVisible> LastVisibleIndex;

	public static IReadOnlyDictionary<DateOnly, InvisibleMoon> InvisibleMoonIndex { get; }

	static NewMoon()
	{
		LastVisibleIndex = [];
		Dictionary<DateOnly, InvisibleMoon> invisible = [];
		foreach (Lunation lunation in Lunations)
		{
			Add(lunation.RoshKodesh, lunation, invisible);
			Add(lunation.RoshKodesh.AddDays(-1), lunation, invisible);
		}

		InvisibleMoonIndex = invisible;
	}

	public static IReadOnlyList<LastVisible> ForLastVisible(DateOnly calendarDate)
	{
		return LastVisibleIndex.TryGetValue(calendarDate, out LastVisible? row) ? [row] : [];
	}

	public static IReadOnlyList<InvisibleMoon> ForInvisibleMoon(DateOnly calendarDate)
	{
		return InvisibleMoonIndex.TryGetValue(calendarDate, out InvisibleMoon? row) ? [row] : [];
	}

	private static void Add(DateOnly calendarDate, Lunation lunation, Dictionary<DateOnly, InvisibleMoon> invisible)
	{
		LastVisibleIndex[calendarDate] = lunation.Last;
		invisible[calendarDate] = lunation.Invisible;
	}

	private static Lunation Pair(
		DateOnly roshKodesh,
		DateOnly lastDate,
		int lastHour,
		int lastMinute,
		double lastAzimuth,
		double lastIllum,
		DateOnly invisibleDate,
		int invisibleHour,
		int invisibleMinute,
		double invisibleAzimuth,
		double invisibleIllum)
	{
		Uri uri = Phoenix(lastDate.Month, lastDate.Year);
		return new Lunation(
			roshKodesh,
			new LastVisible(lastDate, Moonrise(lastDate, lastHour, lastMinute, lastAzimuth, lastIllum, uri)),
			new InvisibleMoon(invisibleDate, Moonrise(invisibleDate, invisibleHour, invisibleMinute, invisibleAzimuth, invisibleIllum, uri)));
	}

	private static AstronomyData Moonrise(DateOnly date, int hour, int minute, double azimuth, double percentVisible, Uri uri)
	{
		return new AstronomyData(
			date.ToDateTime(new TimeOnly(hour, minute), DateTimeKind.Unspecified),
			azimuth,
			percentVisible,
			uri);
	}

	private static Uri Phoenix(int month, int year)
	{
		return new Uri($"https://www.timeanddate.com/moon/usa/phoenix?month={month}&year={year}");
	}

	private sealed record Lunation(DateOnly RoshKodesh, LastVisible Last, InvisibleMoon Invisible);
}

public record LastVisible(
	DateOnly Date,
	AstronomyData Astronomical
);

public record InvisibleMoon(
	DateOnly Date,
	AstronomyData Astronomical
);

public record AstronomyData(
	DateTime DateTime,
	double Azimuth,
	double PercentVisible,
	Uri Uri
);
