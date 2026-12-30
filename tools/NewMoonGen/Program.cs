using System.Globalization;
using System.Text;
using CalendarApp.Enums;
using CosineKitty;

namespace NewMoonGen;

public static class Program
{
	private const double Latitude = 33.4373;
	private const double Longitude = -112.0078;
	private const double ElevationMeters = 346;
	private const double LastVisibleIllumination = 1.0;

	private static readonly Dictionary<DateOnly, Override> TimeAndDate2027 = new()
	{
		[new(2027, 1, 9)] = new(new(2027, 1, 6), 6, 55, 123, 1.1, new(2027, 1, 7), 7, 39, 121, 0.1),
		[new(2027, 2, 8)] = new(new(2027, 2, 5), 6, 53, 115, 0.7, new(2027, 2, 6), 7, 24, 109, 0.0),
		[new(2027, 3, 9)] = new(new(2027, 3, 6), 5, 54, 106, 2.6, new(2027, 3, 7), 6, 21, 99, 0.4),
		[new(2027, 4, 8)] = new(new(2027, 4, 5), 5, 15, 88, 1.8, new(2027, 4, 6), 5, 42, 81, 0.2),
		[new(2027, 5, 7)] = new(new(2027, 5, 5), 4, 43, 70, 0.8, new(2027, 5, 6), 5, 22, 64, 0.4),
		[new(2027, 6, 6)] = new(new(2027, 6, 3), 3, 56, 61, 1.8, new(2027, 6, 4), 4, 48, 58, 0.1),
		[new(2027, 7, 5)] = new(new(2027, 7, 2), 3, 29, 57, 2.9, new(2027, 7, 3), 4, 36, 58, 0.2),
		[new(2027, 8, 3)] = new(new(2027, 8, 1), 4, 38, 63, 0.6, new(2027, 8, 2), 5, 54, 69, 0.3),
		[new(2027, 9, 2)] = new(new(2027, 8, 30), 4, 42, 73, 1.4, new(2027, 8, 31), 5, 55, 81, 0.1),
		[new(2027, 10, 1)] = new(new(2027, 9, 28), 4, 43, 85, 2.7, new(2027, 9, 29), 5, 52, 94, 0.3),
		[new(2027, 10, 31)] = new(new(2027, 10, 28), 5, 49, 106, 1.0, new(2027, 10, 29), 6, 56, 112, 0.3),
		[new(2027, 11, 29)] = new(new(2027, 11, 26), 5, 48, 115, 2.4, new(2027, 11, 27), 6, 52, 120, 0.3),
		[new(2027, 12, 29)] = new(new(2027, 12, 26), 6, 42, 123, 1.2, new(2027, 12, 27), 7, 33, 122, 0.0)
	};

	public static int Main()
	{
		Observer observer = new(Latitude, Longitude, ElevationMeters);
		TimeZoneInfo zone = PhoenixZone();
		List<Row> rows = [];

		foreach (Moon moon in Moon.List.OrderBy(item => item.Value))
		{
			foreach (KeyValuePair<int, DateOnly> entry in moon.Dates.OrderBy(item => item.Value))
			{
				if (entry.Value == DateOnly.MinValue)
				{
					continue;
				}

				rows.Add(Build(moon.Name, entry.Value, observer, zone));
			}
		}

		rows = [.. rows.OrderBy(row => row.RoshKodesh)];
		string output = Path.Combine(FindRepoRoot(), "CalendarApp", "Constants", "NewMoon.Data.cs");
		Write(output, rows);
		Console.WriteLine($"Wrote {rows.Count} lunations to {output}");
		foreach (Row row in rows.Where(item => item.RoshKodesh.Year == 2027))
		{
			Console.WriteLine($"{row.Moon} {row.RoshKodesh:yyyy-MM-dd} LV {row.Last.Date:yyyy-MM-dd} {row.Last.Local:HH:mm} Inv {row.Invisible.Date:yyyy-MM-dd} {row.Invisible.Local:HH:mm} {row.Source}");
		}

		if (TimeAndDate2027.Count != rows.Count(row => row.RoshKodesh.Year == 2027))
		{
			Console.Error.WriteLine("2027 override count does not match generated 2027 Rosh Kodesh rows.");
			return 1;
		}

		return 0;
	}

