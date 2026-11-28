using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api;

[Token(Token = "0x2000054")]
public class AdFailedToLoadEventArgs : EventArgs
{
	[Token(Token = "0x17000046")]
	public string Message
	{
		[Token(Token = "0x6000320")]
		[Address(RVA = "0x8AA124", Offset = "0x8AA124", VA = "0x8AA124")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000321")]
		[Address(RVA = "0x8A4470", Offset = "0x8A4470", VA = "0x8A4470")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x600031F")]
	[Address(RVA = "0x8A4405", Offset = "0x8A4405", VA = "0x8A4405")]
	public AdFailedToLoadEventArgs()
	{
	}
}
