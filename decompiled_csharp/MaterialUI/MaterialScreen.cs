using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x20000DF")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MaterialScreen : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40005E7")]
	[SerializeField]
	private bool m_OptionsControlledByScreenView;

	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x40005E8")]
	[SerializeField]
	private bool m_DisableWhenNotVisible;

	[FieldOffset(Offset = "0xE")]
	[Token(Token = "0x40005E9")]
	[SerializeField]
	private bool m_FadeIn;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005EA")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_FadeInTweenType;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40005EB")]
	[SerializeField]
	private float m_FadeInAlpha;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005EC")]
	[SerializeField]
	private AnimationCurve m_FadeInCustomCurve;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40005ED")]
	[SerializeField]
	private bool m_ScaleIn;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005EE")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_ScaleInTweenType;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40005EF")]
	[SerializeField]
	private float m_ScaleInScale;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005F0")]
	[SerializeField]
	private AnimationCurve m_ScaleInCustomCurve;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40005F1")]
	[SerializeField]
	private bool m_SlideIn;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005F2")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_SlideInTweenType;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40005F3")]
	[SerializeField]
	private ScreenView.KECBCAPIEEC m_SlideInDirection;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005F4")]
	[SerializeField]
	private bool m_AutoSlideInAmount;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40005F5")]
	[SerializeField]
	private float m_SlideInAmount;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005F6")]
	[SerializeField]
	private float m_SlideInPercent;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40005F7")]
	[SerializeField]
	private AnimationCurve m_SlideInCustomCurve;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005F8")]
	[SerializeField]
	private bool m_RippleIn;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40005F9")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_RippleInTweenType;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40005FA")]
	[SerializeField]
	private ScreenView.BGPOAAELKBF m_RippleInType;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40005FB")]
	[SerializeField]
	private Vector2 m_RippleInPosition;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40005FC")]
	[SerializeField]
	private AnimationCurve m_RippleInCustomCurve;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40005FD")]
	[SerializeField]
	private bool m_FadeOut;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40005FE")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_FadeOutTweenType;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40005FF")]
	[SerializeField]
	private float m_FadeOutAlpha;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000600")]
	[SerializeField]
	private AnimationCurve m_FadeOutCustomCurve;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000601")]
	[SerializeField]
	private bool m_ScaleOut;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000602")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_ScaleOutTweenType;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000603")]
	[SerializeField]
	private float m_ScaleOutScale;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000604")]
	[SerializeField]
	private AnimationCurve m_ScaleOutCustomCurve;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000605")]
	[SerializeField]
	private bool m_SlideOut;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000606")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_SlideOutTweenType;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000607")]
	[SerializeField]
	private ScreenView.KECBCAPIEEC m_SlideOutDirection;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000608")]
	[SerializeField]
	private bool m_AutoSlideOutAmount;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000609")]
	[SerializeField]
	private float m_SlideOutAmount;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x400060A")]
	[SerializeField]
	private float m_SlideOutPercent;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400060B")]
	[SerializeField]
	private AnimationCurve m_SlideOutCustomCurve;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x400060C")]
	[SerializeField]
	private bool m_RippleOut;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400060D")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_RippleOutTweenType;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x400060E")]
	[SerializeField]
	private ScreenView.BGPOAAELKBF m_RippleOutType;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400060F")]
	[SerializeField]
	private Vector2 m_RippleOutPosition;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000610")]
	[SerializeField]
	private AnimationCurve m_RippleOutCustomCurve;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000611")]
	[SerializeField]
	private float m_TransitionDuration;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000612")]
	private RectTransform IHPGAFJPFNN;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000613")]
	private ScreenView MGHAHEDFJED;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000614")]
	private RectTransform LCCJFBKCPBN;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000615")]
	private CanvasGroup HNOLNLPLBHI;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000616")]
	[SerializeField]
	private int m_ScreenIndex;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x4000617")]
	private int HDFKNMIHEAO;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000618")]
	private float PNGGFLPGOBO;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000619")]
	private float ICCGMJBMJCB;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400061A")]
	private Vector2 AMONKELJKHA;

	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x400061B")]
	private Vector3 GMJLHBHADHA;

	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x400061C")]
	private Vector3 NPIEDPMPMLH;

	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x400061D")]
	private Vector3 FABLAAAMELN;

	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x400061E")]
	private Vector3 EPDGGILJCFD;

	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x400061F")]
	private Vector2 JCFNBEGCLAD;

	[Token(Token = "0x1700024F")]
	public bool HDHFHHBLDAB
	{
		[Token(Token = "0x6002088")]
		[Address(RVA = "0xB20B12", Offset = "0xB20B12", VA = "0xB20B12")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600202C")]
		[Address(RVA = "0xB1C855", Offset = "0xB1C855", VA = "0xB1C855")]
		set
		{
		}
	}

	[Token(Token = "0x17000250")]
	public bool NNEADJNFHCK
	{
		[Token(Token = "0x600206C")]
		[Address(RVA = "0xB209A7", Offset = "0xB209A7", VA = "0xB209A7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020BD")]
		[Address(RVA = "0xB2204E", Offset = "0xB2204E", VA = "0xB2204E")]
		set
		{
		}
	}

	[Token(Token = "0x17000251")]
	public bool GHFKADBNGGI
	{
		[Token(Token = "0x6002062")]
		[Address(RVA = "0xB1D57E", Offset = "0xB1D57E", VA = "0xB1D57E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002042")]
		[Address(RVA = "0xB1D9E2", Offset = "0xB1D9E2", VA = "0xB1D9E2")]
		set
		{
		}
	}

	[Token(Token = "0x17000252")]
	public CGNCDIOFOAE.JFJCDFKGGKN JCBEALBHIBK
	{
		[Token(Token = "0x600206E")]
		[Address(RVA = "0xB1F3C6", Offset = "0xB1F3C6", VA = "0xB1F3C6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002094")]
		[Address(RVA = "0xB20B1B", Offset = "0xB20B1B", VA = "0xB20B1B")]
		set
		{
		}
	}

	[Token(Token = "0x17000253")]
	public float GHKJNAAJCCO
	{
		[Token(Token = "0x6002076")]
		[Address(RVA = "0xB1F3CE", Offset = "0xB1F3CE", VA = "0xB1F3CE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020A4")]
		[Address(RVA = "0xB20B27", Offset = "0xB20B27", VA = "0xB20B27")]
		set
		{
		}
	}

	[Token(Token = "0x17000254")]
	public AnimationCurve BDHMFGGIHBC
	{
		[Token(Token = "0x600203A")]
		[Address(RVA = "0xB1D792", Offset = "0xB1D792", VA = "0xB1D792")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002097")]
		[Address(RVA = "0xB20B37", Offset = "0xB20B37", VA = "0xB20B37")]
		set
		{
		}
	}

	[Token(Token = "0x17000255")]
	public bool BIFCILKDOGC
	{
		[Token(Token = "0x600208B")]
		[Address(RVA = "0xB1D6C0", Offset = "0xB1D6C0", VA = "0xB1D6C0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002080")]
		[Address(RVA = "0xB20ADB", Offset = "0xB20ADB", VA = "0xB20ADB")]
		set
		{
		}
	}

	[Token(Token = "0x17000256")]
	public CGNCDIOFOAE.JFJCDFKGGKN DODHOJGFJCC
	{
		[Token(Token = "0x60020A6")]
		[Address(RVA = "0xB1F3D6", Offset = "0xB1F3D6", VA = "0xB1F3D6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020A8")]
		[Address(RVA = "0xB20B43", Offset = "0xB20B43", VA = "0xB20B43")]
		set
		{
		}
	}

	[Token(Token = "0x17000257")]
	public float OLGAKKFEEDH
	{
		[Token(Token = "0x600206B")]
		[Address(RVA = "0xB1F3DE", Offset = "0xB1F3DE", VA = "0xB1F3DE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002022")]
		[Address(RVA = "0xB1C6ED", Offset = "0xB1C6ED", VA = "0xB1C6ED")]
		set
		{
		}
	}

	[Token(Token = "0x17000258")]
	public AnimationCurve BBNKAKJNLKJ
	{
		[Token(Token = "0x60020AF")]
		[Address(RVA = "0xB1F3E6", Offset = "0xB1F3E6", VA = "0xB1F3E6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002015")]
		[Address(RVA = "0xB1C646", Offset = "0xB1C646", VA = "0xB1C646")]
		set
		{
		}
	}

	[Token(Token = "0x17000259")]
	public bool NMHODDGLLCJ
	{
		[Token(Token = "0x6002045")]
		[Address(RVA = "0xB1D6C9", Offset = "0xB1D6C9", VA = "0xB1D6C9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002078")]
		[Address(RVA = "0xB20A1D", Offset = "0xB20A1D", VA = "0xB20A1D")]
		set
		{
		}
	}

	[Token(Token = "0x1700025A")]
	public CGNCDIOFOAE.JFJCDFKGGKN KLLNHCLMAAC
	{
		[Token(Token = "0x600209D")]
		[Address(RVA = "0xB1F3EE", Offset = "0xB1F3EE", VA = "0xB1F3EE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020A5")]
		[Address(RVA = "0xB20B4F", Offset = "0xB20B4F", VA = "0xB20B4F")]
		set
		{
		}
	}

	[Token(Token = "0x1700025B")]
	public ScreenView.KECBCAPIEEC DACJLLPAMFN
	{
		[Token(Token = "0x600201F")]
		[Address(RVA = "0xB1C6CE", Offset = "0xB1C6CE", VA = "0xB1C6CE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600207C")]
		[Address(RVA = "0xB20A48", Offset = "0xB20A48", VA = "0xB20A48")]
		set
		{
		}
	}

	[Token(Token = "0x1700025C")]
	public bool AFKKFLIKAIJ
	{
		[Token(Token = "0x60020B7")]
		[Address(RVA = "0xB21F5A", Offset = "0xB21F5A", VA = "0xB21F5A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020B1")]
		[Address(RVA = "0xB20B5B", Offset = "0xB20B5B", VA = "0xB20B5B")]
		set
		{
		}
	}

	[Token(Token = "0x1700025D")]
	public float JACNEEPPGLN
	{
		[Token(Token = "0x6002089")]
		[Address(RVA = "0xB20BF7", Offset = "0xB20BF7", VA = "0xB20BF7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600205D")]
		[Address(RVA = "0xB20933", Offset = "0xB20933", VA = "0xB20933")]
		set
		{
		}
	}

	[Token(Token = "0x1700025E")]
	public float CJBJGJDOLJB
	{
		[Token(Token = "0x6002079")]
		[Address(RVA = "0xB20A29", Offset = "0xB20A29", VA = "0xB20A29")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600202E")]
		[Address(RVA = "0xB1D6FB", Offset = "0xB1D6FB", VA = "0xB1D6FB")]
		set
		{
		}
	}

	[Token(Token = "0x1700025F")]
	public AnimationCurve IFJMIJGMPEL
	{
		[Token(Token = "0x60020B4")]
		[Address(RVA = "0xB1F3F6", Offset = "0xB1F3F6", VA = "0xB1F3F6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020BB")]
		[Address(RVA = "0xB20B67", Offset = "0xB20B67", VA = "0xB20B67")]
		set
		{
		}
	}

	[Token(Token = "0x17000260")]
	public bool LDMPHLCLDDB
	{
		[Token(Token = "0x600207F")]
		[Address(RVA = "0xB1D070", Offset = "0xB1D070", VA = "0xB1D070")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002092")]
		[Address(RVA = "0xB20B73", Offset = "0xB20B73", VA = "0xB20B73")]
		set
		{
		}
	}

	[Token(Token = "0x17000261")]
	public CGNCDIOFOAE.JFJCDFKGGKN EDJAJCKKILG
	{
		[Token(Token = "0x6002067")]
		[Address(RVA = "0xB1F3B6", Offset = "0xB1F3B6", VA = "0xB1F3B6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002053")]
		[Address(RVA = "0xB1F6F7", Offset = "0xB1F6F7", VA = "0xB1F6F7")]
		set
		{
		}
	}

	[Token(Token = "0x17000262")]
	public ScreenView.BGPOAAELKBF PNMCNEJOCHC
	{
		[Token(Token = "0x6002095")]
		[Address(RVA = "0xB21F77", Offset = "0xB21F77", VA = "0xB21F77")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020AB")]
		[Address(RVA = "0xB20B7F", Offset = "0xB20B7F", VA = "0xB20B7F")]
		set
		{
		}
	}

	[Token(Token = "0x17000263")]
	public Vector2 BFONOMHDMND
	{
		[Token(Token = "0x6002099")]
		[Address(RVA = "0xB21F87", Offset = "0xB21F87", VA = "0xB21F87")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002017")]
		[Address(RVA = "0xB1C65E", Offset = "0xB1C65E", VA = "0xB1C65E")]
		set
		{
		}
	}

	[Token(Token = "0x17000264")]
	public AnimationCurve HAKGFKPCDIO
	{
		[Token(Token = "0x60020A7")]
		[Address(RVA = "0xB1F3BE", Offset = "0xB1F3BE", VA = "0xB1F3BE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002016")]
		[Address(RVA = "0xB1C652", Offset = "0xB1C652", VA = "0xB1C652")]
		set
		{
		}
	}

	[Token(Token = "0x17000265")]
	public bool NFOCLMCANFA
	{
		[Token(Token = "0x6002060")]
		[Address(RVA = "0xB1D6DE", Offset = "0xB1D6DE", VA = "0xB1D6DE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600202F")]
		[Address(RVA = "0xB1D70B", Offset = "0xB1D70B", VA = "0xB1D70B")]
		set
		{
		}
	}

	[Token(Token = "0x17000266")]
	public CGNCDIOFOAE.JFJCDFKGGKN OEKKELIAKGI
	{
		[Token(Token = "0x6002084")]
		[Address(RVA = "0xB1F3FE", Offset = "0xB1F3FE", VA = "0xB1F3FE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002030")]
		[Address(RVA = "0xB1D717", Offset = "0xB1D717", VA = "0xB1D717")]
		set
		{
		}
	}

	[Token(Token = "0x17000267")]
	public float IFHOJBILKOF
	{
		[Token(Token = "0x600209E")]
		[Address(RVA = "0xB1F406", Offset = "0xB1F406", VA = "0xB1F406")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002090")]
		[Address(RVA = "0xB20B8B", Offset = "0xB20B8B", VA = "0xB20B8B")]
		set
		{
		}
	}

	[Token(Token = "0x17000268")]
	public AnimationCurve DIOJOOHCFMF
	{
		[Token(Token = "0x600208A")]
		[Address(RVA = "0xB1F40E", Offset = "0xB1F40E", VA = "0xB1F40E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600209B")]
		[Address(RVA = "0xB20B9B", Offset = "0xB20B9B", VA = "0xB20B9B")]
		set
		{
		}
	}

	[Token(Token = "0x17000269")]
	public bool JIMKCNLFAID
	{
		[Token(Token = "0x6002056")]
		[Address(RVA = "0xB1D6E7", Offset = "0xB1D6E7", VA = "0xB1D6E7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600201E")]
		[Address(RVA = "0xB1C6C2", Offset = "0xB1C6C2", VA = "0xB1C6C2")]
		set
		{
		}
	}

	[Token(Token = "0x1700026A")]
	public CGNCDIOFOAE.JFJCDFKGGKN NDMBKEEHPFP
	{
		[Token(Token = "0x600209C")]
		[Address(RVA = "0xB1F416", Offset = "0xB1F416", VA = "0xB1F416")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020A9")]
		[Address(RVA = "0xB20BA7", Offset = "0xB20BA7", VA = "0xB20BA7")]
		set
		{
		}
	}

	[Token(Token = "0x1700026B")]
	public float FMJCILPBOJD
	{
		[Token(Token = "0x6002091")]
		[Address(RVA = "0xB1F41E", Offset = "0xB1F41E", VA = "0xB1F41E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002044")]
		[Address(RVA = "0xB1F439", Offset = "0xB1F439", VA = "0xB1F439")]
		set
		{
		}
	}

	[Token(Token = "0x1700026C")]
	public AnimationCurve JKMDKIMIJBB
	{
		[Token(Token = "0x600204D")]
		[Address(RVA = "0xB1F426", Offset = "0xB1F426", VA = "0xB1F426")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002050")]
		[Address(RVA = "0xB1F6D6", Offset = "0xB1F6D6", VA = "0xB1F6D6")]
		set
		{
		}
	}

	[Token(Token = "0x1700026D")]
	public bool EFIOCBIHCJP
	{
		[Token(Token = "0x6002027")]
		[Address(RVA = "0xB1C72F", Offset = "0xB1C72F", VA = "0xB1C72F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002083")]
		[Address(RVA = "0xB20B03", Offset = "0xB20B03", VA = "0xB20B03")]
		set
		{
		}
	}

	[Token(Token = "0x1700026E")]
	public CGNCDIOFOAE.JFJCDFKGGKN NLJAELIGMEO
	{
		[Token(Token = "0x6002021")]
		[Address(RVA = "0xB1C6E2", Offset = "0xB1C6E2", VA = "0xB1C6E2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002026")]
		[Address(RVA = "0xB1C720", Offset = "0xB1C720", VA = "0xB1C720")]
		set
		{
		}
	}

	[Token(Token = "0x1700026F")]
	public ScreenView.KECBCAPIEEC OBMDMEHBOML
	{
		[Token(Token = "0x6002038")]
		[Address(RVA = "0xB1D770", Offset = "0xB1D770", VA = "0xB1D770")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002071")]
		[Address(RVA = "0xB209D3", Offset = "0xB209D3", VA = "0xB209D3")]
		set
		{
		}
	}

	[Token(Token = "0x17000270")]
	public bool GAKKNBOGKOD
	{
		[Token(Token = "0x6002075")]
		[Address(RVA = "0xB208FD", Offset = "0xB208FD", VA = "0xB208FD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020BC")]
		[Address(RVA = "0xB20BB3", Offset = "0xB20BB3", VA = "0xB20BB3")]
		set
		{
		}
	}

	[Token(Token = "0x17000271")]
	public float IBJLLOBNLNP
	{
		[Token(Token = "0x6002046")]
		[Address(RVA = "0xB1F449", Offset = "0xB1F449", VA = "0xB1F449")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002018")]
		[Address(RVA = "0xB1C66E", Offset = "0xB1C66E", VA = "0xB1C66E")]
		set
		{
		}
	}

	[Token(Token = "0x17000272")]
	public float DOBJKALNNCK
	{
		[Token(Token = "0x600201D")]
		[Address(RVA = "0xB1C6B7", Offset = "0xB1C6B7", VA = "0xB1C6B7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020AA")]
		[Address(RVA = "0xB20BC2", Offset = "0xB20BC2", VA = "0xB20BC2")]
		set
		{
		}
	}

	[Token(Token = "0x17000273")]
	public AnimationCurve OBJEMEMABHI
	{
		[Token(Token = "0x6002063")]
		[Address(RVA = "0xB1F42E", Offset = "0xB1F42E", VA = "0xB1F42E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600201A")]
		[Address(RVA = "0xB1C689", Offset = "0xB1C689", VA = "0xB1C689")]
		set
		{
		}
	}

	[Token(Token = "0x17000274")]
	public bool DNNHBIKHMNG
	{
		[Token(Token = "0x6002037")]
		[Address(RVA = "0xB1D6D2", Offset = "0xB1D6D2", VA = "0xB1D6D2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600207A")]
		[Address(RVA = "0xB20A31", Offset = "0xB20A31", VA = "0xB20A31")]
		set
		{
		}
	}

	[Token(Token = "0x17000275")]
	public CGNCDIOFOAE.JFJCDFKGGKN DOMPNPPNAIC
	{
		[Token(Token = "0x6002024")]
		[Address(RVA = "0xB1C709", Offset = "0xB1C709", VA = "0xB1C709")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002058")]
		[Address(RVA = "0xB1F727", Offset = "0xB1F727", VA = "0xB1F727")]
		set
		{
		}
	}

	[Token(Token = "0x17000276")]
	public ScreenView.BGPOAAELKBF BLPKLEOPOJN
	{
		[Token(Token = "0x6002034")]
		[Address(RVA = "0xB1D74A", Offset = "0xB1D74A", VA = "0xB1D74A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600205C")]
		[Address(RVA = "0xB20924", Offset = "0xB20924", VA = "0xB20924")]
		set
		{
		}
	}

	[Token(Token = "0x17000277")]
	public Vector2 LABPCPEJBMD
	{
		[Token(Token = "0x6002039")]
		[Address(RVA = "0xB1D77B", Offset = "0xB1D77B", VA = "0xB1D77B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002082")]
		[Address(RVA = "0xB20AF0", Offset = "0xB20AF0", VA = "0xB20AF0")]
		set
		{
		}
	}

	[Token(Token = "0x17000278")]
	public AnimationCurve BAAPOCPDMBF
	{
		[Token(Token = "0x60020BA")]
		[Address(RVA = "0xB22043", Offset = "0xB22043", VA = "0xB22043")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600202A")]
		[Address(RVA = "0xB1C753", Offset = "0xB1C753", VA = "0xB1C753")]
		set
		{
		}
	}

	[Token(Token = "0x17000279")]
	public float JOIJKEFEPOM
	{
		[Token(Token = "0x600204E")]
		[Address(RVA = "0xB1F3AB", Offset = "0xB1F3AB", VA = "0xB1F3AB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600203D")]
		[Address(RVA = "0xB1D88C", Offset = "0xB1D88C", VA = "0xB1D88C")]
		set
		{
		}
	}

	[Token(Token = "0x1700027A")]
	private RectTransform CMIFIGJOMKM
	{
		[Token(Token = "0x600204B")]
		[Address(RVA = "0xB1D111", Offset = "0xB1D111", VA = "0xB1D111")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700027B")]
	public ScreenView KMBEMMHGAII
	{
		[Token(Token = "0x6002041")]
		[Address(RVA = "0xB1D079", Offset = "0xB1D079", VA = "0xB1D079")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700027C")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x60020AC")]
		[Address(RVA = "0xB1C79C", Offset = "0xB1C79C", VA = "0xB1C79C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700027D")]
	public CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x600208F")]
		[Address(RVA = "0xB1D587", Offset = "0xB1D587", VA = "0xB1D587")]
		get
		{
			//IL_0008: Invalid comparison between VT and I4
			//IL_000c: Invalid comparison between VT and I4
			//IL_0010: Invalid comparison between VT and I4
			bool flag = default;
			_0021_00210 val = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					if (val == (_0021_00210)(object)0)
					{
					}
					if (val == (_0021_00210)(object)0)
					{
					}
					if (val == (_0021_00210)(object)0)
					{
						/*Error: End of method reached without returning.*/;
					}
				}
			}
		}
	}

	[Token(Token = "0x1700027E")]
	public int LMADIAPPOEE
	{
		[Token(Token = "0x6002068")]
		[Address(RVA = "0xB1D6F0", Offset = "0xB1D6F0", VA = "0xB1D6F0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020B0")]
		[Address(RVA = "0xB21FF3", Offset = "0xB21FF3", VA = "0xB21FF3")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6002019")]
	[Address(RVA = "0xB1C681", Offset = "0xB1C681", VA = "0xB1C681")]
	public float MCEAOLJCDAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600201B")]
	[Address(RVA = "0xB1C698", Offset = "0xB1C698", VA = "0xB1C698")]
	public void LOGBJKCMDKJ(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600201C")]
	[Address(RVA = "0xB1C6AB", Offset = "0xB1C6AB", VA = "0xB1C6AB")]
	public void FJHFAOFOJLL(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002020")]
	[Address(RVA = "0xB1C6D6", Offset = "0xB1C6D6", VA = "0xB1C6D6")]
	public bool ECLNDKMKCHH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002023")]
	[Address(RVA = "0xB1C6FD", Offset = "0xB1C6FD", VA = "0xB1C6FD")]
	public void EPLBJMBAILF(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002025")]
	[Address(RVA = "0xB1C714", Offset = "0xB1C714", VA = "0xB1C714")]
	public bool FBEGGHEKAPC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002028")]
	[Address(RVA = "0xB1C73B", Offset = "0xB1C73B", VA = "0xB1C73B")]
	public void CFGMJHNPIKB(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002029")]
	[Address(RVA = "0xB1C747", Offset = "0xB1C747", VA = "0xB1C747")]
	public void EEDNBCBOJLC(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[Token(Token = "0x600202B")]
	[Address(RVA = "0xB1C762", Offset = "0xB1C762", VA = "0xB1C762")]
	private Vector3 NCNHLJAAAAK()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600202D")]
	[Address(RVA = "0xB1C861", Offset = "0xB1C861", VA = "0xB1C861")]
	public void Interrupt()
	{
		ScreenView screenView = default;
		if ((object)screenView == null)
		{
		}
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		int num2 = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		Vector2 one = Vector2.one;
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		int num3 = 0;
		Vector2 zero2 = Vector2.zero;
		RectTransform rectTransform5 = default;
		if ((object)rectTransform5 == null)
		{
		}
		Vector2 zero3 = Vector2.zero;
		RectTransform rectTransform6 = default;
		if ((object)rectTransform6 == null)
		{
		}
		RectTransform rectTransform7 = default;
		if ((object)rectTransform7 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num4 = 0;
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		int num5 = 0;
		RectTransform rectTransform8 = default;
		if ((object)rectTransform8 == null)
		{
		}
		ScreenView screenView2 = default;
		if ((object)screenView2 == null)
		{
		}
		int num6 = 0;
		RectTransform rectTransform9 = default;
		if ((object)rectTransform9 == null)
		{
		}
		RectTransform rectTransform10 = default;
		if ((object)rectTransform10 == null)
		{
		}
		int num7 = 0;
		Vector2 zero4 = Vector2.zero;
		RectTransform rectTransform11 = default;
		if ((object)rectTransform11 == null)
		{
		}
		Vector2 one2 = Vector2.one;
		RectTransform rectTransform12 = default;
		if ((object)rectTransform12 == null)
		{
		}
		int num8 = 0;
		Vector2 zero5 = Vector2.zero;
		RectTransform rectTransform13 = default;
		if ((object)rectTransform13 == null)
		{
		}
		Vector2 zero6 = Vector2.zero;
		RectTransform rectTransform14 = default;
		if ((object)rectTransform14 == null)
		{
		}
		RectTransform rectTransform15 = default;
		if ((object)rectTransform15 == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		int num9 = 0;
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		int num10 = 0;
		RectTransform rectTransform16 = default;
		if ((object)rectTransform16 == null)
		{
		}
		RectTransform rectTransform17 = default;
		if ((object)rectTransform17 == null)
		{
		}
		GameObject gameObject3 = default;
		if ((object)gameObject3 == null)
		{
		}
		ScreenView screenView3 = default;
		if (0 > 0 && (object)screenView3 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6002031")]
	[Address(RVA = "0xB1D723", Offset = "0xB1D723", VA = "0xB1D723")]
	public void GGJGKJIBEDI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002032")]
	[Address(RVA = "0xB1D72F", Offset = "0xB1D72F", VA = "0xB1D72F")]
	public void NBPPCHNPKHO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002033")]
	[Address(RVA = "0xB1D73B", Offset = "0xB1D73B", VA = "0xB1D73B")]
	public void DJJPGIDPJDL(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002035")]
	[Address(RVA = "0xB1D755", Offset = "0xB1D755", VA = "0xB1D755")]
	public void PLNJEBPEEOK(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002036")]
	[Address(RVA = "0xB1D768", Offset = "0xB1D768", VA = "0xB1D768")]
	public CGNCDIOFOAE.JFJCDFKGGKN BPEJALCBACH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600203B")]
	[Address(RVA = "0xB1D79A", Offset = "0xB1D79A", VA = "0xB1D79A")]
	public void DHCAPGDFKBB(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[Token(Token = "0x600203C")]
	[Address(RVA = "0xB1D7A9", Offset = "0xB1D7A9", VA = "0xB1D7A9")]
	private Vector2 ENLEFHHKLPO()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x600203E")]
	[Address(RVA = "0xB1D89F", Offset = "0xB1D89F", VA = "0xB1D89F")]
	public void IFOAPKNLMDC(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600203F")]
	[Address(RVA = "0xB1D8AB", Offset = "0xB1D8AB", VA = "0xB1D8AB")]
	public CanvasGroup CCECAEDCLKC()
	{
		//IL_0008: Invalid comparison between VT and I4
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		_0021_00210 val = default;
		if (val == (_0021_00210)(object)0)
		{
		}
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6002040")]
	[Address(RVA = "0xB1D9D6", Offset = "0xB1D9D6", VA = "0xB1D9D6")]
	public void LOMOGIFIADA(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6002043")]
	[Address(RVA = "0xB1D9EE", Offset = "0xB1D9EE", VA = "0xB1D9EE")]
	private void Update()
	{
		int num;
		ScreenView screenView = default;
		RectTransform rectTransform = default;
		RectTransform rectTransform2 = default;
		RectTransform rectTransform3 = default;
		RectTransform rectTransform4 = default;
		RectTransform rectTransform5 = default;
		RectTransform rectTransform6 = default;
		RectTransform rectTransform7 = default;
		RectTransform rectTransform8 = default;
		GameObject gameObject = default;
		CanvasGroup canvasGroup = default;
		RectTransform rectTransform9 = default;
		RectTransform rectTransform10 = default;
		RectTransform rectTransform11 = default;
		RectTransform rectTransform12 = default;
		RectTransform rectTransform13 = default;
		CanvasGroup canvasGroup2 = default;
		RectTransform rectTransform14 = default;
		RectTransform rectTransform15 = default;
		RectTransform rectTransform16 = default;
		RectTransform rectTransform17 = default;
		ScreenView screenView2 = default;
		RectTransform rectTransform18 = default;
		RectTransform rectTransform19 = default;
		RectTransform rectTransform20 = default;
		RectTransform rectTransform21 = default;
		RectTransform rectTransform22 = default;
		RectTransform rectTransform23 = default;
		RectTransform rectTransform24 = default;
		RectTransform rectTransform25 = default;
		GameObject gameObject2 = default;
		CanvasGroup canvasGroup3 = default;
		RectTransform rectTransform26 = default;
		RectTransform rectTransform27 = default;
		GameObject gameObject3 = default;
		ScreenView screenView3 = default;
		do
		{
			num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (num == 1)
			{
				if ((object)screenView == null)
				{
				}
				int num2 = 0;
				if ((object)rectTransform == null)
				{
				}
				if ((object)rectTransform2 == null)
				{
				}
				int num3 = 0;
				Vector2 zero = Vector2.zero;
				if ((object)rectTransform3 == null)
				{
				}
				Vector2 one = Vector2.one;
				if ((object)rectTransform4 == null)
				{
				}
				int num4 = 0;
				Vector2 zero2 = Vector2.zero;
				if ((object)rectTransform5 == null)
				{
				}
				Vector2 zero3 = Vector2.zero;
				if ((object)rectTransform6 == null)
				{
				}
				if ((object)rectTransform7 == null)
				{
				}
				if ((object)rectTransform8 == null)
				{
				}
				if ((object)gameObject == null)
				{
				}
				int num5 = 0;
				if ((object)canvasGroup == null)
				{
				}
				int num6 = 0;
				if ((object)rectTransform9 == null)
				{
				}
				if (num != 1)
				{
					continue;
				}
				if (0 == 0)
				{
				}
				if (0 == 0)
				{
				}
				if ((object)rectTransform10 == null)
				{
				}
				if ((object)rectTransform11 == null)
				{
				}
				if ((object)rectTransform12 == null)
				{
				}
				if ((object)rectTransform13 == null)
				{
				}
				if (0 == 0)
				{
				}
				int num7 = 0;
				if ((object)canvasGroup2 == null)
				{
				}
				if ((object)rectTransform14 == null)
				{
				}
				int num8 = 0;
				if ((object)rectTransform15 == null)
				{
				}
				if ((object)rectTransform16 == null)
				{
				}
				int num9 = 0;
				if ((object)rectTransform17 != null)
				{
				}
			}
			if (num == 2)
			{
				if ((object)screenView2 == null)
				{
				}
				int num10 = 0;
				if ((object)rectTransform18 == null)
				{
				}
				if ((object)rectTransform19 == null)
				{
				}
				int num11 = 0;
				Vector2 zero4 = Vector2.zero;
				if ((object)rectTransform20 == null)
				{
				}
				Vector2 one2 = Vector2.one;
				if ((object)rectTransform21 == null)
				{
				}
				int num12 = 0;
				Vector2 zero5 = Vector2.zero;
				if ((object)rectTransform22 == null)
				{
				}
				Vector2 zero6 = Vector2.zero;
				if ((object)rectTransform23 == null)
				{
				}
				if ((object)rectTransform24 == null)
				{
				}
				if ((object)rectTransform25 == null)
				{
				}
				if ((object)gameObject2 == null)
				{
				}
				int num13 = 0;
				if ((object)canvasGroup3 == null)
				{
				}
				int num14 = 0;
				if ((object)rectTransform26 == null)
				{
				}
				if ((object)rectTransform27 != null)
				{
				}
			}
			if ((object)gameObject3 == null)
			{
			}
			int num15 = 0;
			if ((object)screenView3 != null)
			{
			}
		}
		while (num != 2);
		if (0 == 0)
		{
		}
		int num16 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6002047")]
	[Address(RVA = "0xB1F454", Offset = "0xB1F454", VA = "0xB1F454")]
	public AnimationCurve IJLJBDHEHDA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002048")]
	[Address(RVA = "0xB1F45C", Offset = "0xB1F45C", VA = "0xB1F45C")]
	private Vector3 GJGIJDDEACI()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6002049")]
	[Address(RVA = "0xB1F496", Offset = "0xB1F496", VA = "0xB1F496")]
	public void MKHEJCAPKMM(ScreenView.KECBCAPIEEC PIABGLFGICC)
	{
	}

	[Token(Token = "0x600204A")]
	[Address(RVA = "0xB1F4A5", Offset = "0xB1F4A5", VA = "0xB1F4A5")]
	public void TransitionOutWithoutTransition()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x600204C")]
	[Address(RVA = "0xB1F6C2", Offset = "0xB1F6C2", VA = "0xB1F6C2")]
	public float JJFNDIEJPOF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600204F")]
	[Address(RVA = "0xB1F6CA", Offset = "0xB1F6CA", VA = "0xB1F6CA")]
	public void BPAEFHDNMAO(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002051")]
	[Address(RVA = "0xB1F6E2", Offset = "0xB1F6E2", VA = "0xB1F6E2")]
	public void HKFADEALDLG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002052")]
	[Address(RVA = "0xB1F6EE", Offset = "0xB1F6EE", VA = "0xB1F6EE")]
	public bool FIOAPCCMCJG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002054")]
	[Address(RVA = "0xB1F703", Offset = "0xB1F703", VA = "0xB1F703")]
	public void OFAKGOPMGFJ(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002055")]
	[Address(RVA = "0xB1F70F", Offset = "0xB1F70F", VA = "0xB1F70F")]
	public bool GHIEKLICJNJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002057")]
	[Address(RVA = "0xB1F71B", Offset = "0xB1F71B", VA = "0xB1F71B")]
	public void DGLIHJMDLIL(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[Token(Token = "0x6002059")]
	[Address(RVA = "0xB1F736", Offset = "0xB1F736", VA = "0xB1F736")]
	public void TransitionOut()
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		int num = 0;
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		ScreenView screenView = default;
		if ((object)screenView == null)
		{
		}
		int num2 = 0;
		bool flag = default;
		ScreenView screenView2 = default;
		if (!flag || (object)screenView2 == null)
		{
		}
		ScreenView screenView3 = default;
		if ((object)screenView3 == null)
		{
		}
		int num3 = 0;
		bool flag2 = default;
		ScreenView screenView4 = default;
		if (!flag2 || (object)screenView4 == null)
		{
		}
		ScreenView screenView5 = default;
		if ((object)screenView5 == null)
		{
		}
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		ScreenView screenView6 = default;
		if ((object)screenView6 == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		int num4 = 0;
		Vector2 vector = ENLEFHHKLPO();
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		int num5 = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		int num6 = 0;
		RectTransform rectTransform5 = default;
		if ((object)rectTransform5 == null)
		{
		}
		RectTransform rectTransform6 = default;
		if ((object)rectTransform6 == null)
		{
		}
		int num7 = 0;
		RectTransform rectTransform7 = default;
		if ((object)rectTransform7 == null)
		{
		}
		RectTransform rectTransform8 = default;
		if ((object)rectTransform8 == null)
		{
		}
		RectTransform rectTransform9 = default;
		if ((object)rectTransform9 == null)
		{
		}
		RectTransform rectTransform10 = default;
		if ((object)rectTransform10 == null)
		{
		}
		CanvasGroup canvasGroup3 = default;
		if ((object)canvasGroup3 == null)
		{
		}
		int num8 = 0;
		RectTransform rectTransform11 = default;
		if ((object)rectTransform11 == null)
		{
		}
		if ((long)rectTransform11 == 2)
		{
		}
		if ((long)rectTransform11 == 3)
		{
			int num9 = 0;
		}
		int num10 = 0;
		int num11 = 0;
		if (-19L <= 3L)
		{
		}
		if (num11 != 0)
		{
			int num12 = 0;
		}
		int num13 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x600205A")]
	[Address(RVA = "0xB20909", Offset = "0xB20909", VA = "0xB20909")]
	public void FDHLNILAIEP(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600205B")]
	[Address(RVA = "0xB2091C", Offset = "0xB2091C", VA = "0xB2091C")]
	public float ACNJJHNADLK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600205E")]
	[Address(RVA = "0xB20943", Offset = "0xB20943", VA = "0xB20943")]
	public CGNCDIOFOAE.JFJCDFKGGKN BAININLEEBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600205F")]
	[Address(RVA = "0xB2094B", Offset = "0xB2094B", VA = "0xB2094B")]
	public void EIKOELAGANK(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002061")]
	[Address(RVA = "0xB2095A", Offset = "0xB2095A", VA = "0xB2095A")]
	public AnimationCurve DKGMOFIKOBG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002064")]
	[Address(RVA = "0xB20965", Offset = "0xB20965", VA = "0xB20965")]
	public void PJHOEEAEBBF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002065")]
	[Address(RVA = "0xB20971", Offset = "0xB20971", VA = "0xB20971")]
	public CGNCDIOFOAE.JFJCDFKGGKN OHHKINOICEN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002066")]
	[Address(RVA = "0xB2097C", Offset = "0xB2097C", VA = "0xB2097C")]
	public void MJJGGILHLOM(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002069")]
	[Address(RVA = "0xB20988", Offset = "0xB20988", VA = "0xB20988")]
	public void CILMANJBGCA(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600206A")]
	[Address(RVA = "0xB20998", Offset = "0xB20998", VA = "0xB20998")]
	public void GACLGOBCIGJ(ScreenView.KECBCAPIEEC PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600206D")]
	[Address(RVA = "0xB209B0", Offset = "0xB209B0", VA = "0xB209B0")]
	public void FNIJDDEDPBO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600206F")]
	[Address(RVA = "0xB209BC", Offset = "0xB209BC", VA = "0xB209BC")]
	public float KHMHAHAOKLA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002070")]
	[Address(RVA = "0xB209C7", Offset = "0xB209C7", VA = "0xB209C7")]
	public void OJJINEPMPBD(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002072")]
	[Address(RVA = "0xB209E2", Offset = "0xB209E2", VA = "0xB209E2")]
	public void NFBLGJFLEHO(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002073")]
	[Address(RVA = "0xB209EE", Offset = "0xB209EE", VA = "0xB209EE")]
	public void FMIEHOIODHD(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002074")]
	[Address(RVA = "0xB20A01", Offset = "0xB20A01", VA = "0xB20A01")]
	public Vector2 JFHLCGCLNKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002077")]
	[Address(RVA = "0xB20A15", Offset = "0xB20A15", VA = "0xB20A15")]
	public CGNCDIOFOAE.JFJCDFKGGKN EMIKLFMHPOP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600207B")]
	[Address(RVA = "0xB20A40", Offset = "0xB20A40", VA = "0xB20A40")]
	public CGNCDIOFOAE.JFJCDFKGGKN AJLCPMOCDHN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600207D")]
	[Address(RVA = "0xB2073A", Offset = "0xB2073A", VA = "0xB2073A")]
	private void PJFBHPJABNG()
	{
		int num = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		Vector2 vector2 = default;
		Vector3 vector = vector2;
		Vector2 vector3 = ENLEFHHKLPO();
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x600207E")]
	[Address(RVA = "0xB20A54", Offset = "0xB20A54", VA = "0xB20A54")]
	public MaterialScreen()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002081")]
	[Address(RVA = "0xB20AE7", Offset = "0xB20AE7", VA = "0xB20AE7")]
	public bool LIKDLIGPNMP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002085")]
	[Address(RVA = "0xB1FF91", Offset = "0xB1FF91", VA = "0xB1FF91")]
	private void FBEEBAINDAD()
	{
		ScreenView screenView = default;
		if ((object)screenView == null)
		{
		}
		ScreenView screenView2 = default;
		if ((object)screenView2 == null)
		{
		}
		ScreenView screenView3 = default;
		if ((object)screenView3 == null)
		{
		}
		ScreenView screenView4 = default;
		if ((object)screenView4 == null)
		{
		}
		ScreenView screenView5 = default;
		if ((object)screenView5 == null)
		{
		}
		ScreenView screenView6 = default;
		if ((object)screenView6 == null)
		{
		}
		ScreenView screenView7 = default;
		if ((object)screenView7 == null)
		{
		}
		ScreenView screenView8 = default;
		if ((object)screenView8 == null)
		{
		}
		ScreenView screenView9 = default;
		if ((object)screenView9 == null)
		{
		}
		ScreenView screenView10 = default;
		if ((object)screenView10 == null)
		{
		}
		ScreenView screenView11 = default;
		if ((object)screenView11 == null)
		{
		}
		ScreenView screenView12 = default;
		if ((object)screenView12 == null)
		{
		}
		ScreenView screenView13 = default;
		if ((object)screenView13 == null)
		{
		}
		ScreenView screenView14 = default;
		if ((object)screenView14 == null)
		{
		}
		ScreenView screenView15 = default;
		if ((object)screenView15 == null)
		{
		}
		ScreenView screenView16 = default;
		if ((object)screenView16 == null)
		{
		}
		ScreenView screenView17 = default;
		if ((object)screenView17 == null)
		{
		}
		ScreenView screenView18 = default;
		if ((object)screenView18 == null)
		{
		}
		ScreenView screenView19 = default;
		if ((object)screenView19 == null)
		{
		}
		ScreenView screenView20 = default;
		if ((object)screenView20 == null)
		{
		}
		ScreenView screenView21 = default;
		if ((object)screenView21 == null)
		{
		}
		ScreenView screenView22 = default;
		if ((object)screenView22 == null)
		{
		}
		ScreenView screenView23 = default;
		if ((object)screenView23 == null)
		{
		}
		ScreenView screenView24 = default;
		if ((object)screenView24 == null)
		{
		}
		ScreenView screenView25 = default;
		if ((object)screenView25 == null)
		{
		}
		ScreenView screenView26 = default;
		if ((object)screenView26 == null)
		{
		}
		ScreenView screenView27 = default;
		if ((object)screenView27 == null)
		{
		}
		ScreenView screenView28 = default;
		if ((object)screenView28 == null)
		{
		}
		ScreenView screenView29 = default;
		if ((object)screenView29 == null)
		{
		}
		ScreenView screenView30 = default;
		if ((object)screenView30 == null)
		{
		}
		ScreenView screenView31 = default;
		if ((object)screenView31 == null)
		{
		}
		ScreenView screenView32 = default;
		if ((object)screenView32 == null)
		{
		}
		ScreenView screenView33 = default;
		if ((object)screenView33 == null)
		{
		}
		ScreenView screenView34 = default;
		if ((object)screenView34 == null)
		{
		}
		ScreenView screenView35 = default;
		if ((object)screenView35 == null)
		{
		}
		ScreenView screenView36 = default;
		if ((object)screenView36 == null)
		{
		}
		ScreenView screenView37 = default;
		if ((object)screenView37 == null)
		{
		}
		ScreenView screenView38 = default;
		if ((object)screenView38 == null)
		{
		}
		ScreenView screenView39 = default;
		if ((object)screenView39 == null)
		{
		}
		ScreenView screenView40 = default;
		if ((object)screenView40 == null)
		{
		}
		ScreenView screenView41 = default;
		if ((object)screenView41 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6002086")]
	[Address(RVA = "0xB20BD5", Offset = "0xB20BD5", VA = "0xB20BD5")]
	public void BCAIJCGJNPH(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002087")]
	[Address(RVA = "0xB20BE8", Offset = "0xB20BE8", VA = "0xB20BE8")]
	public void HELDPPHBBPP(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600208C")]
	[Address(RVA = "0xB20BFF", Offset = "0xB20BFF", VA = "0xB20BFF")]
	public void BOKICPLLAMM(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[Token(Token = "0x600208D")]
	[Address(RVA = "0xB20C0B", Offset = "0xB20C0B", VA = "0xB20C0B")]
	public void EJPPLAMBFIC()
	{
		ScreenView screenView = default;
		if ((object)screenView == null)
		{
		}
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		int num2 = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		Vector2 one = Vector2.one;
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		int num3 = 0;
		Vector2 zero2 = Vector2.zero;
		RectTransform rectTransform5 = default;
		if ((object)rectTransform5 == null)
		{
		}
		Vector2 zero3 = Vector2.zero;
		RectTransform rectTransform6 = default;
		if ((object)rectTransform6 == null)
		{
		}
		RectTransform rectTransform7 = default;
		if ((object)rectTransform7 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		int num4 = 0;
		RectTransform rectTransform8 = default;
		if ((object)rectTransform8 == null)
		{
		}
		ScreenView screenView2 = default;
		if ((object)screenView2 == null)
		{
		}
		int num5 = 0;
		RectTransform rectTransform9 = default;
		if ((object)rectTransform9 == null)
		{
		}
		RectTransform rectTransform10 = default;
		if ((object)rectTransform10 == null)
		{
		}
		int num6 = 0;
		Vector2 zero4 = Vector2.zero;
		RectTransform rectTransform11 = default;
		if ((object)rectTransform11 == null)
		{
		}
		Vector2 one2 = Vector2.one;
		RectTransform rectTransform12 = default;
		if ((object)rectTransform12 == null)
		{
		}
		int num7 = 0;
		Vector2 zero5 = Vector2.zero;
		RectTransform rectTransform13 = default;
		if ((object)rectTransform13 == null)
		{
		}
		Vector2 zero6 = Vector2.zero;
		RectTransform rectTransform14 = default;
		if ((object)rectTransform14 == null)
		{
		}
		RectTransform rectTransform15 = default;
		if ((object)rectTransform15 == null)
		{
		}
		GameObject gameObject2 = default;
		if ((object)gameObject2 == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		int num8 = 0;
		RectTransform rectTransform16 = default;
		if ((object)rectTransform16 == null)
		{
		}
		RectTransform rectTransform17 = default;
		if ((object)rectTransform17 == null)
		{
		}
		GameObject gameObject3 = default;
		if ((object)gameObject3 == null)
		{
		}
		ScreenView screenView3 = default;
		if ((object)screenView3 != null)
		{
		}
	}

	[Token(Token = "0x600208E")]
	[Address(RVA = "0xB2157E", Offset = "0xB2157E", VA = "0xB2157E")]
	public void TransitionIn()
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		int num = 0;
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		ScreenView screenView = default;
		if ((object)screenView == null)
		{
		}
		int num2 = 0;
		bool flag = default;
		ScreenView screenView2 = default;
		if (!flag || (object)screenView2 == null)
		{
		}
		ScreenView screenView3 = default;
		if ((object)screenView3 == null)
		{
		}
		int num3 = 0;
		bool flag2 = default;
		ScreenView screenView4 = default;
		if (!flag2 || (object)screenView4 == null)
		{
		}
		ScreenView screenView5 = default;
		if ((object)screenView5 == null)
		{
		}
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		ScreenView screenView6 = default;
		if ((object)screenView6 == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		int num4 = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		int num5 = 0;
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		RectTransform rectTransform5 = default;
		if ((object)rectTransform5 == null)
		{
		}
		RectTransform rectTransform6 = default;
		if ((object)rectTransform6 == null)
		{
		}
		RectTransform rectTransform7 = default;
		if ((object)rectTransform7 == null)
		{
		}
		RectTransform rectTransform8 = default;
		if ((object)rectTransform8 == null)
		{
		}
		CanvasGroup canvasGroup3 = default;
		if ((object)canvasGroup3 == null)
		{
		}
		int num6 = 0;
		RectTransform rectTransform9 = default;
		if ((object)rectTransform9 == null)
		{
		}
		if ((long)rectTransform9 == 2)
		{
		}
		if ((long)rectTransform9 == 3)
		{
			int num7 = 0;
		}
		int num8 = 0;
		int num9 = 0;
		if (-17L <= 3L)
		{
			int num10 = 0;
		}
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		RectTransform rectTransform10 = default;
		if ((object)rectTransform10 == null)
		{
		}
		RectTransform rectTransform11 = default;
		if ((object)rectTransform11 == null)
		{
		}
		int num14 = 0;
		int num15 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6002093")]
	[Address(RVA = "0xB21F63", Offset = "0xB21F63", VA = "0xB21F63")]
	public Vector2 NCIMCLDMGPG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002096")]
	[Address(RVA = "0xB21F7F", Offset = "0xB21F7F", VA = "0xB21F7F")]
	public ScreenView.BGPOAAELKBF NBNJKMNLGIN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002098")]
	[Address(RVA = "0xB2144B", Offset = "0xB2144B", VA = "0xB2144B")]
	public CanvasGroup NCFGACLECEE()
	{
		//IL_0008: Invalid comparison between VT and I4
		//IL_000f: Invalid comparison between VT and I4
		//IL_0013: Invalid comparison between VT and I4
		bool flag = default;
		_0021_00210 val = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				if (val == (_0021_00210)(object)0)
				{
				}
				int num2 = 0;
				if (val == (_0021_00210)(object)0)
				{
				}
				if (val == (_0021_00210)(object)0)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x600209A")]
	[Address(RVA = "0xB21F9B", Offset = "0xB21F9B", VA = "0xB21F9B")]
	public Vector2 AOJIMMPFEAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600209F")]
	[Address(RVA = "0xB21FAF", Offset = "0xB21FAF", VA = "0xB21FAF")]
	public void GPJCMJMAJLF(AnimationCurve PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020A0")]
	[Address(RVA = "0xB21FBB", Offset = "0xB21FBB", VA = "0xB21FBB")]
	public float CIDOKMPGMKP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020A1")]
	[Address(RVA = "0xB21FC6", Offset = "0xB21FC6", VA = "0xB21FC6")]
	public AnimationCurve INGMJEENEOD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020A2")]
	[Address(RVA = "0xB21FD1", Offset = "0xB21FD1", VA = "0xB21FD1")]
	public AnimationCurve BNDCPBNNEJM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020A3")]
	[Address(RVA = "0xB21442", Offset = "0xB21442", VA = "0xB21442")]
	public bool APIOAMOMHDA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020AD")]
	[Address(RVA = "0xB21FDC", Offset = "0xB21FDC", VA = "0xB21FDC")]
	public void BNHCPDPLLJD(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020AE")]
	[Address(RVA = "0xB21FEB", Offset = "0xB21FEB", VA = "0xB21FEB")]
	public float MOJFOBBHOJN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020B2")]
	[Address(RVA = "0xB22002", Offset = "0xB22002", VA = "0xB22002")]
	public void FIBFFAJFHHJ(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020B3")]
	[Address(RVA = "0xB22011", Offset = "0xB22011", VA = "0xB22011")]
	public float FFKOHCJBEPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020B5")]
	[Address(RVA = "0xB2201C", Offset = "0xB2201C", VA = "0xB2201C")]
	public void MIIGMEEGOME(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020B6")]
	[Address(RVA = "0xB2202C", Offset = "0xB2202C", VA = "0xB2202C")]
	public float NAAKEBAJMCF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020B8")]
	[Address(RVA = "0xB22034", Offset = "0xB22034", VA = "0xB22034")]
	public void NHEDDHLPIKM(ScreenView.BGPOAAELKBF PIABGLFGICC)
	{
	}

	[Token(Token = "0x60020B9")]
	[Address(RVA = "0xB1F4DD", Offset = "0xB1F4DD", VA = "0xB1F4DD")]
	private Vector2 KOLLOGCBINA()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Vector3 vector2 = default;
		Vector2 vector = vector2;
		/*Error: End of method reached without returning.*/;
	}
}
