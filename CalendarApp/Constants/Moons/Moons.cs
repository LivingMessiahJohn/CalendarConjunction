using CalendarApp.Enums;

namespace CalendarApp.Constants.Moons;

public static class Nisan // Month 1
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 3, 23),
		[YearHelper.HebrewYears[1]] = new(2024, 4, 9),
		[YearHelper.HebrewYears[2]] = new(2025, 3, 30),
		[YearHelper.HebrewYears[3]] = new(2026, 3, 20),
		[YearHelper.HebrewYears[4]] = new(2027, 4, 7),
		[YearHelper.HebrewYears[5]] = new(2028, 3, 27),
		[YearHelper.HebrewYears[6]] = new(2029, 4, 15),
		[YearHelper.HebrewYears[7]] = new(2030, 4, 4),
		[YearHelper.HebrewYears[8]] = new(2031, 3, 24),
		[YearHelper.HebrewYears[9]] = new(2032, 4, 11),
		[YearHelper.HebrewYears[10]] = new(2033, 4, 1)
	};
}

public static class Iyar // Month 2
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 4, 22),
		[YearHelper.HebrewYears[1]] = new(2024, 5, 8),
		[YearHelper.HebrewYears[2]] = new(2025, 4, 29),
		[YearHelper.HebrewYears[3]] = new(2026, 4, 18),
		[YearHelper.HebrewYears[4]] = new(2027, 5, 7),
		[YearHelper.HebrewYears[5]] = new(2028, 4, 26),
		[YearHelper.HebrewYears[6]] = new(2029, 5, 14),
		[YearHelper.HebrewYears[7]] = new(2030, 5, 4),
		[YearHelper.HebrewYears[8]] = new(2031, 4, 23),
		[YearHelper.HebrewYears[9]] = new(2032, 5, 10),
		[YearHelper.HebrewYears[10]] = new(2033, 4, 30)
	};
}

/*
Month		 Date				Next Month Date	Days	Different
Iyar - 2 04/22/2023	Sivan - 3  05/20/2023	28 
*/

public static class Sivan // Month 3
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 5, 20),  // Sivan 2023 is only 28 days old, outside the "< 29 or > 30" range
		[YearHelper.HebrewYears[1]] = new(2024, 6, 7),
		[YearHelper.HebrewYears[2]] = new(2025, 5, 28),
		[YearHelper.HebrewYears[3]] = new(2026, 5, 18),
		[YearHelper.HebrewYears[4]] = new(2027, 6, 5),
		[YearHelper.HebrewYears[5]] = new(2028, 5, 25),
		[YearHelper.HebrewYears[6]] = new(2029, 6, 13),
		[YearHelper.HebrewYears[7]] = new(2030, 6, 2),
		[YearHelper.HebrewYears[8]] = new(2031, 5, 22),
		[YearHelper.HebrewYears[9]] = new(2032, 6, 9),
		[YearHelper.HebrewYears[10]] = new(2033, 5, 29)
	};
}

public static class Tammuz // Month 4
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 6, 19),
		[YearHelper.HebrewYears[1]] = new(2024, 7, 6),
		[YearHelper.HebrewYears[2]] = new(2025, 6, 27),
		[YearHelper.HebrewYears[3]] = new(2026, 6, 16),
		[YearHelper.HebrewYears[4]] = new(2027, 7, 4),
		[YearHelper.HebrewYears[5]] = new(2028, 6, 24),
		[YearHelper.HebrewYears[6]] = new(2029, 7, 13),
		[YearHelper.HebrewYears[7]] = new(2030, 7, 2),
		[YearHelper.HebrewYears[8]] = new(2031, 6, 21),
		[YearHelper.HebrewYears[9]] = new(2032, 7, 9),
		[YearHelper.HebrewYears[10]] = new(2033, 6, 27)
	};
}

public static class Av // Month 5
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 7, 18),
		[YearHelper.HebrewYears[1]] = new(2024, 8, 5),
		[YearHelper.HebrewYears[2]] = new(2025, 7, 26),
		[YearHelper.HebrewYears[3]] = new(2026, 7, 15),
		[YearHelper.HebrewYears[4]] = new(2027, 8, 3),
		[YearHelper.HebrewYears[5]] = new(2028, 7, 23),
		[YearHelper.HebrewYears[6]] = new(2029, 8, 11),
		[YearHelper.HebrewYears[7]] = new(2030, 7, 31),
		[YearHelper.HebrewYears[8]] = new(2031, 7, 20),
		[YearHelper.HebrewYears[9]] = new(2032, 8, 7),
		[YearHelper.HebrewYears[10]] = new(2033, 7, 27)
	};
}

public static class Elul // Month 6
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 8, 17),
		[YearHelper.HebrewYears[1]] = new(2024, 9, 4),
		[YearHelper.HebrewYears[2]] = new(2025, 8, 25),
		[YearHelper.HebrewYears[3]] = new(2026, 8, 14),
		[YearHelper.HebrewYears[4]] = new(2027, 9, 1), 
		[YearHelper.HebrewYears[5]] = new(2028, 8, 21),
		[YearHelper.HebrewYears[6]] = new(2029, 9, 9), 
		[YearHelper.HebrewYears[7]] = new(2030, 8, 30),
		[YearHelper.HebrewYears[8]] = new(2031, 8, 19),
		[YearHelper.HebrewYears[9]] = new(2032, 9, 6),
		[YearHelper.HebrewYears[10]] = new(2033, 8, 25)
	};
}

