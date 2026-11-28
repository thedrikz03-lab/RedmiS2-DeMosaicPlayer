using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Api;

namespace GoogleMobileAds.Common;

[Token(Token = "0x2000066")]
public class DummyClient : IBannerClient, IInterstitialClient, IRewardBasedVideoAdClient, IAdLoaderClient, IMobileAdsClient
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400025E")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLoaded;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400025F")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000260")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdOpening;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000261")]
	[CompilerGenerated]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	private EventHandler<EventArgs> m_OnAdStarted;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000262")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdClosed;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000263")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<Reward> m_OnAdRewarded;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000264")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLeavingApplication;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000265")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdCompleted;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000266")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<CustomNativeEventArgs> m_OnCustomNativeTemplateAdLoaded;

	[Token(Token = "0x17000067")]
	public string UserId
	{
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x8B282A", Offset = "0x8B282A", VA = "0x8B282A")]
		get
		{
			int num = 0;
			/*Error: End of method reached without returning.*/;
		}
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x8B2928", Offset = "0x8B2928", VA = "0x8B2928")]
		set
		{
			int num = 0;
		}
	}

	[Token(Token = "0x14000015")]
	public event EventHandler<EventArgs> OnAdLoaded
	{
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0x8B16DE", Offset = "0x8B16DE", VA = "0x8B16DE", Slot = "41")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0x8B17D4", Offset = "0x8B17D4", VA = "0x8B17D4", Slot = "42")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000016")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x8B18CA", Offset = "0x8B18CA", VA = "0x8B18CA", Slot = "63")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x8B19C0", Offset = "0x8B19C0", VA = "0x8B19C0", Slot = "64")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000017")]
	public event EventHandler<EventArgs> OnAdOpening
	{
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x8B1AB6", Offset = "0x8B1AB6", VA = "0x8B1AB6", Slot = "45")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x8B1BAC", Offset = "0x8B1BAC", VA = "0x8B1BAC", Slot = "46")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000018")]
	public event EventHandler<EventArgs> OnAdStarted
	{
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0x8B1CA2", Offset = "0x8B1CA2", VA = "0x8B1CA2", Slot = "47")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x8B1D98", Offset = "0x8B1D98", VA = "0x8B1D98", Slot = "48")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000019")]
	public event EventHandler<EventArgs> OnAdClosed
	{
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x8B1E8E", Offset = "0x8B1E8E", VA = "0x8B1E8E", Slot = "51")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0x8B1F84", Offset = "0x8B1F84", VA = "0x8B1F84", Slot = "52")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400001A")]
	public event EventHandler<Reward> OnAdRewarded
	{
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x8B207A", Offset = "0x8B207A", VA = "0x8B207A", Slot = "49")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x8B2170", Offset = "0x8B2170", VA = "0x8B2170", Slot = "50")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400001B")]
	public event EventHandler<EventArgs> OnAdLeavingApplication
	{
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x8B2266", Offset = "0x8B2266", VA = "0x8B2266", Slot = "53")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x8B235C", Offset = "0x8B235C", VA = "0x8B235C", Slot = "54")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400001C")]
	public event EventHandler<EventArgs> OnAdCompleted
	{
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x8B2452", Offset = "0x8B2452", VA = "0x8B2452", Slot = "55")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x8B2548", Offset = "0x8B2548", VA = "0x8B2548", Slot = "56")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400001D")]
	public event EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded
	{
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x8B263E", Offset = "0x8B263E", VA = "0x8B263E", Slot = "65")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x8B2734", Offset = "0x8B2734", VA = "0x8B2734", Slot = "66")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x8B15D4", Offset = "0x8B15D4", VA = "0x8B15D4")]
	public DummyClient()
	{
		int num = 0;
	}

	[Token(Token = "0x60003F4")]
	[Address(RVA = "0x8B2A1E", Offset = "0x8B2A1E", VA = "0x8B2A1E", Slot = "68")]
	public void Initialize(string appId)
	{
		int num = 0;
	}

	[Token(Token = "0x60003F5")]
	[Address(RVA = "0x8B2B14", Offset = "0x8B2B14", VA = "0x8B2B14", Slot = "70")]
	public void SetApplicationMuted(bool muted)
	{
		int num = 0;
	}

	[Token(Token = "0x60003F6")]
	[Address(RVA = "0x8B2C0A", Offset = "0x8B2C0A", VA = "0x8B2C0A", Slot = "69")]
	public void SetApplicationVolume(float volume)
	{
		int num = 0;
	}

	[Token(Token = "0x60003F7")]
	[Address(RVA = "0x8B2D00", Offset = "0x8B2D00", VA = "0x8B2D00", Slot = "71")]
	public void SetiOSAppPauseOnBackground(bool pause)
	{
		int num = 0;
	}

	[Token(Token = "0x60003F8")]
	[Address(RVA = "0x8B2DF6", Offset = "0x8B2DF6", VA = "0x8B2DF6", Slot = "14")]
	public void CreateBannerView(string adUnitId, AdSize adSize, AdPosition position)
	{
		int num = 0;
	}

	[Token(Token = "0x60003F9")]
	[Address(RVA = "0x8B2EEC", Offset = "0x8B2EEC", VA = "0x8B2EEC", Slot = "15")]
	public void CreateBannerView(string adUnitId, AdSize adSize, int positionX, int positionY)
	{
		int num = 0;
	}

	[Token(Token = "0x60003FA")]
	[Address(RVA = "0x8B2FE2", Offset = "0x8B2FE2", VA = "0x8B2FE2", Slot = "67")]
	public void LoadAd(AdRequest request)
	{
		int num = 0;
	}

	[Token(Token = "0x60003FB")]
	[Address(RVA = "0x8B30D8", Offset = "0x8B30D8", VA = "0x8B30D8", Slot = "17")]
	public void ShowBannerView()
	{
		int num = 0;
	}

	[Token(Token = "0x60003FC")]
	[Address(RVA = "0x8B31CE", Offset = "0x8B31CE", VA = "0x8B31CE", Slot = "18")]
	public void HideBannerView()
	{
		int num = 0;
	}

	[Token(Token = "0x60003FD")]
	[Address(RVA = "0x8B32C4", Offset = "0x8B32C4", VA = "0x8B32C4", Slot = "19")]
	public void DestroyBannerView()
	{
		int num = 0;
	}

	[Token(Token = "0x60003FE")]
	[Address(RVA = "0x8B33BA", Offset = "0x8B33BA", VA = "0x8B33BA", Slot = "20")]
	public float GetHeightInPixels()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x8B34B2", Offset = "0x8B34B2", VA = "0x8B34B2", Slot = "21")]
	public float GetWidthInPixels()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0x8B35AA", Offset = "0x8B35AA", VA = "0x8B35AA", Slot = "22")]
	public void SetPosition(AdPosition adPosition)
	{
		int num = 0;
	}

	[Token(Token = "0x6000401")]
	[Address(RVA = "0x8B36A0", Offset = "0x8B36A0", VA = "0x8B36A0", Slot = "23")]
	public void SetPosition(int x, int y)
	{
		int num = 0;
	}

	[Token(Token = "0x6000402")]
	[Address(RVA = "0x8B3796", Offset = "0x8B3796", VA = "0x8B3796", Slot = "35")]
	public void CreateInterstitialAd(string adUnitId)
	{
		int num = 0;
	}

	[Token(Token = "0x6000403")]
	[Address(RVA = "0x8B388C", Offset = "0x8B388C", VA = "0x8B388C", Slot = "59")]
	public bool IsLoaded()
	{
		int num = 0;
		int num2 = 0;
		num2++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000404")]
	[Address(RVA = "0x8B3985", Offset = "0x8B3985", VA = "0x8B3985", Slot = "38")]
	public void ShowInterstitial()
	{
		int num = 0;
	}

	[Token(Token = "0x6000405")]
	[Address(RVA = "0x8B3A7B", Offset = "0x8B3A7B", VA = "0x8B3A7B", Slot = "39")]
	public void DestroyInterstitial()
	{
		int num = 0;
	}

	[Token(Token = "0x6000406")]
	[Address(RVA = "0x8B3B71", Offset = "0x8B3B71", VA = "0x8B3B71", Slot = "57")]
	public void CreateRewardBasedVideoAd()
	{
		int num = 0;
	}

	[Token(Token = "0x6000407")]
	[Address(RVA = "0x8B3C67", Offset = "0x8B3C67", VA = "0x8B3C67", Slot = "62")]
	public void SetUserId(string userId)
	{
		int num = 0;
	}

	[Token(Token = "0x6000408")]
	[Address(RVA = "0x8B3D5D", Offset = "0x8B3D5D", VA = "0x8B3D5D", Slot = "58")]
	public void LoadAd(AdRequest request, string adUnitId)
	{
		int num = 0;
	}

	[Token(Token = "0x6000409")]
	[Address(RVA = "0x8B3E53", Offset = "0x8B3E53", VA = "0x8B3E53")]
	public void DestroyRewardBasedVideoAd()
	{
		int num = 0;
	}

	[Token(Token = "0x600040A")]
	[Address(RVA = "0x8B3F49", Offset = "0x8B3F49", VA = "0x8B3F49", Slot = "61")]
	public void ShowRewardBasedVideoAd()
	{
		int num = 0;
	}

	[Token(Token = "0x600040B")]
	[Address(RVA = "0x8B403F", Offset = "0x8B403F", VA = "0x8B403F")]
	public void CreateAdLoader(AdLoader.Builder builder)
	{
		int num = 0;
	}

	[Token(Token = "0x600040C")]
	[Address(RVA = "0x8B4135", Offset = "0x8B4135", VA = "0x8B4135")]
	public void Load(AdRequest request)
	{
		int num = 0;
	}

	[Token(Token = "0x600040D")]
	[Address(RVA = "0x8B422B", Offset = "0x8B422B", VA = "0x8B422B")]
	public void SetAdSize(AdSize adSize)
	{
		int num = 0;
	}

	[Token(Token = "0x600040E")]
	[Address(RVA = "0x8B4321", Offset = "0x8B4321", VA = "0x8B4321", Slot = "60")]
	public string MediationAdapterClassName()
	{
		int num = 0;
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}
}
