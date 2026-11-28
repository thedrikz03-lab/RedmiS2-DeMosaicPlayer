using System;
using System.Reflection;
using Cpp2IlInjected;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api;

[Token(Token = "0x2000063")]
public class MobileAds
{
	[Token(Token = "0x4000251")]
	private static readonly IMobileAdsClient client;

	[Token(Token = "0x60003B3")]
	[Address(RVA = "0x8AF0DF", Offset = "0x8AF0DF", VA = "0x8AF0DF")]
	public MobileAds()
	{
	}

	[Token(Token = "0x60003B4")]
	[Address(RVA = "0x8AF105", Offset = "0x8AF105", VA = "0x8AF105")]
	public static void Initialize(string appId)
	{
		int num = 0;
		num++;
		MobileAdsEventExecutor.Initialize();
	}

	[Token(Token = "0x60003B5")]
	[Address(RVA = "0x8AF33B", Offset = "0x8AF33B", VA = "0x8AF33B")]
	public static void SetApplicationMuted(bool muted)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003B6")]
	[Address(RVA = "0x8AF41D", Offset = "0x8AF41D", VA = "0x8AF41D")]
	public static void SetApplicationVolume(float volume)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003B7")]
	[Address(RVA = "0x8AF508", Offset = "0x8AF508", VA = "0x8AF508")]
	public static void SetiOSAppPauseOnBackground(bool pause)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003B8")]
	[Address(RVA = "0x8AF5EA", Offset = "0x8AF5EA", VA = "0x8AF5EA")]
	private static IMobileAdsClient GetMobileAdsClient()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_0011: Expected Obj, but got I4
		MethodInfo methodInfo = default;
		object obj = default;
		do
		{
			int num = 0;
			if (Type.GetType((string)num) == null && Type.GetType((string)num) == null)
			{
				int num2 = 0;
			}
			if (methodInfo == null)
			{
			}
			int num3 = 0;
		}
		while (obj == null || obj != null);
		int num4 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003B9")]
	[Address(RVA = "0x8AF756", Offset = "0x8AF756", VA = "0x8AF756")]
	static MobileAds()
	{
		IMobileAdsClient mobileAdsClient = GetMobileAdsClient();
	}
}