public static class Tishri // Month 7
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 9, 16),
		[YearHelper.HebrewYears[1]] = new(2024, 10, 3),
		[YearHelper.HebrewYears[2]] = new(2025, 9, 23),
		[YearHelper.HebrewYears[3]] = new(2026, 9, 12),
		[YearHelper.HebrewYears[4]] = new(2027, 9, 30), 
		[YearHelper.HebrewYears[5]] = new(2028, 9, 20),
		[YearHelper.HebrewYears[6]] = new(2029, 10, 9),
		[YearHelper.HebrewYears[7]] = new(2030, 9, 28),
		[YearHelper.HebrewYears[8]] = new(2031, 9, 18),
		[YearHelper.HebrewYears[9]] = new(2032, 10, 5),
		[YearHelper.HebrewYears[10]] = new(2033, 9, 24)
	};
}

public static class Heshvan // Month 8
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 10, 15),
		[YearHelper.HebrewYears[1]] = new(2024, 11, 2),
		[YearHelper.HebrewYears[2]] = new(2025, 10, 23),
		[YearHelper.HebrewYears[3]] = new(2026, 10, 12),
		[YearHelper.HebrewYears[4]] = new(2027, 10, 30), 
		[YearHelper.HebrewYears[5]] = new(2028, 10, 19),
		[YearHelper.HebrewYears[6]] = new(2029, 11, 7),
		[YearHelper.HebrewYears[7]] = new(2030, 10, 28),
		[YearHelper.HebrewYears[8]] = new(2031, 10, 17),
		[YearHelper.HebrewYears[9]] = new(2032, 11, 4),
		[YearHelper.HebrewYears[10]] = new(2033, 10, 23)
	};
}

public static class Kislev // Month 9
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 11, 14),
		[YearHelper.HebrewYears[1]] = new(2024, 12, 1),
		[YearHelper.HebrewYears[2]] = new(2025, 11, 21),
		[YearHelper.HebrewYears[3]] = new(2026, 11, 10),
		[YearHelper.HebrewYears[4]] = new(2027, 11, 28), 
		[YearHelper.HebrewYears[5]] = new(2028, 11, 18),
		[YearHelper.HebrewYears[6]] = new(2029, 12, 7),
		[YearHelper.HebrewYears[7]] = new(2030, 11, 26),
		[YearHelper.HebrewYears[8]] = new(2031, 11, 16),
		[YearHelper.HebrewYears[9]] = new(2032, 12, 4),
		[YearHelper.HebrewYears[10]] = new(2033, 11, 22)
	};
}

public static class Tevet // Month 10
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2023, 12, 13),
		[YearHelper.HebrewYears[1]] = new(2024, 12, 31),
		[YearHelper.HebrewYears[2]] = new(2025, 12, 21),
		[YearHelper.HebrewYears[3]] = new(2026, 12, 10),
		[YearHelper.HebrewYears[4]] = new(2027, 12, 28), 
		[YearHelper.HebrewYears[5]] = new(2028, 12, 17),
		[YearHelper.HebrewYears[6]] = new(2030, 1, 5),
		[YearHelper.HebrewYears[7]] = new(2030, 12, 26),
		[YearHelper.HebrewYears[8]] = new(2031, 12, 15),
		[YearHelper.HebrewYears[9]] = new(2033, 1, 2),
		[YearHelper.HebrewYears[10]] = new(2033, 12, 22)
	};
}

public static class Shevat // Month 11
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.Year5858] = new(2023, 1, 22),
		[YearHelper.HebrewYears[0]] = new(2024, 1, 11),
		[YearHelper.HebrewYears[1]] = new(2025, 1, 30),
		[YearHelper.HebrewYears[2]] = new(2026, 1, 20),
		[YearHelper.HebrewYears[3]] = new(2027, 1, 8),
		[YearHelper.HebrewYears[4]] = new(2028, 1, 28), 
		[YearHelper.HebrewYears[5]] = new(2029, 1, 16),
		[YearHelper.HebrewYears[6]] = new(2030, 2, 4),
		[YearHelper.HebrewYears[7]] = new(2031, 1, 24),
		[YearHelper.HebrewYears[8]] = new(2032, 1, 14),
		[YearHelper.HebrewYears[9]] = new(2033, 2, 1)
	};
}

public static class Adar // Month 12
{
	//private static readonly DateOnly Year8 = DateOnly.Parse("2033-03-31");

	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.Year5858] = new(2023, 2, 21),
		[YearHelper.HebrewYears[0]] = new(2024, 2, 10),
		[YearHelper.HebrewYears[1]] = new(2025, 3, 1),
		[YearHelper.HebrewYears[2]] = new(2026, 2, 18),
		[YearHelper.HebrewYears[3]] = new(2027, 2, 7),
		[YearHelper.HebrewYears[4]] = new(2028, 2, 26), 
		[YearHelper.HebrewYears[5]] = new(2029, 2, 14),
		[YearHelper.HebrewYears[6]] = new(2030, 3, 5),
		[YearHelper.HebrewYears[7]] = new(2031, 2, 23),
		[YearHelper.HebrewYears[8]] = new(2032, 2, 12),
		[YearHelper.HebrewYears[9]] = new(2033, 3, 2)
	};
}

public static class Adar2 // Month 13
{
	public static readonly Dictionary<int, DateOnly> Dates = new()
	{
		[YearHelper.HebrewYears[0]] = new(2024, 3, 11), // 5859
		[YearHelper.HebrewYears[3]] = new(2027, 3, 8),  // 5862
		[YearHelper.HebrewYears[5]] = new(2029, 3, 16), // 5864
		[YearHelper.HebrewYears[9]] = new(2032, 3, 12)  // 5868
	};
}