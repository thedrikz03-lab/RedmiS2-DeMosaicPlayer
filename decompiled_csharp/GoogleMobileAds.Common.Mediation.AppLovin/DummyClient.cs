using Cpp2IlInjected;

namespace GoogleMobileAds.Common.Mediation.AppLovin;

[Token(Token = "0x200006D")]
public class DummyClient : IAppLovinClient
{
	[Token(Token = "0x6000459")]
	[Address(RVA = "0x8B4419", Offset = "0x8B4419", VA = "0x8B4419")]
	public DummyClient()
	{
		int num = 0;
	}

	[Token(Token = "0x600045A")]
	[Address(RVA = "0x8B4523", Offset = "0x8B4523", VA = "0x8B4523", Slot = "4")]
	public void Initialize()
	{
		int num = 0;
	}

	[Token(Token = "0x600045B")]
	[Address(RVA = "0x8B4619", Offset = "0x8B4619", VA = "0x8B4619", Slot = "5")]
	public void SetHasUserConsent(bool hasUserConsent)
	{
		int num = 0;
	}

	[Token(Token = "0x600045C")]
	[Address(RVA = "0x8B470F", Offset = "0x8B470F", VA = "0x8B470F", Slot = "6")]
	public void SetIsAgeRestrictedUser(bool isAgeRestrictedUser)
	{
		int num = 0;
	}
}
