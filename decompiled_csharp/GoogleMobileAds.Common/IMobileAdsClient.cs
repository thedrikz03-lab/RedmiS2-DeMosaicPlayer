using Cpp2IlInjected;

namespace GoogleMobileAds.Common;

[Token(Token = "0x200006B")]
public interface IMobileAdsClient
{
	[Token(Token = "0x600043F")]
	[Address(Slot = "0")]
	void Initialize(string appId);

	[Token(Token = "0x6000440")]
	[Address(Slot = "1")]
	void SetApplicationVolume(float volume);

	[Token(Token = "0x6000441")]
	[Address(Slot = "2")]
	void SetApplicationMuted(bool muted);

	[Token(Token = "0x6000442")]
	[Address(Slot = "3")]
	void SetiOSAppPauseOnBackground(bool pause);
}
