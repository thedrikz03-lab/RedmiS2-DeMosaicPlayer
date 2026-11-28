using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api;

[Token(Token = "0x2000064")]
public class Reward : EventArgs
{
	[Token(Token = "0x17000064")]
	public string Type
	{
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x8AF79E", Offset = "0x8AF79E", VA = "0x8AF79E")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0x8A9F45", Offset = "0x8A9F45", VA = "0x8A9F45")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x17000065")]
	public double Amount
	{
		[Token(Token = "0x60003BD")]
		[Address(RVA = "0x8AF7A6", Offset = "0x8AF7A6", VA = "0x8AF7A6")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0x8A9F51", Offset = "0x8A9F51", VA = "0x8A9F51")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x60003BA")]
	[Address(RVA = "0x8A9EDA", Offset = "0x8A9EDA", VA = "0x8A9EDA")]
	public Reward()
	{
	}
}
