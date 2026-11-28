using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace GoogleMobileAds.Api.Mediation;

[Token(Token = "0x2000062")]
public abstract class MediationExtras
{
	[Token(Token = "0x17000061")]
	public Dictionary<string, string> Extras
	{
		[Token(Token = "0x60003AF")]
		[Address(RVA = "0x8AA11C", Offset = "0x8AA11C", VA = "0x8AA11C")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x8AF0D3", Offset = "0x8AF0D3", VA = "0x8AF0D3")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x17000062")]
	public abstract string AndroidMediationExtraBuilderClassName
	{
		[Token(Token = "0x60003B1")]
		[Address(Slot = "4")]
		get;
	}

	[Token(Token = "0x17000063")]
	public abstract string IOSMediationExtraBuilderClassName
	{
		[Token(Token = "0x60003B2")]
		[Address(Slot = "5")]
		get;
	}

	[Token(Token = "0x60003AE")]
	[Address(RVA = "0x8AF05C", Offset = "0x8AF05C", VA = "0x8AF05C")]
	public MediationExtras()
	{
	}
}
