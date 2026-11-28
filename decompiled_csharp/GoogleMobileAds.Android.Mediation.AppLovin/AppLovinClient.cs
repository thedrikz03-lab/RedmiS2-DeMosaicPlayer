using Cpp2IlInjected;
using GoogleMobileAds.Common.Mediation.AppLovin;
using UnityEngine;

namespace GoogleMobileAds.Android.Mediation.AppLovin;

[Token(Token = "0x2000075")]
public class AppLovinClient : IAppLovinClient
{
	[Token(Token = "0x400027B")]
	private static AppLovinClient instance;

	[Token(Token = "0x17000069")]
	public static AppLovinClient Instance
	{
		[Token(Token = "0x60004AF")]
		[Address(RVA = "0x8A777F", Offset = "0x8A777F", VA = "0x8A777F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x8A7759", Offset = "0x8A7759", VA = "0x8A7759")]
	private AppLovinClient()
	{
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x8A77DB", Offset = "0x8A77DB", VA = "0x8A77DB", Slot = "4")]
	public void Initialize()
	{
		//IL_0008: Expected Obj, but got I4
		int num = 0;
		MonoBehaviour.print(num);
		if (num != 0)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x8A794B", Offset = "0x8A794B", VA = "0x8A794B", Slot = "5")]
	public void SetHasUserConsent(bool hasUserConsent)
	{
		//IL_0008: Expected Obj, but got I4
		int num = 0;
		MonoBehaviour.print(0);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x8A7B73", Offset = "0x8A7B73", VA = "0x8A7B73", Slot = "6")]
	public void SetIsAgeRestrictedUser(bool isAgeRestrictedUser)
	{
		//IL_0008: Expected Obj, but got I4
		int num = 0;
		MonoBehaviour.print(0);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}
}
