using Cpp2IlInjected;
using GoogleMobileAds.Android;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;

namespace GoogleMobileAds;

[Token(Token = "0x2000079")]
public class GoogleMobileAdsClientFactory
{
	[Token(Token = "0x60004E6")]
	[Address(RVA = "0x8B4E07", Offset = "0x8B4E07", VA = "0x8B4E07")]
	public GoogleMobileAdsClientFactory()
	{
	}

	[Token(Token = "0x60004E7")]
	[Address(RVA = "0x8B4E2D", Offset = "0x8B4E2D", VA = "0x8B4E2D")]
	public static IBannerClient BuildBannerClient()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60004E8")]
	[Address(RVA = "0x8B4E81", Offset = "0x8B4E81", VA = "0x8B4E81")]
	public static IInterstitialClient BuildInterstitialClient()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x8B4ED5", Offset = "0x8B4ED5", VA = "0x8B4ED5")]
	public static IRewardBasedVideoAdClient BuildRewardBasedVideoAdClient()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x8B4F29", Offset = "0x8B4F29", VA = "0x8B4F29")]
	public static IAdLoaderClient BuildAdLoaderClient(AdLoader adLoader)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60004EB")]
	[Address(RVA = "0x8B4F87", Offset = "0x8B4F87", VA = "0x8B4F87")]
	public static IMobileAdsClient MobileAdsInstance()
	{
		MobileAdsClient instance = MobileAdsClient.Instance;
		/*Error: End of method reached without returning.*/;
	}
}
