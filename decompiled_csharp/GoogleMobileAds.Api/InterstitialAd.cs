using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api;

[Token(Token = "0x2000060")]
public class InterstitialAd
{
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000249")]
	private IInterstitialClient client;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400024A")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLoaded;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400024B")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400024C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdOpening;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400024D")]
	[CompilerGenerated]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	private EventHandler<EventArgs> m_OnAdClosed;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400024E")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<EventArgs> m_OnAdLeavingApplication;

	[Token(Token = "0x14000008")]
	public event EventHandler<EventArgs> OnAdLoaded
	{
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x8ADDD3", Offset = "0x8ADDD3", VA = "0x8ADDD3")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x8ADEC9", Offset = "0x8ADEC9", VA = "0x8ADEC9")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000009")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x8ADFBF", Offset = "0x8ADFBF", VA = "0x8ADFBF")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x8AE0B5", Offset = "0x8AE0B5", VA = "0x8AE0B5")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400000A")]
	public event EventHandler<EventArgs> OnAdOpening
	{
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x8AE1AB", Offset = "0x8AE1AB", VA = "0x8AE1AB")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000399")]
		[Address(RVA = "0x8AE2A1", Offset = "0x8AE2A1", VA = "0x8AE2A1")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400000B")]
	public event EventHandler<EventArgs> OnAdClosed
	{
		[Token(Token = "0x600039A")]
		[Address(RVA = "0x8AE397", Offset = "0x8AE397", VA = "0x8AE397")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600039B")]
		[Address(RVA = "0x8AE48D", Offset = "0x8AE48D", VA = "0x8AE48D")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x1400000C")]
	public event EventHandler<EventArgs> OnAdLeavingApplication
	{
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x8AE583", Offset = "0x8AE583", VA = "0x8AE583")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x8AE679", Offset = "0x8AE679", VA = "0x8AE679")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x6000393")]
	[Address(RVA = "0x8AD850", Offset = "0x8AD850", VA = "0x8AD850")]
	public InterstitialAd(string adUnitId)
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
				int num4 = default;
				if (obj != null)
				{
					num4 = 0;
					num4++;
				}
				if (num4 == 0)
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
				if (obj != null)
				{
					int num9 = 0;
					num9++;
				}
				return;
			}
			int num10 = 0;
		}
		int num11 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600039E")]
	[Address(RVA = "0x8AE76F", Offset = "0x8AE76F", VA = "0x8AE76F")]
	public void LoadAd(AdRequest request)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x600039F")]
	[Address(RVA = "0x8AE82C", Offset = "0x8AE82C", VA = "0x8AE82C")]
	public bool IsLoaded()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003A0")]
	[Address(RVA = "0x8AE8EB", Offset = "0x8AE8EB", VA = "0x8AE8EB")]
	public void Show()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003A1")]
	[Address(RVA = "0x8AE9A5", Offset = "0x8AE9A5", VA = "0x8AE9A5")]
	public void Destroy()
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60003A2")]
	[Address(RVA = "0x8AEA5F", Offset = "0x8AEA5F", VA = "0x8AEA5F")]
	public string MediationAdapterClassName()
	{
		int num = 0;
		num++;
		/*Error: End of method reached without returning.*/;
	}
}
