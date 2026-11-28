using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api;

[Token(Token = "0x200005D")]
public class CustomNativeEventArgs : EventArgs
{
	[Token(Token = "0x17000060")]
	public CustomNativeTemplateAd nativeAd
	{
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x8AD3C2", Offset = "0x8AD3C2", VA = "0x8AD3C2")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x8A4359", Offset = "0x8A4359", VA = "0x8A4359")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x6000389")]
	[Address(RVA = "0x8A4296", Offset = "0x8A4296", VA = "0x8A4296")]
	public CustomNativeEventArgs()
	{
	}
}
