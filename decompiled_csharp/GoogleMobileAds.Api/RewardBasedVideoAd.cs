using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api;

[Token(Token = "0x2000065")]
public class RewardBasedVideoAd
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000254")]
	private IRewardBasedVideoAdClient client;

	[Token(Token = "0x4000255")]
	private static readonly RewardBasedVideoAd instance;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000256")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLoaded;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000257")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000258")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdOpening;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000259")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdStarted;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400025A")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdClosed;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400025B")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<Reward> m_OnAdRewarded;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400025C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLeavingApplication;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400025D")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdCompleted;

	[Token(Token = "0x17000066")]
	public static RewardBasedVideoAd Instance
	{
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x8AFF3D", Offset = "0x8AFF3D", VA = "0x8AFF3D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1400000D")]
	public event EventHandler<EventArgs> OnAdLoaded
	{
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x8AFF99", Offset = "0x8AFF99", VA = "0x8AFF99")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x8B008F", Offset = "0x8B008F", VA = "0x8B008F")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400000E")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x8B0185", Offset = "0x8B0185", VA = "0x8B0185")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x8B027B", Offset = "0x8B027B", VA = "0x8B027B")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400000F")]
	public event EventHandler<EventArgs> OnAdOpening
	{
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x8B0371", Offset = "0x8B0371", VA = "0x8B0371")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x8B0467", Offset = "0x8B0467", VA = "0x8B0467")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000010")]
	public event EventHandler<EventArgs> OnAdStarted
	{
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x8B055D", Offset = "0x8B055D", VA = "0x8B055D")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0x8B0653", Offset = "0x8B0653", VA = "0x8B0653")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000011")]
	public event EventHandler<EventArgs> OnAdClosed
	{
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x8B0749", Offset = "0x8B0749", VA = "0x8B0749")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x8B083F", Offset = "0x8B083F", VA = "0x8B083F")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000012")]
	public event EventHandler<Reward> OnAdRewarded
	{
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x8B0935", Offset = "0x8B0935", VA = "0x8B0935")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x8B0A2B", Offset = "0x8B0A2B", VA = "0x8B0A2B")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000013")]
	public event EventHandler<EventArgs> OnAdLeavingApplication
	{
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x8B0B21", Offset = "0x8B0B21", VA = "0x8B0B21")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x8B0C17", Offset = "0x8B0C17", VA = "0x8B0C17")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000014")]
	public event EventHandler<EventArgs> OnAdCompleted
	{
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x8B0D0D", Offset = "0x8B0D0D", VA = "0x8B0D0D")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x8B0E03", Offset = "0x8B0E03", VA = "0x8B0E03")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x60003BF")]
	[Address(RVA = "0x8AF7AE", Offset = "0x8AF7AE", VA = "0x8AF7AE")]
	private RewardBasedVideoAd()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_0011: Expected Obj, but got I4
		int num = 0;
		if (Type.GetType((string)num) == null && Type.GetType((string)num) == null)
		{
			int num2 = 0;
		}
		MethodInfo methodInfo = default;
		if (methodInfo == null)
		{
		}
		int num3 = 0;
		object obj = default;
		if (obj != null)
		{
			if (obj != null)
			{
				int num4 = 0;
				num4++;
				if (324 == 0)
				{
				}
				int num5 = default;
				if (obj != null)
				{
					num5 = 0;
					num5++;
				}
				if (num5 == 0)
				{
				}
				int num6 = default;
				if (obj != null)
				{
					num6 = 0;
					num6++;
				}
				if (num6 == 0)
				{
				}
				int num7 = default;
				if (obj != null)
				{
					num7 = 0;
					num7++;
				}
				if (num7 == 0)
				{
				}
				int num8 = default;
				if (obj != null)
				{
					num8 = 0;
					num8++;
				}
				if (num8 == 0)
				{
				}
				int num9 = default;
				if (obj != null)
				{
					num9 = 0;
					num9++;
				}
				if (num9 == 0)
				{
				}
				int num10 = default;
				if (obj != null)
				{
					num10 = 0;
					num10++;
				}
				if (num10 == 0)
				{
				}
				int num11 = default;
				if (obj != null)
				{
					num11 = 0;
					num11++;
				}
				if (num11 == 0)
				{
				}
				if (obj != null)
				{
					int num12 = 0;
					num12++;
				}
				return;
			}
			int num13 = 0;
		}
		int num14 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x8B0EF9", Offset = "0x8B0EF9", VA = "0x8B0EF9")]
	public void LoadAd(AdRequest request, string adUnitId)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003D2")]
	[Address(RVA = "0x8B0FB7", Offset = "0x8B0FB7", VA = "0x8B0FB7")]
	public bool IsLoaded()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x8B1076", Offset = "0x8B1076", VA = "0x8B1076")]
	public void Show()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003D4")]
	[Address(RVA = "0x8B1130", Offset = "0x8B1130", VA = "0x8B1130")]
	public void SetUserId(string userId)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x8B11ED", Offset = "0x8B11ED", VA = "0x8B11ED")]
	public string MediationAdapterClassName()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}
}
