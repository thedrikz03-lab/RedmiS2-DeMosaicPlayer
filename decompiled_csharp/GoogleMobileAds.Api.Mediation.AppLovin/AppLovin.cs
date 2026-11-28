using Cpp2IlInjected;
using GoogleMobileAds.Common.Mediation.AppLovin;
using GoogleMobileAds.Mediation;

namespace GoogleMobileAds.Api.Mediation.AppLovin;

[Token(Token = "0x2000061")]
public class AppLovin
{
	[Token(Token = "0x400024F")]
	private static readonly IAppLovinClient client;

	[Token(Token = "0x60003A8")]
	[Address(RVA = "0x8AECDD", Offset = "0x8AECDD", VA = "0x8AECDD")]
	public AppLovin()
	{
	}

	[Token(Token = "0x60003A9")]
	[Address(RVA = "0x8AED03", Offset = "0x8AED03", VA = "0x8AED03")]
	public static void Initialize()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003AA")]
	[Address(RVA = "0x8AEDDC", Offset = "0x8AEDDC", VA = "0x8AEDDC")]
	public static void SetHasUserConsent(bool hasUserConsent)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003AB")]
	[Address(RVA = "0x8AEEBE", Offset = "0x8AEEBE", VA = "0x8AEEBE")]
	public static void SetIsAgeRestrictedUser(bool isAgeRestrictedUser)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003AC")]
	[Address(RVA = "0x8AEFA0", Offset = "0x8AEFA0", VA = "0x8AEFA0")]
	private static IAppLovinClient GetAppLovinClient()
	{
		return AppLovinClientFactory.AppLovinInstance();
	}

	[Token(Token = "0x60003AD")]
	[Address(RVA = "0x8AF014", Offset = "0x8AF014", VA = "0x8AF014")]
	static AppLovin()
	{
		IAppLovinClient appLovinClient = AppLovinClientFactory.AppLovinInstance();
	}
}
