namespace CalendarApp.Enums;

public static class YearHelper
{
	public const int Default = 5863;

	// Shevat 2023-01-22 and Adar 2023-02-21. GetGregorianYear is 2022, so this year stays out of HebrewYears.
	public const int Year5858 = 5858;

	public static readonly List<int> HebrewYears =
	[
		5859, // 2023
		5860, // 2024
		5861, // 2025
		5862,
		5863,
		5864,
		5865,
		5866,
		5867,
		5868,
		5869
	];

	public static int Min => HebrewYears[0];
	public static int Max => HebrewYears[^1]; // The ^ operator counts backward from the end; i.e. HebrewYears[HebrewYears.Count - 1].

	public static readonly IReadOnlyList<int> AnchorYears = [Year5858, .. HebrewYears];
	public static string Range => $"{Min}-{Max}";

	private const int Offset = 3836;

	public static int GetGregorianYear(int hebrewYear) { return hebrewYear - Offset; }
	// First anchor is Shevat on 2023-01-22. GetGregorianYear(Year5858) is 2022, and 2022 has no anchors.
	public static readonly DateOnly MinDate = new(2023, 1, 1);
	public static readonly DateOnly MaxDate = DateOnly.Parse($"{GetGregorianYear(Max)}-12-31");
}