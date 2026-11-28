using Cpp2IlInjected;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Android;

[Token(Token = "0x2000076")]
public class MobileAdsClient : IMobileAdsClient
{
	[Token(Token = "0x400027C")]
	private static MobileAdsClient instance;

	[Token(Token = "0x1700006A")]
	public static MobileAdsClient Instance
	{
		[Token(Token = "0x60004B5")]
		[Address(RVA = "0x8A7E24", Offset = "0x8A7E24", VA = "0x8A7E24")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x8A7DFE", Offset = "0x8A7DFE", VA = "0x8A7DFE")]
	private MobileAdsClient()
	{
	}

	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x8A7E80", Offset = "0x8A7E80", VA = "0x8A7E80", Slot = "4")]
	public void Initialize(string appId)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x8A802E", Offset = "0x8A802E", VA = "0x8A802E", Slot = "5")]
	public void SetApplicationVolume(float volume)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x8A8157", Offset = "0x8A8157", VA = "0x8A8157", Slot = "6")]
	public void SetApplicationMuted(bool muted)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x8A827C", Offset = "0x8A827C", VA = "0x8A827C", Slot = "7")]
	public void SetiOSAppPauseOnBackground(bool pause)
	{
	}
}
