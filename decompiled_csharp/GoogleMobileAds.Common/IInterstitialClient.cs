using System;
using Cpp2IlInjected;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common;

[Token(Token = "0x200006A")]
public interface IInterstitialClient
{
	[Token(Token = "0x14000025")]
	event EventHandler<EventArgs> OnAdLoaded;

	[Token(Token = "0x14000026")]
	event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad;

	[Token(Token = "0x14000027")]
	event EventHandler<EventArgs> OnAdOpening;

	[Token(Token = "0x14000028")]
	event EventHandler<EventArgs> OnAdClosed;

	[Token(Token = "0x14000029")]
	event EventHandler<EventArgs> OnAdLeavingApplication;

	[Token(Token = "0x6000439")]
	[Address(Slot = "10")]
	void CreateInterstitialAd(string adUnitId);

	[Token(Token = "0x600043A")]
	[Address(Slot = "11")]
	void LoadAd(AdRequest request);

	[Token(Token = "0x600043B")]
	[Address(Slot = "12")]
	bool IsLoaded();

	[Token(Token = "0x600043C")]
	[Address(Slot = "13")]
	void ShowInterstitial();

	[Token(Token = "0x600043D")]
	[Address(Slot = "14")]
	void DestroyInterstitial();

	[Token(Token = "0x600043E")]
	[Address(Slot = "15")]
	string MediationAdapterClassName();
}
