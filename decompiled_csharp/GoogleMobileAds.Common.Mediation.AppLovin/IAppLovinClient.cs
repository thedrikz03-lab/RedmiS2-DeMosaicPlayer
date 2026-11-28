using Cpp2IlInjected;

namespace GoogleMobileAds.Common.Mediation.AppLovin;

[Token(Token = "0x200006E")]
public interface IAppLovinClient
{
	[Token(Token = "0x600045D")]
	[Address(Slot = "0")]
	void Initialize();

	[Token(Token = "0x600045E")]
	[Address(Slot = "1")]
	void SetHasUserConsent(bool hasUserConsent);

	[Token(Token = "0x600045F")]
	[Address(Slot = "2")]
	void SetIsAgeRestrictedUser(bool isAgeRestrictedUser);
}
