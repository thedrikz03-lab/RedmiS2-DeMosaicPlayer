using Cpp2IlInjected;
using GoogleMobileAds.Android.Mediation.AppLovin;
using GoogleMobileAds.Common.Mediation.AppLovin;

namespace GoogleMobileAds.Mediation;

[Token(Token = "0x200007B")]
public class AppLovinClientFactory
{
	[Token(Token = "0x60004ED")]
	[Address(RVA = "0x8B4FE1", Offset = "0x8B4FE1", VA = "0x8B4FE1")]
	public AppLovinClientFactory()
	{
	}

	[Token(Token = "0x60004EE")]
	[Address(RVA = "0x8AEFBA", Offset = "0x8AEFBA", VA = "0x8AEFBA")]
	public static IAppLovinClient AppLovinInstance()
	{
		AppLovinClient instance = AppLovinClient.Instance;
		/*Error: End of method reached without returning.*/;
	}
}
