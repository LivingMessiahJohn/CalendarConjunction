using Ardalis.SmartEnum;

namespace CalendarApp.Features.Constellations.Enums;

public abstract class Direction : SmartEnum<Direction>
{
	#region Id's
	private static class Id
	{
		internal const int Previous = 1;
		internal const int Next = 2;
	}
	#endregion

	#region Declared Public Instances
	public static readonly Direction Previous = new PreviousSE();
	public static readonly Direction Next = new NextSE();
	#endregion

	private Direction(string name, int value) : base(name, value) { }

	#region Extra Fields
	public abstract string Icon { get; }
	public abstract string KeyboardKey { get; }
	public abstract string NavCss { get; }
	public abstract string AriaLabel { get; }
	public abstract int Step { get; }
	#endregion

	private sealed class PreviousSE : Direction
	{
		public PreviousSE() : base(nameof(Previous), Id.Previous) { }
		public override string Icon => "fa-solid fa-chevron-left";
		public override string KeyboardKey => "ArrowLeft";
		public override string NavCss => "constellation-nav constellation-nav-prev";
		public override string AriaLabel => "Previous image";
		public override int Step => -1;
	}

	private sealed class NextSE : Direction
	{
		public NextSE() : base(nameof(Next), Id.Next) { }
		public override string Icon => "fa-solid fa-chevron-right";
		public override string KeyboardKey => "ArrowRight";
		public override string NavCss => "constellation-nav constellation-nav-next";
		public override string AriaLabel => "Next image";
		public override int Step => 1;
	}
}
