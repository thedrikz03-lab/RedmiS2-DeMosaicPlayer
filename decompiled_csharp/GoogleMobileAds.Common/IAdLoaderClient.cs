using System;
using Cpp2IlInjected;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common;

[Token(Token = "0x2000067")]
public interface IAdLoaderClient
{
	[Token(Token = "0x1400001E")]
	event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad;

	[Token(Token = "0x1400001F")]
	event EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded;

	[Token(Token = "0x6000413")]
	[Address(Slot = "4")]
	void LoadAd(AdRequest request);
}
