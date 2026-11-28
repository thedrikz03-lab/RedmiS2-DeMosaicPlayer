using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android;

[Token(Token = "0x2000072")]
public class BannerClient : AndroidJavaProxy, IBannerClient
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400026E")]
	private AndroidJavaObject bannerView;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400026F")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLoaded;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000270")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000271")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdOpening;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000272")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdClosed;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000273")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLeavingApplication;

	[Token(Token = "0x14000034")]
	public event EventHandler<EventArgs> OnAdLoaded
	{
		[Token(Token = "0x6000477")]
		[Address(RVA = "0x8A47F9", Offset = "0x8A47F9", VA = "0x8A47F9", Slot = "9")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000478")]
		[Address(RVA = "0x8A48EF", Offset = "0x8A48EF", VA = "0x8A48EF", Slot = "10")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000035")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x6000479")]
		[Address(RVA = "0x8A49E5", Offset = "0x8A49E5", VA = "0x8A49E5", Slot = "11")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600047A")]
		[Address(RVA = "0x8A4ADB", Offset = "0x8A4ADB", VA = "0x8A4ADB", Slot = "12")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000036")]
	public event EventHandler<EventArgs> OnAdOpening
	{
		[Token(Token = "0x600047B")]
		[Address(RVA = "0x8A4BD1", Offset = "0x8A4BD1", VA = "0x8A4BD1", Slot = "13")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600047C")]
		[Address(RVA = "0x8A4CC7", Offset = "0x8A4CC7", VA = "0x8A4CC7", Slot = "14")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000037")]
	public event EventHandler<EventArgs> OnAdClosed
	{
		[Token(Token = "0x600047D")]
		[Address(RVA = "0x8A4DBD", Offset = "0x8A4DBD", VA = "0x8A4DBD", Slot = "15")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600047E")]
		[Address(RVA = "0x8A4EB3", Offset = "0x8A4EB3", VA = "0x8A4EB3", Slot = "16")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000038")]
	public event EventHandler<EventArgs> OnAdLeavingApplication
	{
		[Token(Token = "0x600047F")]
		[Address(RVA = "0x8A4FA9", Offset = "0x8A4FA9", VA = "0x8A4FA9", Slot = "17")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000480")]
		[Address(RVA = "0x8A509F", Offset = "0x8A509F", VA = "0x8A509F", Slot = "18")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x6000476")]
	[Address(RVA = "0x8A4637", Offset = "0x8A4637", VA = "0x8A4637")]
	public BannerClient()
	{
		if (false)
		{
			int num = 0;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x6000481")]
	[Address(RVA = "0x8A5195", Offset = "0x8A5195", VA = "0x8A5195", Slot = "19")]
	public void CreateBannerView(string adUnitId, AdSize adSize, AdPosition position)
	{
		int num = 0;
		int num2 = 0;
		AndroidJavaObject androidJavaObject = default;
		if (androidJavaObject != null && androidJavaObject == null)
		{
			int num3 = 0;
		}
		int num4 = 0;
		if (androidJavaObject != null && androidJavaObject == null)
		{
			int num5 = 0;
		}
		int num6 = 0;
		if (androidJavaObject != null)
		{
		}
	}

	[Token(Token = "0x6000482")]
	[Address(RVA = "0x8A5548", Offset = "0x8A5548", VA = "0x8A5548", Slot = "20")]
	public void CreateBannerView(string adUnitId, AdSize adSize, int x, int y)
	{
		int num = 0;
		int num2 = 0;
		AndroidJavaObject androidJavaObject = default;
		if (androidJavaObject != null && androidJavaObject == null)
		{
			int num3 = 0;
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
	}

	[Token(Token = "0x6000483")]
	[Address(RVA = "0x8A576E", Offset = "0x8A576E", VA = "0x8A576E", Slot = "21")]
	public void LoadAd(AdRequest request)
	{
		AndroidJavaObject androidJavaObject = default;
		if (androidJavaObject != null && androidJavaObject == null)
		{
			int num = 0;
		}
		int num2 = 0;
	}

	[Token(Token = "0x6000484")]
	[Address(RVA = "0x8A5862", Offset = "0x8A5862", VA = "0x8A5862", Slot = "22")]
	public void ShowBannerView()
	{
		int num = 0;
	}

	[Token(Token = "0x6000485")]
	[Address(RVA = "0x8A58DD", Offset = "0x8A58DD", VA = "0x8A58DD", Slot = "23")]
	public void HideBannerView()
	{
		int num = 0;
	}

	[Token(Token = "0x6000486")]
	[Address(RVA = "0x8A5958", Offset = "0x8A5958", VA = "0x8A5958", Slot = "24")]
	public void DestroyBannerView()
	{
		int num = 0;
	}

	[Token(Token = "0x6000487")]
	[Address(RVA = "0x8A59D3", Offset = "0x8A59D3", VA = "0x8A59D3", Slot = "25")]
	public float GetHeightInPixels()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000488")]
	[Address(RVA = "0x8A5A54", Offset = "0x8A5A54", VA = "0x8A5A54", Slot = "26")]
	public float GetWidthInPixels()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000489")]
	[Address(RVA = "0x8A5AD5", Offset = "0x8A5AD5", VA = "0x8A5AD5", Slot = "27")]
	public void SetPosition(AdPosition adPosition)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x600048A")]
	[Address(RVA = "0x8A5BD6", Offset = "0x8A5BD6", VA = "0x8A5BD6", Slot = "28")]
	public void SetPosition(int x, int y)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x600048B")]
	[Address(RVA = "0x8A5D4B", Offset = "0x8A5D4B", VA = "0x8A5D4B", Slot = "29")]
	public string MediationAdapterClassName()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600048C")]
	[Address(RVA = "0x8A5DCC", Offset = "0x8A5DCC", VA = "0x8A5DCC")]
	public void onAdLoaded()
	{
	}

	[Token(Token = "0x600048D")]
	[Address(RVA = "0x8A5E54", Offset = "0x8A5E54", VA = "0x8A5E54")]
	public void onAdFailedToLoad(string errorReason)
	{
	}

	[Token(Token = "0x600048E")]
	[Address(RVA = "0x8A5EFA", Offset = "0x8A5EFA", VA = "0x8A5EFA")]
	public void onAdOpened()
	{
	}

	[Token(Token = "0x600048F")]
	[Address(RVA = "0x8A5F82", Offset = "0x8A5F82", VA = "0x8A5F82")]
	public void onAdClosed()
	{
	}

	[Token(Token = "0x6000490")]
	[Address(RVA = "0x8A600A", Offset = "0x8A600A", VA = "0x8A600A")]
	public void onAdLeftApplication()
	{
	}
}
