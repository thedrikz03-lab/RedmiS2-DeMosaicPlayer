using System;
using Cpp2IlInjected;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common;

[Token(Token = "0x2000068")]
public interface IBannerClient
{
	[Token(Token = "0x14000020")]
	event EventHandler<EventArgs> OnAdLoaded;

	[Token(Token = "0x14000021")]
	event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad;

	[Token(Token = "0x14000022")]
	event EventHandler<EventArgs> OnAdOpening;

	[Token(Token = "0x14000023")]
	event EventHandler<EventArgs> OnAdClosed;

	[Token(Token = "0x14000024")]
	event EventHandler<EventArgs> OnAdLeavingApplication;

	[Token(Token = "0x600041E")]
	[Address(Slot = "10")]
	void CreateBannerView(string adUnitId, AdSize adSize, AdPosition position);

	[Token(Token = "0x600041F")]
	[Address(Slot = "11")]
	void CreateBannerView(string adUnitId, AdSize adSize, int x, int y);

	[Token(Token = "0x6000420")]
	[Address(Slot = "12")]
	void LoadAd(AdRequest request);

	[Token(Token = "0x6000421")]
	[Address(Slot = "13")]
	void ShowBannerView();

	[Token(Token = "0x6000422")]
	[Address(Slot = "14")]
	void HideBannerView();

	[Token(Token = "0x6000423")]
	[Address(Slot = "15")]
	void DestroyBannerView();

	[Token(Token = "0x6000424")]
	[Address(Slot = "16")]
	float GetHeightInPixels();

	[Token(Token = "0x6000425")]
	[Address(Slot = "17")]
	float GetWidthInPixels();

	[Token(Token = "0x6000426")]
	[Address(Slot = "18")]
	void SetPosition(AdPosition adPosition);

	[Token(Token = "0x6000427")]
	[Address(Slot = "19")]
	void SetPosition(int x, int y);

	[Token(Token = "0x6000428")]
	[Address(Slot = "20")]
	string MediationAdapterClassName();
}