	private static Row Build(string moon, DateOnly roshKodesh, Observer observer, TimeZoneInfo zone)
	{
		if (TimeAndDate2027.TryGetValue(roshKodesh, out Override? tad))
		{
			return new Row(
				moon,
				roshKodesh,
				new Sighting(tad.LastDate, tad.LastDate.ToDateTime(new TimeOnly(tad.LastHour, tad.LastMinute)), tad.LastAzimuth, tad.LastIllum),
				new Sighting(tad.InvisibleDate, tad.InvisibleDate.ToDateTime(new TimeOnly(tad.InvisibleHour, tad.InvisibleMinute)), tad.InvisibleAzimuth, tad.InvisibleIllum),
				"timeanddate.com");
		}

		(Sighting last, Sighting invisible) = PairFromEngine(roshKodesh, observer, zone);
		return new Row(moon, roshKodesh, last, invisible, "AstronomyEngine");
	}

	private static (Sighting Last, Sighting Invisible) PairFromEngine(DateOnly roshKodesh, Observer observer, TimeZoneInfo zone)
	{
		List<Sighting> days = [];
		for (int offset = -5; offset <= 1; offset++)
		{
			Sighting? rise = TryMoonrise(roshKodesh.AddDays(offset), observer, zone);
			if (rise is not null)
			{
				days.Add(rise);
			}
		}

		if (days.Count == 0)
		{
			throw new InvalidOperationException($"No moonrise near {roshKodesh:yyyy-MM-dd}.");
		}

		int minIndex = 0;
		for (int i = 1; i < days.Count; i++)
		{
			if (days[i].PercentVisible < days[minIndex].PercentVisible)
			{
				minIndex = i;
			}
		}

		int lastIndex = -1;
		for (int i = 0; i <= minIndex; i++)
		{
			if (days[i].SunDown && days[i].PercentVisible >= LastVisibleIllumination)
			{
				lastIndex = i;
			}
		}

		if (lastIndex < 0)
		{
			throw new InvalidOperationException($"No last-visible moonrise before {roshKodesh:yyyy-MM-dd}.");
		}

		if (lastIndex + 1 >= days.Count)
		{
			throw new InvalidOperationException($"No invisible moonrise after last visible for {roshKodesh:yyyy-MM-dd}.");
		}

		return (days[lastIndex], days[lastIndex + 1]);
	}

	private static Sighting? TryMoonrise(DateOnly date, Observer observer, TimeZoneInfo zone)
	{
		DateTime localMidnight = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
		AstroTime start = new(TimeZoneInfo.ConvertTimeToUtc(localMidnight, zone));
		AstroTime? found = Astronomy.SearchRiseSet(Body.Moon, observer, Direction.Rise, start, 1.0);
		if (found is null)
		{
			return null;
		}

		DateTime utc = found.ToUtcDateTime();
		DateTime local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone);
		if (DateOnly.FromDateTime(local) != date)
		{
			return null;
		}

		DateTime rounded = RoundToMinute(local);
		Topocentric moonHorizon = HorizonOf(Body.Moon, found, observer, Refraction.Normal);
		Topocentric sunHorizon = HorizonOf(Body.Sun, found, observer, Refraction.None);
		double azimuth = Math.Round(NormalizeAzimuth(moonHorizon.azimuth), 0, MidpointRounding.AwayFromZero);
		if (azimuth >= 360.0)
		{
			azimuth = 0;
		}

