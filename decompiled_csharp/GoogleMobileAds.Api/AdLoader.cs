using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api;

[Token(Token = "0x2000056")]
public class AdLoader
{
	[Token(Token = "0x2000057")]
	public class Builder
	{
		[Token(Token = "0x1700004B")]
		internal string AdUnitId
		{
			[Token(Token = "0x6000333")]
			[Address(RVA = "0x8AA583", Offset = "0x8AA583", VA = "0x8AA583")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000334")]
			[Address(RVA = "0x8AACB7", Offset = "0x8AACB7", VA = "0x8AACB7")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700004C")]
		internal HashSet<NativeAdType> AdTypes
		{
			[Token(Token = "0x6000335")]
			[Address(RVA = "0x8AA5BF", Offset = "0x8AA5BF", VA = "0x8AA5BF")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000336")]
			[Address(RVA = "0x8AACC3", Offset = "0x8AACC3", VA = "0x8AACC3")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700004D")]
		internal HashSet<string> TemplateIds
		{
			[Token(Token = "0x6000337")]
			[Address(RVA = "0x8AA5AB", Offset = "0x8AA5AB", VA = "0x8AA5AB")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x6000338")]
			[Address(RVA = "0x8AACCF", Offset = "0x8AACCF", VA = "0x8AACCF")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700004E")]
		internal Dictionary<string, Action<CustomNativeTemplateAd, string>> CustomNativeTemplateClickHandlers
		{
			[Token(Token = "0x6000339")]
			[Address(RVA = "0x8AA597", Offset = "0x8AA597", VA = "0x8AA597")]
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}
			[Token(Token = "0x600033A")]
			[Address(RVA = "0x8AACDB", Offset = "0x8AACDB", VA = "0x8AACDB")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x6000332")]
		[Address(RVA = "0x8AABE7", Offset = "0x8AABE7", VA = "0x8AABE7")]
		public Builder(string adUnitId)
		{
		}

		[Token(Token = "0x600033B")]
		[Address(RVA = "0x8AACE7", Offset = "0x8AACE7", VA = "0x8AACE7")]
		public Builder ForCustomNativeAd(string templateId)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600033C")]
		[Address(RVA = "0x8AAD87", Offset = "0x8AAD87", VA = "0x8AAD87")]
		public Builder ForCustomNativeAd(string templateId, Action<CustomNativeTemplateAd, string> callback)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		[Token(Token = "0x600033D")]
		[Address(RVA = "0x8AAE4D", Offset = "0x8AAE4D", VA = "0x8AAE4D")]
		public AdLoader Build()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000211")]
	private IAdLoaderClient adLoaderClient;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000212")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	[CompilerGenerated]
	private EventHandler<AdFailedToLoadEventArgs> m_OnAdFailedToLoad;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000213")]
	[CompilerGenerated]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x0", Offset = "0x0")]
	private EventHandler<CustomNativeEventArgs> m_OnCustomNativeTemplateAdLoaded;

	[Token(Token = "0x17000047")]
	public Dictionary<string, Action<CustomNativeTemplateAd, string>> CustomNativeTemplateClickHandlers
	{
		[Token(Token = "0x6000327")]
		[Address(RVA = "0x8A2323", Offset = "0x8A2323", VA = "0x8A2323")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000328")]
		[Address(RVA = "0x8AA59F", Offset = "0x8AA59F", VA = "0x8AA59F")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000048")]
	public string AdUnitId
	{
		[Token(Token = "0x6000329")]
		[Address(RVA = "0x8A231B", Offset = "0x8A231B", VA = "0x8A231B")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600032A")]
		[Address(RVA = "0x8AA58B", Offset = "0x8AA58B", VA = "0x8AA58B")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000049")]
	public HashSet<NativeAdType> AdTypes
	{
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x8A2337", Offset = "0x8A2337", VA = "0x8A2337")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600032C")]
		[Address(RVA = "0x8AA5C7", Offset = "0x8AA5C7", VA = "0x8AA5C7")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700004A")]
	public HashSet<string> TemplateIds
	{
		[Token(Token = "0x600032D")]
		[Address(RVA = "0x8A233F", Offset = "0x8A233F", VA = "0x8A233F")]
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600032E")]
		[Address(RVA = "0x8AA5B3", Offset = "0x8AA5B3", VA = "0x8AA5B3")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x14000001")]
	public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad
	{
		[Token(Token = "0x6000323")]
		[Address(RVA = "0x8AA68A", Offset = "0x8AA68A", VA = "0x8AA68A")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000324")]
		[Address(RVA = "0x8AA780", Offset = "0x8AA780", VA = "0x8AA780")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x14000002")]
	public event EventHandler<CustomNativeEventArgs> OnCustomNativeTemplateAdLoaded
	{
		[Token(Token = "0x6000325")]
		[Address(RVA = "0x8AA876", Offset = "0x8AA876", VA = "0x8AA876")]
		add
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
		[Token(Token = "0x6000326")]
		[Address(RVA = "0x8AA96C", Offset = "0x8AA96C", VA = "0x8AA96C")]
		remove
		{
			int num = 0;
			Delegate obj = default;
			if (obj == null)
			{
			}
		}
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0x8AA12C", Offset = "0x8AA12C", VA = "0x8AA12C")]
	private AdLoader(Builder builder)
	{
		//IL_0008: Expected Obj, but got I4
		//IL_000f: Expected Obj, but got I4
		//IL_0018: Expected Obj, but got I4
		int num = 0;
		string text = string.Copy((string)0);
		if (Type.GetType((string)0) == null && Type.GetType((string)0) == null)
		{
			int num2 = 0;
		}
		MethodInfo methodInfo = default;
		if (methodInfo == null)
		{
		}
		if (num != 0)
		{
			int num3 = 0;
		}
		int num4 = 0;
		if (methodInfo == null)
		{
		}
		int num5 = 0;
		object obj = default;
		int num6 = default;
		if (obj != null && obj == null)
		{
			num6 = 0;
		}
		Utils.CheckInitialization();
		if (num6 == 0)
		{
		}
		int num7 = 0;
		if (num7 + 1 == 0)
		{
		}
		int num8 = 0;
		num8++;
	}

	[Token(Token = "0x600032F")]
	[Address(RVA = "0x8AAA62", Offset = "0x8AAA62", VA = "0x8AAA62")]
	public void LoadAd(AdRequest request)
	{
		int num = 0;
		num++;
	}
}
