using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android;

[Token(Token = "0x2000074")]
public class InterstitialClient : AndroidJavaProxy, IInterstitialClient
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000275")]
	private AndroidJavaObject interstitial;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000276")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLoaded;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000277")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000278")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdOpening;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000279")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdClosed;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400027A")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLeavingApplication;

	[Token(Token = "0x14000039")]
	public event EventHandler<EventArgs> OnAdLoaded
	{
		[Token(Token = "0x6000499")]
		[Address(RVA = "0x8A6725", Offset = "0x8A6725", VA = "0x8A6725", Slot = "9")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600049A")]
		[Address(RVA = "0x8A681B", Offset = "0x8A681B", VA = "0x8A681B", Slot = "10")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400003A")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x8A6911", Offset = "0x8A6911", VA = "0x8A6911", Slot = "11")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x8A6A07", Offset = "0x8A6A07", VA = "0x8A6A07", Slot = "12")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400003B")]
	public event EventHandler<EventArgs> OnAdOpening
	{
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x8A6AFD", Offset = "0x8A6AFD", VA = "0x8A6AFD", Slot = "13")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600049E")]
		[Address(RVA = "0x8A6BF3", Offset = "0x8A6BF3", VA = "0x8A6BF3", Slot = "14")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400003C")]
	public event EventHandler<EventArgs> OnAdClosed
	{
		[Token(Token = "0x600049F")]
		[Address(RVA = "0x8A6CE9", Offset = "0x8A6CE9", VA = "0x8A6CE9", Slot = "15")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0x8A6DDF", Offset = "0x8A6DDF", VA = "0x8A6DDF", Slot = "16")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400003D")]
	public event EventHandler<EventArgs> OnAdLeavingApplication
	{
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0x8A6ED5", Offset = "0x8A6ED5", VA = "0x8A6ED5", Slot = "17")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004A2")]
		[Address(RVA = "0x8A6FCB", Offset = "0x8A6FCB", VA = "0x8A6FCB", Slot = "18")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x6000498")]
	[Address(RVA = "0x8A6563", Offset = "0x8A6563", VA = "0x8A6563")]
	public InterstitialClient()
	{
		if (false)
		{
			int num = 0;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x8A70C1", Offset = "0x8A70C1", VA = "0x8A70C1", Slot = "19")]
	public void CreateInterstitialAd(string adUnitId)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x8A71A4", Offset = "0x8A71A4", VA = "0x8A71A4", Slot = "20")]
	public void LoadAd(AdRequest request)
	{
		AndroidJavaObject androidJavaObject = default;
		if (androidJavaObject != null && androidJavaObject == null)
		{
			int num = 0;
		}
		int num2 = 0;
	}

	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x8A7298", Offset = "0x8A7298", VA = "0x8A7298", Slot = "21")]
	public bool IsLoaded()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x8A731C", Offset = "0x8A731C", VA = "0x8A731C", Slot = "22")]
	public void ShowInterstitial()
	{
		int num = 0;
	}

	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x8A7397", Offset = "0x8A7397", VA = "0x8A7397", Slot = "23")]
	public void DestroyInterstitial()
	{
		int num = 0;
	}

	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x8A7412", Offset = "0x8A7412", VA = "0x8A7412", Slot = "24")]
	public string MediationAdapterClassName()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60004A9")]
	[Address(RVA = "0x8A7493", Offset = "0x8A7493", VA = "0x8A7493")]
	public void onAdLoaded()
	{
	}

	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x8A751B", Offset = "0x8A751B", VA = "0x8A751B")]
	public void onAdFailedToLoad(string errorReason)
	{
	}

	[Token(Token = "0x60004AB")]
	[Address(RVA = "0x8A75C1", Offset = "0x8A75C1", VA = "0x8A75C1")]
	public void onAdOpened()
	{
	}

	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x8A7649", Offset = "0x8A7649", VA = "0x8A7649")]
	public void onAdClosed()
	{
	}

	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x8A76D1", Offset = "0x8A76D1", VA = "0x8A76D1")]
	public void onAdLeftApplication()
	{
	}
}