		double percent = Math.Clamp(
			Math.Round(Astronomy.Illumination(Body.Moon, found).phase_fraction * 100.0, 1, MidpointRounding.AwayFromZero),
			0,
			100);
		return new Sighting(date, rounded, azimuth, percent, sunHorizon.altitude < 0);
	}

	private static void Write(string output, IReadOnlyList<Row> rows)
	{
		StringBuilder text = new();
		text.AppendLine("// Generated by tools/NewMoonGen. Do not edit.");
		text.AppendLine("// 2027 rows are from timeanddate.com Phoenix. Other years use CosineKitty.AstronomyEngine 2.1.19");
		text.AppendLine("// (last waning moonrise with illumination >= 1.0% while geometric sun altitude is below 0).");
		text.AppendLine("namespace CalendarApp.Constants;");
		text.AppendLine();
		text.AppendLine("public static partial class NewMoon");
		text.AppendLine("{");
		text.AppendLine("\tprivate static readonly Lunation[] Lunations =");
		text.AppendLine("\t[");

		int? previousYear = null;
		foreach (Row row in rows)
		{
			if (previousYear != row.RoshKodesh.Year)
			{
				text.Append("\t\t// ").Append(row.RoshKodesh.Year).Append(' ').AppendLine(row.Source);
				previousYear = row.RoshKodesh.Year;
			}

			text.Append("\t\tPair(")
				.Append(Date(row.RoshKodesh)).Append(", ")
				.Append(Date(row.Last.Date)).Append(", ")
				.Append(row.Last.Local.Hour).Append(", ")
				.Append(row.Last.Local.Minute).Append(", ")
				.Append(FormatAzimuth(row.Last.Azimuth)).Append(", ")
				.Append(FormatIllum(row.Last.PercentVisible)).Append(", ")
				.Append(Date(row.Invisible.Date)).Append(", ")
				.Append(row.Invisible.Local.Hour).Append(", ")
				.Append(row.Invisible.Local.Minute).Append(", ")
				.Append(FormatAzimuth(row.Invisible.Azimuth)).Append(", ")
				.Append(FormatIllum(row.Invisible.PercentVisible))
				.AppendLine("),");
		}

		text.AppendLine("\t];");
		text.AppendLine("}");

		string temp = output + ".tmp";
		string body = text.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n").TrimEnd('\r', '\n');
		File.WriteAllText(temp, body, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		File.Move(temp, output, overwrite: true);
	}

	private static string Date(DateOnly date) =>
		$"new({date.Year}, {date.Month}, {date.Day})";

	private static string FormatAzimuth(double azimuth) =>
		azimuth.ToString("0", CultureInfo.InvariantCulture);

	private static string FormatIllum(double percent) =>
		percent.ToString("0.0", CultureInfo.InvariantCulture);

	private static Topocentric HorizonOf(Body body, AstroTime time, Observer observer, Refraction refraction)
	{
		Equatorial equator = Astronomy.Equator(body, time, observer, EquatorEpoch.OfDate, Aberration.Corrected);
		return Astronomy.Horizon(time, observer, equator.ra, equator.dec, refraction);
	}

	private static DateTime RoundToMinute(DateTime local)
	{
		DateTime truncated = new(local.Year, local.Month, local.Day, local.Hour, local.Minute, 0, local.Kind);
		return local.Second >= 30 ? truncated.AddMinutes(1) : truncated;
	}

	private static double NormalizeAzimuth(double azimuth)
	{
		double degrees = azimuth % 360.0;
		if (degrees < 0)
		{
			degrees += 360.0;
		}

		return degrees >= 360.0 ? 0.0 : degrees;
	}

	private static TimeZoneInfo PhoenixZone()
	{
		foreach (string id in new[] { "America/Phoenix", "US Mountain Standard Time" })
		{
			if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out TimeZoneInfo? zone))
			{
				return zone;
			}
		}

		throw new InvalidOperationException("The Phoenix time zone was not found.");
	}

	private static string FindRepoRoot()
	{
		DirectoryInfo? dir = new(AppContext.BaseDirectory);
		while (dir is not null)
		{
			if (File.Exists(Path.Combine(dir.FullName, "CalendarApp", "Constants", "NewMoon.cs")))
			{
				return dir.FullName;
			}

			dir = dir.Parent;
		}

		throw new InvalidOperationException("Could not find CalendarApp NewMoon constants.");
	}

	private sealed record Sighting(DateOnly Date, DateTime Local, double Azimuth, double PercentVisible, bool SunDown = false);

	private sealed record Row(string Moon, DateOnly RoshKodesh, Sighting Last, Sighting Invisible, string Source);

	private sealed record Override(
		DateOnly LastDate,
		int LastHour,
		int LastMinute,
		double LastAzimuth,
		double LastIllum,
		DateOnly InvisibleDate,
		int InvisibleHour,
		int InvisibleMinute,
		double InvisibleAzimuth,
		double InvisibleIllum);
}