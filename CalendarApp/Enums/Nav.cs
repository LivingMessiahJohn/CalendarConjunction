using Ardalis.SmartEnum;

namespace CalendarApp.Enums;

public abstract class Nav : SmartEnum<Nav>
{
	#region Id's
	private static class Id
	{
		internal const int Home = 1;
		internal const int YearSummary = 2;
		internal const int Planner = 3;
		internal const int Roshkodesh = 4;
		internal const int Constellations = 5;
		internal const int MonthDaysDiff = 6;
		internal const int About = 7;
		internal const int NewMoonSmokeTest = 8;
	}
	#endregion

	#region Declared Public Instances
	public static readonly Nav Home = new HomeSE();
	public static readonly Nav YearSummary = new YearSummarySE();
	public static readonly Nav Planner = new PlannerSE();
	public static readonly Nav Roshkodesh = new RoshkodeshSE();
	public static readonly Nav Constellations = new ConstellationsSE();
	public static readonly Nav MonthDaysDiff = new MonthDaysDiffSE();
	public static readonly Nav About = new AboutSE();
	public static readonly Nav NewMoonSmokeTest = new NewMoonSmokeTestSE();
	#endregion

	private Nav(string name, int value) : base(name, value) { }

	#region Extra Fields
	public abstract string Index { get; }
	public abstract string Title { get; }
	public abstract string Icon { get; }
	public abstract int Sort { get; }

	//public abstract bool Disabled { get; }
	//public string DisabledHtml => $"{(Disabled ? " disabled" : "")}";
	//public string TextColor => $"{(Disabled ? " text-black-50" : "text-primary")}";
	#endregion

	#region Private Instantiation
	private sealed class HomeSE : Nav
	{
		public HomeSE() : base($"{nameof(Id.Home)}", Id.Home) { }
		public override string Index => "/";
		public override string Title => "Calendar";
		public override string Icon => "far fa-calendar-alt";
		public override int Sort => Id.Home;
		//public override bool Disabled => false;
	}

	private sealed class YearSummarySE : Nav
	{
		public YearSummarySE() : base($"{nameof(Id.YearSummary)}", Id.YearSummary) { }
		public override string Index => "/summary";
		public override string Title => "Year Summary";
		public override string Icon => "fa-solid fa-list";
		public override int Sort => Id.YearSummary;
		//public override bool Disabled => false;
	}

	private sealed class PlannerSE : Nav
	{
		public PlannerSE() : base($"{nameof(Id.Planner)}", Id.Planner) { }
		public override string Index => "/planner";
		public override string Title => "Planner";
		public override string Icon => "far fa-map";
		public override int Sort => Id.Planner;
		//public override bool Disabled => false;
	}

	private sealed class RoshkodeshSE : Nav
	{
		public RoshkodeshSE() : base($"{nameof(Id.Roshkodesh)}", Id.Roshkodesh) { }
		public override string Index => "/roshkodesh";
		public override string Title => "Roshkodesh";
		public override string Icon => "fa-regular fa-moon";
		public override int Sort => Id.Roshkodesh;
		//public override bool Disabled => false;
	}

	private sealed class ConstellationsSE : Nav
	{
		public ConstellationsSE() : base($"{nameof(Id.Constellations)}", Id.Constellations) { }
		public override string Index => "/constellations";
		public override string Title => "Constellations";
		public override string Icon => "fa-solid fa-star";
		public override int Sort => Id.Constellations;
		//public override bool Disabled => false;
	}

	private sealed class MonthDaysDiffSE : Nav
	{
		public MonthDaysDiffSE() : base($"{nameof(Id.MonthDaysDiff)}", Id.MonthDaysDiff) { }
		public override string Index => "/MonthDaysDiff";
		public override string Title => "Month Days Diff";
		public override string Icon => "far fa-calendar-check";
		public override int Sort => Id.MonthDaysDiff;
		//public override bool Disabled => false;
	}

	private sealed class AboutSE : Nav
	{
		public AboutSE() : base($"{nameof(Id.About)}", Id.About) { }
		public override string Index => "/about";
		public override string Title => "About";
		public override string Icon => "fa-solid fa-circle-info";
		public override int Sort => Id.About;
		//public override bool Disabled => false;
	}

	private sealed class NewMoonSmokeTestSE : Nav
	{
		public NewMoonSmokeTestSE() : base($"{nameof(Id.NewMoonSmokeTest)}", Id.NewMoonSmokeTest) { }
		public override string Index => "/NewMoonSmokeTest";
		public override string Title => "New Moon Smoke Test";
		public override string Icon => "fa-solid fa-flask";
		public override int Sort => Id.NewMoonSmokeTest;
	}
	#endregion
}
