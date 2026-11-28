using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace GoogleMobileAds.Android;

[Token(Token = "0x2000077")]
public class RewardBasedVideoAdClient : AndroidJavaProxy, IRewardBasedVideoAdClient
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400027D")]
	private AndroidJavaObject androidRewardBasedVideo;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400027E")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLoaded;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400027F")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000280")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdOpening;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000281")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdStarted;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000282")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdClosed;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000283")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<Reward> m_OnAdRewarded;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000284")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLeavingApplication;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000285")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdCompleted;

	[Token(Token = "0x1400003E")]
	public event EventHandler<EventArgs> OnAdLoaded
	{
		[Token(Token = "0x60004BC")]
		[Address(RVA = "0x8A874E", Offset = "0x8A874E", VA = "0x8A874E", Slot = "9")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004BD")]
		[Address(RVA = "0x8A8844", Offset = "0x8A8844", VA = "0x8A8844", Slot = "10")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400003F")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x60004BE")]
		[Address(RVA = "0x8A893A", Offset = "0x8A893A", VA = "0x8A893A", Slot = "11")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004BF")]
		[Address(RVA = "0x8A8A30", Offset = "0x8A8A30", VA = "0x8A8A30", Slot = "12")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000040")]
	public event EventHandler<EventArgs> OnAdOpening
	{
		[Token(Token = "0x60004C0")]
		[Address(RVA = "0x8A8B26", Offset = "0x8A8B26", VA = "0x8A8B26", Slot = "13")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004C1")]
		[Address(RVA = "0x8A8C1C", Offset = "0x8A8C1C", VA = "0x8A8C1C", Slot = "14")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000041")]
	public event EventHandler<EventArgs> OnAdStarted
	{
		[Token(Token = "0x60004C2")]
		[Address(RVA = "0x8A8D12", Offset = "0x8A8D12", VA = "0x8A8D12", Slot = "15")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004C3")]
		[Address(RVA = "0x8A8E08", Offset = "0x8A8E08", VA = "0x8A8E08", Slot = "16")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000042")]
	public event EventHandler<EventArgs> OnAdClosed
	{
		[Token(Token = "0x60004C4")]
		[Address(RVA = "0x8A8EFE", Offset = "0x8A8EFE", VA = "0x8A8EFE", Slot = "19")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0x8A8FF4", Offset = "0x8A8FF4", VA = "0x8A8FF4", Slot = "20")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000043")]
	public event EventHandler<Reward> OnAdRewarded
	{
		[Token(Token = "0x60004C6")]
		[Address(RVA = "0x8A90EA", Offset = "0x8A90EA", VA = "0x8A90EA", Slot = "17")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0x8A91E0", Offset = "0x8A91E0", VA = "0x8A91E0", Slot = "18")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000044")]
	public event EventHandler<EventArgs> OnAdLeavingApplication
	{
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x8A92D6", Offset = "0x8A92D6", VA = "0x8A92D6", Slot = "21")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x8A93CC", Offset = "0x8A93CC", VA = "0x8A93CC", Slot = "22")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000045")]
	public event EventHandler<EventArgs> OnAdCompleted
	{
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x8A94C2", Offset = "0x8A94C2", VA = "0x8A94C2", Slot = "23")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0x8A95B8", Offset = "0x8A95B8", VA = "0x8A95B8", Slot = "24")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x8A82E0", Offset = "0x8A82E0", VA = "0x8A82E0")]
	public RewardBasedVideoAdClient()
	{
		if (false)
		{
			int num = 0;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x60004CC")]
	[Address(RVA = "0x8A96AE", Offset = "0x8A96AE", VA = "0x8A96AE", Slot = "25")]
	public void CreateRewardBasedVideoAd()
	{
		int num = 0;
	}

	[Token(Token = "0x60004CD")]
	[Address(RVA = "0x8A9729", Offset = "0x8A9729", VA = "0x8A9729", Slot = "26")]
	public void LoadAd(AdRequest request, string adUnitId)
	{
		AndroidJavaObject androidJavaObject = default;
		if (androidJavaObject != null && androidJavaObject == null)
		{
			int num = 0;
		}
		int num2 = 0;
		if (androidJavaObject == null)
		{
			int num3 = 0;
		}
		int num4 = 0;
		if (androidJavaObject != null)
		{
		}
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x8A9875", Offset = "0x8A9875", VA = "0x8A9875", Slot = "27")]
	public bool IsLoaded()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x8A98F9", Offset = "0x8A98F9", VA = "0x8A98F9", Slot = "29")]
	public void ShowRewardBasedVideoAd()
	{
		int num = 0;
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x8A9974", Offset = "0x8A9974", VA = "0x8A9974", Slot = "30")]
	public void SetUserId(string userId)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60004D1")]
	[Address(RVA = "0x8A9A57", Offset = "0x8A9A57", VA = "0x8A9A57")]
	public void DestroyRewardBasedVideoAd()
	{
		int num = 0;
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x8A9AD2", Offset = "0x8A9AD2", VA = "0x8A9AD2", Slot = "28")]
	public string MediationAdapterClassName()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60004D3")]
	[Address(RVA = "0x8A9B53", Offset = "0x8A9B53", VA = "0x8A9B53")]
	private void onAdLoaded()
	{
	}

	[Token(Token = "0x60004D4")]
	[Address(RVA = "0x8A9BDB", Offset = "0x8A9BDB", VA = "0x8A9BDB")]
	private void onAdFailedToLoad(string errorReason)
	{
	}

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x8A9C81", Offset = "0x8A9C81", VA = "0x8A9C81")]
	private void onAdOpened()
	{
	}

	[Token(Token = "0x60004D6")]
	[Address(RVA = "0x8A9D09", Offset = "0x8A9D09", VA = "0x8A9D09")]
	private void onAdStarted()
	{
	}

	[Token(Token = "0x60004D7")]
	[Address(RVA = "0x8A9D91", Offset = "0x8A9D91", VA = "0x8A9D91")]
	private void onAdClosed()
	{
	}

	[Token(Token = "0x60004D8")]
	[Address(RVA = "0x8A9E19", Offset = "0x8A9E19", VA = "0x8A9E19")]
	private void onAdRewarded(string type, float amount)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60004D9")]
	[Address(RVA = "0x8A9F61", Offset = "0x8A9F61", VA = "0x8A9F61")]
	private void onAdLeftApplication()
	{
	}

	[Token(Token = "0x60004DA")]
	[Address(RVA = "0x8A9FE9", Offset = "0x8A9FE9", VA = "0x8A9FE9")]
	private void onAdCompleted()
	{
	}
}
