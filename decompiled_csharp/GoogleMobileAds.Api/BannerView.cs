using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api;

[Token(Token = "0x200005C")]
public class BannerView
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400023D")]
	private IBannerClient client;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400023E")]
	[CompilerGenerated]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	private EventHandler<EventArgs> m_OnAdLoaded;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400023F")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000240")]
	[CompilerGenerated]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	private EventHandler<EventArgs> m_OnAdOpening;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000241")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdClosed;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000242")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLeavingApplication;

	[Token(Token = "0x14000003")]
	public event EventHandler<EventArgs> OnAdLoaded
	{
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x8AC1CE", Offset = "0x8AC1CE", VA = "0x8AC1CE")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000371")]
		[Address(RVA = "0x8AC2C4", Offset = "0x8AC2C4", VA = "0x8AC2C4")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000004")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x6000372")]
		[Address(RVA = "0x8AC3BA", Offset = "0x8AC3BA", VA = "0x8AC3BA")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x8AC4B0", Offset = "0x8AC4B0", VA = "0x8AC4B0")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000005")]
	public event EventHandler<EventArgs> OnAdOpening
	{
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x8AC5A6", Offset = "0x8AC5A6", VA = "0x8AC5A6")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x8AC69C", Offset = "0x8AC69C", VA = "0x8AC69C")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000006")]
	public event EventHandler<EventArgs> OnAdClosed
	{
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x8AC792", Offset = "0x8AC792", VA = "0x8AC792")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x8AC888", Offset = "0x8AC888", VA = "0x8AC888")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000007")]
	public event EventHandler<EventArgs> OnAdLeavingApplication
	{
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x8AC97E", Offset = "0x8AC97E", VA = "0x8AC97E")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x8ACA74", Offset = "0x8ACA74", VA = "0x8ACA74")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x8AB9CC", Offset = "0x8AB9CC", VA = "0x8AB9CC")]
	public BannerView(string adUnitId, AdSize adSize, AdPosition position)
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
				if (obj != null)
				{
					int num4 = 0;
					num4++;
				}
				return;
			}
			int num5 = 0;
		}
		int num6 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x8ABFA8", Offset = "0x8ABFA8", VA = "0x8ABFA8")]
	public BannerView(string adUnitId, AdSize adSize, int x, int y)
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
				if (obj != null)
				{
					int num4 = 0;
					num4++;
				}
				return;
			}
			int num5 = 0;
		}
		int num6 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600037A")]
	[Address(RVA = "0x8ACB6A", Offset = "0x8ACB6A", VA = "0x8ACB6A")]
	public void LoadAd(AdRequest request)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600037B")]
	[Address(RVA = "0x8ACC27", Offset = "0x8ACC27", VA = "0x8ACC27")]
	public void Hide()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600037C")]
	[Address(RVA = "0x8ACCE1", Offset = "0x8ACCE1", VA = "0x8ACCE1")]
	public void Show()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600037D")]
	[Address(RVA = "0x8ACD9B", Offset = "0x8ACD9B", VA = "0x8ACD9B")]
	public void Destroy()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600037E")]
	[Address(RVA = "0x8ACE55", Offset = "0x8ACE55", VA = "0x8ACE55")]
	public float GetHeightInPixels()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600037F")]
	[Address(RVA = "0x8ACF0F", Offset = "0x8ACF0F", VA = "0x8ACF0F")]
	public float GetWidthInPixels()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000380")]
	[Address(RVA = "0x8ACFC9", Offset = "0x8ACFC9", VA = "0x8ACFC9")]
	public void SetPosition(AdPosition adPosition)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000381")]
	[Address(RVA = "0x8AD086", Offset = "0x8AD086", VA = "0x8AD086")]
	public void SetPosition(int x, int y)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000382")]
	[Address(RVA = "0x8ABBEE", Offset = "0x8ABBEE", VA = "0x8ABBEE")]
	private void ConfigureBannerEvents()
	{
		int num = 0;
		if (num + 1 == 0)
		{
		}
		int num2 = 0;
		if (num2 + 1 == 0)
		{
		}
		int num3 = 0;
		if (num3 + 1 == 0)
		{
		}
		int num4 = 0;
		if (num4 + 1 == 0)
		{
		}
		int num5 = 0;
		num5++;
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x8AD144", Offset = "0x8AD144", VA = "0x8AD144")]
	public string MediationAdapterClassName()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}
}
