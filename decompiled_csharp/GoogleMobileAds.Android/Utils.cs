using Cpp2IlInjected;
using GoogleMobileAds.Api;
using UnityEngine;

namespace GoogleMobileAds.Android;

[Token(Token = "0x2000078")]
internal class Utils
{
	[Token(Token = "0x400028E")]
	public const string AdListenerClassName = "com.google.android.gms.ads.AdListener";

	[Token(Token = "0x400028F")]
	public const string AdRequestClassName = "com.google.android.gms.ads.AdRequest";

	[Token(Token = "0x4000290")]
	public const string AdRequestBuilderClassName = "com.google.android.gms.ads.AdRequest$Builder";

	[Token(Token = "0x4000291")]
	public const string AdSizeClassName = "com.google.android.gms.ads.AdSize";

	[Token(Token = "0x4000292")]
	public const string AdMobExtrasClassName = "com.google.android.gms.ads.mediation.admob.AdMobExtras";

	[Token(Token = "0x4000293")]
	public const string PlayStorePurchaseListenerClassName = "com.google.android.gms.ads.purchase.PlayStorePurchaseListener";

	[Token(Token = "0x4000294")]
	public const string MobileAdsClassName = "com.google.android.gms.ads.MobileAds";

	[Token(Token = "0x4000295")]
	public const string BannerViewClassName = "com.google.unity.ads.Banner";

	[Token(Token = "0x4000296")]
	public const string InterstitialClassName = "com.google.unity.ads.Interstitial";

	[Token(Token = "0x4000297")]
	public const string RewardBasedVideoClassName = "com.google.unity.ads.RewardBasedVideo";

	[Token(Token = "0x4000298")]
	public const string NativeAdLoaderClassName = "com.google.unity.ads.NativeAdLoader";

	[Token(Token = "0x4000299")]
	public const string UnityAdListenerClassName = "com.google.unity.ads.UnityAdListener";

	[Token(Token = "0x400029A")]
	public const string UnityRewardBasedVideoAdListenerClassName = "com.google.unity.ads.UnityRewardBasedVideoAdListener";

	[Token(Token = "0x400029B")]
	public const string UnityAdLoaderListenerClassName = "com.google.unity.ads.UnityAdLoaderListener";

	[Token(Token = "0x400029C")]
	public const string PluginUtilsClassName = "com.google.unity.ads.PluginUtils";

	[Token(Token = "0x400029D")]
	public const string UnityActivityClassName = "com.unity3d.player.UnityPlayer";

	[Token(Token = "0x400029E")]
	public const string BundleClassName = "android.os.Bundle";

	[Token(Token = "0x400029F")]
	public const string DateClassName = "java.util.Date";

	[Token(Token = "0x60004E3")]
	[Address(RVA = "0x8AA079", Offset = "0x8AA079", VA = "0x8AA079")]
	public Utils()
	{
	}

	[Token(Token = "0x60004E4")]
	[Address(RVA = "0x8A534F", Offset = "0x8A534F", VA = "0x8A534F")]
	public static AndroidJavaObject GetAdSizeJavaObject(AdSize adSize)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60004E5")]
	[Address(RVA = "0x8A281B", Offset = "0x8A281B", VA = "0x8A281B")]
	public static AndroidJavaObject GetAdRequestJavaObject(AdRequest request)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
