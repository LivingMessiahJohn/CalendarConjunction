using Ardalis.SmartEnum;
using CalendarApp.Enums;

namespace CalendarApp.Features.Constellations.Enums;

public abstract class ConstellationSign : SmartEnum<ConstellationSign>
{
	#region Id's
	private static class Id
	{
		internal const int Decans = 0;
		internal const int Virgo = 1;
		internal const int Libra = 2;
		internal const int Scorpio = 3;
		internal const int Sagittarius = 4;
		internal const int Capricorn = 5;
		internal const int Aquarius = 6;
		internal const int Pisces = 7;
		internal const int Aries = 8;
		internal const int Taurus = 9;
		internal const int Gemini = 10;
		internal const int Cancer = 11;
		internal const int Leo = 12;
	}
	#endregion

	#region Declared Public Instances
	public static readonly ConstellationSign Decans = new DecansSE();
	public static readonly ConstellationSign Virgo = new VirgoSE();
	public static readonly ConstellationSign Libra = new LibraSE();
	public static readonly ConstellationSign Scorpio = new ScorpioSE();
	public static readonly ConstellationSign Sagittarius = new SagittariusSE();
	public static readonly ConstellationSign Capricorn = new CapricornSE();
	public static readonly ConstellationSign Aquarius = new AquariusSE();
	public static readonly ConstellationSign Pisces = new PiscesSE();
	public static readonly ConstellationSign Aries = new AriesSE();
	public static readonly ConstellationSign Taurus = new TaurusSE();
	public static readonly ConstellationSign Gemini = new GeminiSE();
	public static readonly ConstellationSign Cancer = new CancerSE();
	public static readonly ConstellationSign Leo = new LeoSE();
	#endregion

	private ConstellationSign(string name, int value) : base(name, value) { }

	#region Extra Fields
	public abstract int? CircleOrder { get; }
	public abstract int? MonthOrder { get; }
	public abstract string Month { get; }
	public abstract string HebrewTransliteration { get; }
	public abstract string HebrewWord { get; }
	public abstract string Verses { get; }
	public abstract string Meaning { get; }
	public abstract string KeyIdea { get; }
	public abstract string MainStars { get; }
	public abstract string Image { get; }
	public virtual bool IsZodiac => true;
	public virtual string Title => Name;
	#endregion

	#region Extra Properties
	public string ImageSrc => $"images/constellations/{Image}";

	public static IReadOnlyList<ConstellationSign> Zodiac =>
		[.. List.Where(sign => sign.IsZodiac).OrderBy(sign => sign.CircleOrder)];
	#endregion

	#region Private Instantiation
	private sealed class DecansSE : ConstellationSign
	{
		public DecansSE() : base(nameof(Decans), Id.Decans) { }
		public override int? CircleOrder => null;
		public override int? MonthOrder => null;
		public override string Month => "";
		public override string HebrewTransliteration => "";
		public override string HebrewWord => "";
		public override string Verses => "";
		public override string Meaning => "";
		public override string KeyIdea => "";
		public override string MainStars => "";
		public override string Image => "00-constelations-decans.jpg";
		public override bool IsZodiac => false;
		public override string Title => "The Decans";
	}

	private sealed class VirgoSE : ConstellationSign
	{
		public VirgoSE() : base(nameof(Virgo), Id.Virgo) { }
		public override int? CircleOrder => 1;
		public override int? MonthOrder => 6;
		public override string Month => Moon.Nisan.Name;
		public override string HebrewTransliteration => "Betulah";
		public override string HebrewWord => "בתולה";
		public override string Verses => "Gen 3:15";
		public override string Meaning => "The promised Seed of the woman";
		public override string KeyIdea => "Virgin holding the branch";
		public override string MainStars => "Spica = \"the Branch\"";
		public override string Image => "01-Virgo-1895.jpg";
	}

	private sealed class LibraSE : ConstellationSign
	{
		public LibraSE() : base(nameof(Libra), Id.Libra) { }
		public override int? CircleOrder => 2;
		public override int? MonthOrder => 7;
		public override string Month => Moon.Iyar.Name;
		public override string HebrewTransliteration => "Moznayim";
		public override string HebrewWord => "מאזנים";
		public override string Verses => "";
		public override string Meaning => "The price paid / the required sacrifice";
		public override string KeyIdea => "The scales";
		public override string MainStars => "Zubenelgenubi & Zubeneschamali (\"price which covers / is deficient\")";
		public override string Image => "02-libra.jpg";
	}

	private sealed class ScorpioSE : ConstellationSign
	{
		public ScorpioSE() : base(nameof(Scorpio), Id.Scorpio) { }
		public override int? CircleOrder => 3;
		public override int? MonthOrder => 8;
		public override string Month => Moon.Sivan.Name;
		public override string HebrewTransliteration => "Akrav";
		public override string HebrewWord => "עקרב";
		public override string Verses => "";
		public override string Meaning => "The mortal conflict";
		public override string KeyIdea => "The scorpion";
		public override string MainStars => "Antares = \"the wounding\"";
		public override string Image => "03-scorpio.jpg";
	}

