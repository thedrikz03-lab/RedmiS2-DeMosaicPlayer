using System;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api;

[Token(Token = "0x200005B")]
public class AdSize
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000234")]
	private bool isSmartBanner;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000235")]
	private int width;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000236")]
	private int height;

	[Token(Token = "0x4000237")]
	public static readonly AdSize Banner;

	[Token(Token = "0x4000238")]
	public static readonly AdSize MediumRectangle;

	[Token(Token = "0x4000239")]
	public static readonly AdSize IABBanner;

	[Token(Token = "0x400023A")]
	public static readonly AdSize Leaderboard;

	[Token(Token = "0x400023B")]
	public static readonly AdSize SmartBanner;

	[Token(Token = "0x400023C")]
	public static readonly int FullWidth;

	[Token(Token = "0x1700005D")]
	public int Width
	{
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x8AA0A8", Offset = "0x8AA0A8", VA = "0x8AA0A8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700005E")]
	public int Height
	{
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x8AA0B0", Offset = "0x8AA0B0", VA = "0x8AA0B0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700005F")]
	public bool IsSmartBanner
	{
		[Token(Token = "0x6000368")]
		[Address(RVA = "0x8AA09F", Offset = "0x8AA09F", VA = "0x8AA09F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x8AB5EF", Offset = "0x8AB5EF", VA = "0x8AB5EF")]
	public AdSize(int width, int height)
	{
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x8AB62E", Offset = "0x8AB62E", VA = "0x8AB62E")]
	private AdSize(bool isSmartBanner)
	{
		int num = 0;
	}

	[Token(Token = "0x6000369")]
	[Address(RVA = "0x8AB661", Offset = "0x8AB661", VA = "0x8AB661", Slot = "0")]
	public override bool Equals(object obj)
	{
		Type type = default;
		Type type2 = default;
		do
		{
			int num = 0;
			int num2 = 0;
		}
		while (type != type2);
		int num3 = 0;
		int num4 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x8AB78E", Offset = "0x8AB78E", VA = "0x8AB78E")]
	public static bool operator ==(AdSize a, AdSize b)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x8AB7D3", Offset = "0x8AB7D3", VA = "0x8AB7D3")]
	public static bool operator !=(AdSize a, AdSize b)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x8AB81A", Offset = "0x8AB81A", VA = "0x8AB81A", Slot = "2")]
	public override int GetHashCode()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x8AB87D", Offset = "0x8AB87D", VA = "0x8AB87D")]
	static AdSize()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
	}
}
