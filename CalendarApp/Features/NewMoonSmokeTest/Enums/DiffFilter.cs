using Ardalis.SmartEnum;

namespace CalendarApp.Features.NewMoonSmokeTest.Enums;

public abstract class DiffFilter : SmartEnum<DiffFilter>
{
	#region Id's
	private static class Id
	{
		internal const int All = 1;
		internal const int NonZero = 2;
	}
	#endregion

	#region Declared Public Instances
	public static readonly DiffFilter All = new AllSE();
	public static readonly DiffFilter NonZero = new NonZeroSE();
	#endregion

	private DiffFilter(string name, int value) : base(name, value)
	{
	}

	#region Extra Fields
	public abstract string Title { get; }
	#endregion

	private sealed class AllSE : DiffFilter
	{
		public AllSE() : base(nameof(All), Id.All) { }
		public override string Title => "All";
	}

	private sealed class NonZeroSE : DiffFilter
	{
		public NonZeroSE() : base(nameof(NonZero), Id.NonZero) { }
		public override string Title => "Not zero";
	}
}