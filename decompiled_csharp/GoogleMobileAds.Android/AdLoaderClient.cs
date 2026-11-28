using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android;

[Token(Token = "0x2000071")]
public class AdLoaderClient : AndroidJavaProxy, IAdLoaderClient
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400026A")]
	private AndroidJavaObject adLoader;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400026C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400026D")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<CustomNativeEventArgs> m_OnCustomNativeTemplateAdLoaded;

	[Token(Token = "0x17000068")]
	private Dictionary<string, Action<CustomNativeTemplateAd, string>> CustomNativeTemplateCallbacks
	{
		[Token(Token = "0x600046C")]
		[Address(RVA = "0x8A2347", Offset = "0x8A2347", VA = "0x8A2347")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600046D")]
		[Address(RVA = "0x8A232B", Offset = "0x8A232B", VA = "0x8A232B")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x14000032")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x8A234F", Offset = "0x8A234F", VA = "0x8A234F", Slot = "9")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x8A2445", Offset = "0x8A2445", VA = "0x8A2445", Slot = "10")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000033")]
	public event EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded
	{
		[Token(Token = "0x6000470")]
		[Address(RVA = "0x8A253B", Offset = "0x8A253B", VA = "0x8A253B", Slot = "11")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000471")]
		[Address(RVA = "0x8A2631", Offset = "0x8A2631", VA = "0x8A2631", Slot = "12")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x600046B")]
	[Address(RVA = "0x8A1DB8", Offset = "0x8A1DB8", VA = "0x8A1DB8")]
	public AdLoaderClient(AdLoader unityAdLoader)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		bool flag = default;
		if (flag)
		{
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			int num14 = 0;
		}
		int num15 = 0;
	}

	[Token(Token = "0x6000472")]
	[Address(RVA = "0x8A2727", Offset = "0x8A2727", VA = "0x8A2727", Slot = "13")]
	public void LoadAd(AdRequest request)
	{
		AndroidJavaObject androidJavaObject = default;
		if (androidJavaObject != null && androidJavaObject == null)
		{
			int num = 0;
		}
		int num2 = 0;
	}

	[Token(Token = "0x6000473")]
	[Address(RVA = "0x8A41A2", Offset = "0x8A41A2", VA = "0x8A41A2")]
	public void onCustomTemplateAdLoaded(AndroidJavaObject ad)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6000474")]
	[Address(RVA = "0x8A4365", Offset = "0x8A4365", VA = "0x8A4365")]
	private void onAdFailedToLoad(string errorReason)
	{
	}

	[Token(Token = "0x6000475")]
	[Address(RVA = "0x8A447C", Offset = "0x8A447C", VA = "0x8A447C")]
	public void onCustomClick(AndroidJavaObject ad, string assetName)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
