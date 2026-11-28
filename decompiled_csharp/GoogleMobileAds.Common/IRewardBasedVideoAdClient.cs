using System;
using Cpp2IlInjected;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common;

[Token(Token = "0x200006C")]
public interface IRewardBasedVideoAdClient
{
	[Token(Token = "0x1400002A")]
	event EventHandler<EventArgs> OnAdLoaded;

	[Token(Token = "0x1400002B")]
	event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad;

	[Token(Token = "0x1400002C")]
	event EventHandler<EventArgs> OnAdOpening;

	[Token(Token = "0x1400002D")]
	event EventHandler<EventArgs> OnAdStarted;

	[Token(Token = "0x1400002E")]
	event EventHandler<Reward> OnAdRewarded;

	[Token(Token = "0x1400002F")]
	event EventHandler<EventArgs> OnAdClosed;

	[Token(Token = "0x14000030")]
	event EventHandler<EventArgs> OnAdLeavingApplication;

	[Token(Token = "0x14000031")]
	event EventHandler<EventArgs> OnAdCompleted;

	[Token(Token = "0x6000453")]
	[Address(Slot = "16")]
	void CreateRewardBasedVideoAd();

	[Token(Token = "0x6000454")]
	[Address(Slot = "17")]
	void LoadAd(AdRequest request, string adUnitId);

	[Token(Token = "0x6000455")]
	[Address(Slot = "18")]
	bool IsLoaded();

	[Token(Token = "0x6000456")]
	[Address(Slot = "19")]
	string MediationAdapterClassName();

	[Token(Token = "0x6000457")]
	[Address(Slot = "20")]
	void ShowRewardBasedVideoAd();

	[Token(Token = "0x6000458")]
	[Address(Slot = "21")]
	void SetUserId(string userId);
}