	private sealed class SagittariusSE : ConstellationSign
	{
		public SagittariusSE() : base(nameof(Sagittarius), Id.Sagittarius) { }
		public override int? CircleOrder => 4;
		public override int? MonthOrder => 9;
		public override string Month => Moon.Tammuz.Name;
		public override string HebrewTransliteration => "Keshet";
		public override string HebrewWord => "קשת";
		public override string Verses => "";
		public override string Meaning => "The triumphant archer / the going forth";
		public override string KeyIdea => "The archer aiming at the scorpion's heart";
		public override string MainStars => "";
		public override string Image => "04-sagittarius-hevelius.jpg";
	}

	private sealed class CapricornSE : ConstellationSign
	{
		public CapricornSE() : base(nameof(Capricorn), Id.Capricorn) { }
		public override int? CircleOrder => 5;
		public override int? MonthOrder => 10;
		public override string Month => Moon.Tevet.Name;
		public override string HebrewTransliteration => "Gedi";
		public override string HebrewWord => "גדי";
		public override string Verses => "";
		public override string Meaning => "Life out of death / the sacrifice";
		public override string KeyIdea => "The goat-fish (dying goat + living fish)";
		public override string MainStars => "Algedi = \"the kid cut off\"";
		public override string Image => "05-capricorn-1750.jpg";
	}

	private sealed class AquariusSE : ConstellationSign
	{
		public AquariusSE() : base(nameof(Aquarius), Id.Aquarius) { }
		public override int? CircleOrder => 6;
		public override int? MonthOrder => 11;
		public override string Month => Moon.Shevat.Name;
		public override string HebrewTransliteration => "Deli / D'li";
		public override string HebrewWord => "דלי";
		public override string Verses => "";
		public override string Meaning => "The outpoured blessing / the living water";
		public override string KeyIdea => "The water-bearer pouring out";
		public override string MainStars => "Sadalmelik, Sadalsuud";
		public override string Image => "06-aquarius.jpg";
	}

	private sealed class PiscesSE : ConstellationSign
	{
		public PiscesSE() : base(nameof(Pisces), Id.Pisces) { }
		public override int? CircleOrder => 7;
		public override int? MonthOrder => 12;
		public override string Month => Moon.Adar.Name;
		public override string HebrewTransliteration => "Dagim";
		public override string HebrewWord => "דגים";
		public override string Verses => "";
		public override string Meaning => "The multiplied / the redeemed people";
		public override string KeyIdea => "The two fish bound together";
		public override string MainStars => "";
		public override string Image => "07-piscesb.jpg";
	}

	private sealed class AriesSE : ConstellationSign
	{
		public AriesSE() : base(nameof(Aries), Id.Aries) { }
		public override int? CircleOrder => 8;
		public override int? MonthOrder => 1;
		public override string Month => Moon.Nisan.Name;
		public override string HebrewTransliteration => "Taleh / Ṭ'leh";
		public override string HebrewWord => "טלה";
		public override string Verses => "";
		public override string Meaning => "The substitute Lamb / glory out of humiliation";
		public override string KeyIdea => "The ram";
		public override string MainStars => "Elnath, Sheratan (\"wounded, bruised\")";
		public override string Image => "08-aries.jpg";
	}

	private sealed class TaurusSE : ConstellationSign
	{
		public TaurusSE() : base(nameof(Taurus), Id.Taurus) { }
		public override int? CircleOrder => 9;
		public override int? MonthOrder => 2;
		public override string Month => Moon.Iyar.Name;
		public override string HebrewTransliteration => "Shor";
		public override string HebrewWord => "שור";
		public override string Verses => "";
		public override string Meaning => "His glorious coming in judgment";
		public override string KeyIdea => "The bull rushing forward";
		public override string MainStars => "Aldebaran = \"the governor\"";
		public override string Image => "09-Taurus.jpg";
	}

	private sealed class GeminiSE : ConstellationSign
	{
		public GeminiSE() : base(nameof(Gemini), Id.Gemini) { }
		public override int? CircleOrder => 10;
		public override int? MonthOrder => 3;
		public override string Month => Moon.Sivan.Name;
		public override string HebrewTransliteration => "Teomim";
		public override string HebrewWord => "תאומים";
		public override string Verses => "";
		public override string Meaning => "The two natures united / His rule";
		public override string KeyIdea => "The twins (one wounded, one ruling)";
		public override string MainStars => "";
		public override string Image => "10-gemini-1895.jpg";
	}

	private sealed class CancerSE : ConstellationSign
	{
		public CancerSE() : base(nameof(Cancer), Id.Cancer) { }
		public override int? CircleOrder => 11;
		public override int? MonthOrder => 4;
		public override string Month => Moon.Tammuz.Name;
		public override string HebrewTransliteration => "Sartan";
		public override string HebrewWord => "סרטן";
		public override string Verses => "";
		public override string Meaning => "The sheepfold / His possessions held secure";
		public override string KeyIdea => "The crab holding the multitude";
		public override string MainStars => "";
		public override string Image => "11-cancer2.jpg";
	}

	private sealed class LeoSE : ConstellationSign
	{
		public LeoSE() : base(nameof(Leo), Id.Leo) { }
		public override int? CircleOrder => 12;
		public override int? MonthOrder => 5;
		public override string Month => Moon.Av.Name;
		public override string HebrewTransliteration => "Aryeh / Ari";
		public override string HebrewWord => "אריה";
		public override string Verses => "";
		public override string Meaning => "The triumphant King / enemies destroyed";
		public override string KeyIdea => "The lion";
		public override string MainStars => "Regulus = \"the little king\"";
		public override string Image => "12-Leo.jpg";
	}
	#endregion
}
