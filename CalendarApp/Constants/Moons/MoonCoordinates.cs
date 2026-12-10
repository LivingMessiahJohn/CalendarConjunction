namespace CalendarApp.Constants.Moons;

// Observation dates are one and two Phoenix civil days before the Rosh Kodesh anchor.
// Nisan 5862 anchor 2026-03-20 uses 2026-03-18 and 2026-03-19.
public enum InstanceType
{
	Moonset2DaysBefore = 1,
	Moonset1DayBefore = 2,
	Moonrise2DaysBefore = 3,
	Moonrise1DayBefore = 4,
}

public sealed record Coordinates(
	InstanceType Instance,
	int HebrewYear,
	int MoonId,
	DateOnly RoshKodesh,
	DateOnly Date,
	TimeOnly Time,
	double AzimuthDegrees,
	double PercentVisible,
	bool Visible);

public static partial class MoonCoordinates
{
	public const string Source =
		"CosineKitty.AstronomyEngine 2.1.19; Phoenix Sky Harbor 33.4373N 112.0078W 346m; geometric sun altitude < 0";

	private static readonly Lazy<Dictionary<DateOnly, Coordinates[]>> Index = new(BuildIndex);

	public static IReadOnlyList<Coordinates> ForRoshKodesh(DateOnly roshKodesh)
	{
		if (Index.Value.TryGetValue(roshKodesh, out var rows))
		{
			return rows;
		}

		return [];
	}

	private static Dictionary<DateOnly, Coordinates[]> BuildIndex()
	{
		return All
			.GroupBy(row => row.RoshKodesh)
			.ToDictionary(
				group => group.Key,
				group => group.OrderBy(row => (int)row.Instance).ToArray());
	}
}
