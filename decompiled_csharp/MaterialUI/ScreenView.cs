using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000E0")]
[ExecuteInEditMode]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class ScreenView : UIBehaviour
{
	[Token(Token = "0x20000E1")]
	public enum KECBCAPIEEC
	{
		[Token(Token = "0x4000653")]
		Left,
		[Token(Token = "0x4000654")]
		Right,
		[Token(Token = "0x4000655")]
		Up,
		[Token(Token = "0x4000656")]
		Down
	}

	[Token(Token = "0x20000E2")]
	public enum BGPOAAELKBF
	{
		[Token(Token = "0x4000658")]
		MousePosition,
		[Token(Token = "0x4000659")]
		Manual,
		[Token(Token = "0x400065A")]
		Center
	}

	[Token(Token = "0x20000E3")]
	public enum FKNEKMCOLPM
	{
		[Token(Token = "0x400065C")]
		In,
		[Token(Token = "0x400065D")]
		Out,
		[Token(Token = "0x400065E")]
		InOut
	}

	[Serializable]
	[Token(Token = "0x20000E4")]
	public class OnScreenTransitionUnityEvent : UnityEvent<int>
	{
		[Token(Token = "0x600219E")]
		[Address(RVA = "0xD0DAD4", Offset = "0xD0DAD4", VA = "0xD0DAD4")]
		public OnScreenTransitionUnityEvent()
		{
		}
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000620")]
	[SerializeField]
	private MaterialScreen[] m_MaterialScreens;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000621")]
	[SerializeField]
	private int m_CurrentScreen;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000622")]
	private int HFECAPBLFPA;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000623")]
	[SerializeField]
	private bool m_FadeIn;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000624")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_FadeInTweenType;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000625")]
	[SerializeField]
	private float m_FadeInAlpha;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000626")]
	[SerializeField]
	private AnimationCurve m_FadeInCustomCurve;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000627")]
	[SerializeField]
	private bool m_ScaleIn;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000628")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_ScaleInTweenType;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000629")]
	[SerializeField]
	private float m_ScaleInScale;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400062A")]
	[SerializeField]
	private AnimationCurve m_ScaleInCustomCurve;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400062B")]
	[SerializeField]
	private bool m_SlideIn;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400062C")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_SlideInTweenType;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400062D")]
	[SerializeField]
	private KECBCAPIEEC m_SlideInDirection;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400062E")]
	[SerializeField]
	private bool m_AutoSlideInAmount;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400062F")]
	[SerializeField]
	private float m_SlideInAmount;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000630")]
	[SerializeField]
	private float m_SlideInPercent;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000631")]
	[SerializeField]
	private AnimationCurve m_SlideInCustomCurve;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000632")]
	[SerializeField]
	private bool m_RippleIn;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000633")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_RippleInTweenType;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000634")]
	[SerializeField]
	private BGPOAAELKBF m_RippleInType;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000635")]
	[SerializeField]
	private Vector2 m_RippleInPosition;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000636")]
	[SerializeField]
	private AnimationCurve m_RippleInCustomCurve;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000637")]
	[SerializeField]
	private bool m_FadeOut;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000638")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_FadeOutTweenType;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000639")]
	[SerializeField]
	private float m_FadeOutAlpha;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400063A")]
	[SerializeField]
	private AnimationCurve m_FadeOutCustomCurve;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x400063B")]
	[SerializeField]
	private bool m_ScaleOut;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400063C")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_ScaleOutTweenType;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x400063D")]
	[SerializeField]
	private float m_ScaleOutScale;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400063E")]
	[SerializeField]
	private AnimationCurve m_ScaleOutCustomCurve;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400063F")]
	[SerializeField]
	private bool m_SlideOut;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000640")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_SlideOutTweenType;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000641")]
	[SerializeField]
	private KECBCAPIEEC m_SlideOutDirection;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000642")]
	[SerializeField]
	private bool m_AutoSlideOutAmount;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000643")]
	[SerializeField]
	private float m_SlideOutAmount;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000644")]
	[SerializeField]
	private float m_SlideOutPercent;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000645")]
	[SerializeField]
	private AnimationCurve m_SlideOutCustomCurve;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000646")]
	[SerializeField]
	private bool m_RippleOut;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000647")]
	[SerializeField]
	private CGNCDIOFOAE.JFJCDFKGGKN m_RippleOutTweenType;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000648")]
	[SerializeField]
	private BGPOAAELKBF m_RippleOutType;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000649")]
	[SerializeField]
	private Vector2 m_RippleOutPosition;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x400064A")]
	[SerializeField]
	private AnimationCurve m_RippleOutCustomCurve;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400064B")]
	[SerializeField]
	private float m_TransitionDuration;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x400064C")]
	[SerializeField]
	private FKNEKMCOLPM m_TransitionType;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400064D")]
	private Canvas CODLJKCIPKM;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x400064E")]
	private GraphicRaycaster CPGGPHPDJGA;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400064F")]
	[SerializeField]
	private OnScreenTransitionUnityEvent m_OnScreenEndTransition;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000650")]
	[SerializeField]
	private OnScreenTransitionUnityEvent m_OnScreenBeginTransition;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000651")]
	private int MHKMPJLICOG;

	[Token(Token = "0x1700027F")]
	public MaterialScreen[] CHNOFLLHLLP
	{
		[Token(Token = "0x600215E")]
		[Address(RVA = "0xD0BB12", Offset = "0xD0BB12", VA = "0xD0BB12")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002130")]
		[Address(RVA = "0xD0C76C", Offset = "0xD0C76C", VA = "0xD0C76C")]
		set
		{
		}
	}

	[Token(Token = "0x17000280")]
	public int DCALAOBACKA
	{
		[Token(Token = "0x6002161")]
		[Address(RVA = "0xD0BB0A", Offset = "0xD0BB0A", VA = "0xD0BB0A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002131")]
		[Address(RVA = "0xD0C778", Offset = "0xD0C778", VA = "0xD0C778")]
		set
		{
		}
	}

	[Token(Token = "0x17000281")]
	public int APEMGFNIOCG
	{
		[Token(Token = "0x6002164")]
		[Address(RVA = "0xD0D567", Offset = "0xD0D567", VA = "0xD0D567")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000282")]
	public bool GHFKADBNGGI
	{
		[Token(Token = "0x6002163")]
		[Address(RVA = "0xD0D55E", Offset = "0xD0D55E", VA = "0xD0D55E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020EF")]
		[Address(RVA = "0xD0C249", Offset = "0xD0C249", VA = "0xD0C249")]
		set
		{
		}
	}

	[Token(Token = "0x17000283")]
	public CGNCDIOFOAE.JFJCDFKGGKN JCBEALBHIBK
	{
		[Token(Token = "0x6002199")]
		[Address(RVA = "0xD0D7C0", Offset = "0xD0D7C0", VA = "0xD0D7C0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002184")]
		[Address(RVA = "0xD0D6C1", Offset = "0xD0D6C1", VA = "0xD0D6C1")]
		set
		{
		}
	}

	[Token(Token = "0x17000284")]
	public float GHKJNAAJCCO
	{
		[Token(Token = "0x6002186")]
		[Address(RVA = "0xD0D6D9", Offset = "0xD0D6D9", VA = "0xD0D6D9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600215B")]
		[Address(RVA = "0xD0D514", Offset = "0xD0D514", VA = "0xD0D514")]
		set
		{
		}
	}

	[Token(Token = "0x17000285")]
	public AnimationCurve BDHMFGGIHBC
	{
		[Token(Token = "0x60020F1")]
		[Address(RVA = "0xD0C260", Offset = "0xD0C260", VA = "0xD0C260")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600215D")]
		[Address(RVA = "0xD0D52C", Offset = "0xD0D52C", VA = "0xD0D52C")]
		set
		{
		}
	}

	[Token(Token = "0x17000286")]
	public bool BIFCILKDOGC
	{
		[Token(Token = "0x6002103")]
		[Address(RVA = "0xD0C340", Offset = "0xD0C340", VA = "0xD0C340")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600218F")]
		[Address(RVA = "0xD0D73F", Offset = "0xD0D73F", VA = "0xD0D73F")]
		set
		{
		}
	}

	[Token(Token = "0x17000287")]
	public CGNCDIOFOAE.JFJCDFKGGKN DODHOJGFJCC
	{
		[Token(Token = "0x6002153")]
		[Address(RVA = "0xD0D3CD", Offset = "0xD0D3CD", VA = "0xD0D3CD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600214D")]
		[Address(RVA = "0xD0D397", Offset = "0xD0D397", VA = "0xD0D397")]
		set
		{
		}
	}

	[Token(Token = "0x17000288")]
	public float OLGAKKFEEDH
	{
		[Token(Token = "0x600216C")]
		[Address(RVA = "0xD0D5B6", Offset = "0xD0D5B6", VA = "0xD0D5B6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600217F")]
		[Address(RVA = "0xD0D67E", Offset = "0xD0D67E", VA = "0xD0D67E")]
		set
		{
		}
	}

	[Token(Token = "0x17000289")]
	public AnimationCurve BBNKAKJNLKJ
	{
		[Token(Token = "0x6002118")]
		[Address(RVA = "0xD0C4F7", Offset = "0xD0C4F7", VA = "0xD0C4F7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002165")]
		[Address(RVA = "0xD0D56F", Offset = "0xD0D56F", VA = "0xD0D56F")]
		set
		{
		}
	}

	[Token(Token = "0x1700028A")]
	public bool NMHODDGLLCJ
	{
		[Token(Token = "0x60020D9")]
		[Address(RVA = "0xD0BE89", Offset = "0xD0BE89", VA = "0xD0BE89")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002136")]
		[Address(RVA = "0xD0C7B3", Offset = "0xD0C7B3", VA = "0xD0C7B3")]
		set
		{
		}
	}

	[Token(Token = "0x1700028B")]
	public CGNCDIOFOAE.JFJCDFKGGKN KLLNHCLMAAC
	{
		[Token(Token = "0x600214B")]
		[Address(RVA = "0xD0D37F", Offset = "0xD0D37F", VA = "0xD0D37F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600213A")]
		[Address(RVA = "0xD0C7E1", Offset = "0xD0C7E1", VA = "0xD0C7E1")]
		set
		{
		}
	}

	[Token(Token = "0x1700028C")]
	public KECBCAPIEEC DACJLLPAMFN
	{
		[Token(Token = "0x600219C")]
		[Address(RVA = "0xD0D800", Offset = "0xD0D800", VA = "0xD0D800")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020F9")]
		[Address(RVA = "0xD0C2B5", Offset = "0xD0C2B5", VA = "0xD0C2B5")]
		set
		{
		}
	}

	[Token(Token = "0x1700028D")]
	public bool AFKKFLIKAIJ
	{
		[Token(Token = "0x6002181")]
		[Address(RVA = "0xD0D69D", Offset = "0xD0D69D", VA = "0xD0D69D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600211E")]
		[Address(RVA = "0xD0C550", Offset = "0xD0C550", VA = "0xD0C550")]
		set
		{
		}
	}

	[Token(Token = "0x1700028E")]
	public float JACNEEPPGLN
	{
		[Token(Token = "0x600215C")]
		[Address(RVA = "0xD0D524", Offset = "0xD0D524", VA = "0xD0D524")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002189")]
		[Address(RVA = "0xD0D6F6", Offset = "0xD0D6F6", VA = "0xD0D6F6")]
		set
		{
		}
	}

	[Token(Token = "0x1700028F")]
	public float CJBJGJDOLJB
	{
		[Token(Token = "0x600211D")]
		[Address(RVA = "0xD0C548", Offset = "0xD0C548", VA = "0xD0C548")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020CE")]
		[Address(RVA = "0xD0BB55", Offset = "0xD0BB55", VA = "0xD0BB55")]
		set
		{
		}
	}

	[Token(Token = "0x17000290")]
	public AnimationCurve IFJMIJGMPEL
	{
		[Token(Token = "0x600212C")]
		[Address(RVA = "0xD0C73D", Offset = "0xD0C73D", VA = "0xD0C73D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002100")]
		[Address(RVA = "0xD0C31D", Offset = "0xD0C31D", VA = "0xD0C31D")]
		set
		{
		}
	}

	[Token(Token = "0x17000291")]
	public bool LDMPHLCLDDB
	{
		[Token(Token = "0x60020C9")]
		[Address(RVA = "0xD0BA7A", Offset = "0xD0BA7A", VA = "0xD0BA7A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002182")]
		[Address(RVA = "0xD0D6A6", Offset = "0xD0D6A6", VA = "0xD0D6A6")]
		set
		{
		}
	}

	[Token(Token = "0x17000292")]
	public CGNCDIOFOAE.JFJCDFKGGKN EDJAJCKKILG
	{
		[Token(Token = "0x60020BE")]
		[Address(RVA = "0xD0B8A4", Offset = "0xD0B8A4", VA = "0xD0B8A4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002178")]
		[Address(RVA = "0xD0D63D", Offset = "0xD0D63D", VA = "0xD0D63D")]
		set
		{
		}
	}

	[Token(Token = "0x17000293")]
	public BGPOAAELKBF PNMCNEJOCHC
	{
		[Token(Token = "0x6002171")]
		[Address(RVA = "0xD0D5EA", Offset = "0xD0D5EA", VA = "0xD0D5EA")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600213B")]
		[Address(RVA = "0xD0C7ED", Offset = "0xD0C7ED", VA = "0xD0C7ED")]
		set
		{
		}
	}

	[Token(Token = "0x17000294")]
	public Vector2 BFONOMHDMND
	{
		[Token(Token = "0x600212E")]
		[Address(RVA = "0xD0C750", Offset = "0xD0C750", VA = "0xD0C750")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002169")]
		[Address(RVA = "0xD0D593", Offset = "0xD0D593", VA = "0xD0D593")]
		set
		{
		}
	}

	[Token(Token = "0x17000295")]
	public AnimationCurve HAKGFKPCDIO
	{
		[Token(Token = "0x6002151")]
		[Address(RVA = "0xD0D3BA", Offset = "0xD0D3BA", VA = "0xD0D3BA")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002172")]
		[Address(RVA = "0xD0D5F2", Offset = "0xD0D5F2", VA = "0xD0D5F2")]
		set
		{
		}
	}

	[Token(Token = "0x17000296")]
	public bool NFOCLMCANFA
	{
		[Token(Token = "0x60020DE")]
		[Address(RVA = "0xD0BEC8", Offset = "0xD0BEC8", VA = "0xD0BEC8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002187")]
		[Address(RVA = "0xD0D6E1", Offset = "0xD0D6E1", VA = "0xD0D6E1")]
		set
		{
		}
	}

	[Token(Token = "0x17000297")]
	public CGNCDIOFOAE.JFJCDFKGGKN OEKKELIAKGI
	{
		[Token(Token = "0x6002162")]
		[Address(RVA = "0xD0D556", Offset = "0xD0D556", VA = "0xD0D556")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600216E")]
		[Address(RVA = "0xD0D5CA", Offset = "0xD0D5CA", VA = "0xD0D5CA")]
		set
		{
		}
	}

	[Token(Token = "0x17000298")]
	public float IFHOJBILKOF
	{
		[Token(Token = "0x60020D5")]
		[Address(RVA = "0xD0BE5B", Offset = "0xD0BE5B", VA = "0xD0BE5B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020DC")]
		[Address(RVA = "0xD0BEAD", Offset = "0xD0BEAD", VA = "0xD0BEAD")]
		set
		{
		}
	}

	[Token(Token = "0x17000299")]
	public AnimationCurve DIOJOOHCFMF
	{
		[Token(Token = "0x600214F")]
		[Address(RVA = "0xD0D3B2", Offset = "0xD0D3B2", VA = "0xD0D3B2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020C6")]
		[Address(RVA = "0xD0BA56", Offset = "0xD0BA56", VA = "0xD0BA56")]
		set
		{
		}
	}

	[Token(Token = "0x1700029A")]
	public bool JIMKCNLFAID
	{
		[Token(Token = "0x60020F6")]
		[Address(RVA = "0xD0C291", Offset = "0xD0C291", VA = "0xD0C291")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020CD")]
		[Address(RVA = "0xD0BB49", Offset = "0xD0BB49", VA = "0xD0BB49")]
		set
		{
		}
	}

	[Token(Token = "0x1700029B")]
	public CGNCDIOFOAE.JFJCDFKGGKN NDMBKEEHPFP
	{
		[Token(Token = "0x600216B")]
		[Address(RVA = "0xD0D5AB", Offset = "0xD0D5AB", VA = "0xD0D5AB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002133")]
		[Address(RVA = "0xD0C790", Offset = "0xD0C790", VA = "0xD0C790")]
		set
		{
		}
	}

	[Token(Token = "0x1700029C")]
	public float FMJCILPBOJD
	{
		[Token(Token = "0x60020D4")]
		[Address(RVA = "0xD0BE50", Offset = "0xD0BE50", VA = "0xD0BE50")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020FB")]
		[Address(RVA = "0xD0C2CC", Offset = "0xD0C2CC", VA = "0xD0C2CC")]
		set
		{
		}
	}

	[Token(Token = "0x1700029D")]
	public AnimationCurve JKMDKIMIJBB
	{
		[Token(Token = "0x60020EC")]
		[Address(RVA = "0xD0C227", Offset = "0xD0C227", VA = "0xD0C227")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600217E")]
		[Address(RVA = "0xD0D66F", Offset = "0xD0D66F", VA = "0xD0D66F")]
		set
		{
		}
	}

	[Token(Token = "0x1700029E")]
	public bool EFIOCBIHCJP
	{
		[Token(Token = "0x600213F")]
		[Address(RVA = "0xD0CBEC", Offset = "0xD0CBEC", VA = "0xD0CBEC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600214E")]
		[Address(RVA = "0xD0D3A3", Offset = "0xD0D3A3", VA = "0xD0D3A3")]
		set
		{
		}
	}

	[Token(Token = "0x1700029F")]
	public CGNCDIOFOAE.JFJCDFKGGKN NLJAELIGMEO
	{
		[Token(Token = "0x6002152")]
		[Address(RVA = "0xD0D3C2", Offset = "0xD0D3C2", VA = "0xD0D3C2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020E2")]
		[Address(RVA = "0xD0C1A1", Offset = "0xD0C1A1", VA = "0xD0C1A1")]
		set
		{
		}
	}

	[Token(Token = "0x170002A0")]
	public KECBCAPIEEC OBMDMEHBOML
	{
		[Token(Token = "0x600214A")]
		[Address(RVA = "0xD0D374", Offset = "0xD0D374", VA = "0xD0D374")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020C8")]
		[Address(RVA = "0xD0BA6B", Offset = "0xD0BA6B", VA = "0xD0BA6B")]
		set
		{
		}
	}

	[Token(Token = "0x170002A1")]
	public bool GAKKNBOGKOD
	{
		[Token(Token = "0x6002128")]
		[Address(RVA = "0xD0C5C2", Offset = "0xD0C5C2", VA = "0xD0C5C2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002115")]
		[Address(RVA = "0xD0C4D3", Offset = "0xD0C4D3", VA = "0xD0C4D3")]
		set
		{
		}
	}

	[Token(Token = "0x170002A2")]
	public float IBJLLOBNLNP
	{
		[Token(Token = "0x6002155")]
		[Address(RVA = "0xD0D3E4", Offset = "0xD0D3E4", VA = "0xD0D3E4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020E1")]
		[Address(RVA = "0xD0C18E", Offset = "0xD0C18E", VA = "0xD0C18E")]
		set
		{
		}
	}

	[Token(Token = "0x170002A3")]
	public float DOBJKALNNCK
	{
		[Token(Token = "0x600218E")]
		[Address(RVA = "0xD0D734", Offset = "0xD0D734", VA = "0xD0D734")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020FF")]
		[Address(RVA = "0xD0C30A", Offset = "0xD0C30A", VA = "0xD0C30A")]
		set
		{
		}
	}

	[Token(Token = "0x170002A4")]
	public AnimationCurve OBJEMEMABHI
	{
		[Token(Token = "0x6002176")]
		[Address(RVA = "0xD0D627", Offset = "0xD0D627", VA = "0xD0D627")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020C1")]
		[Address(RVA = "0xD0B8C7", Offset = "0xD0B8C7", VA = "0xD0B8C7")]
		set
		{
		}
	}

	[Token(Token = "0x170002A5")]
	public bool DNNHBIKHMNG
	{
		[Token(Token = "0x600216F")]
		[Address(RVA = "0xD0D5D6", Offset = "0xD0D5D6", VA = "0xD0D5D6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002180")]
		[Address(RVA = "0xD0D68E", Offset = "0xD0D68E", VA = "0xD0D68E")]
		set
		{
		}
	}

	[Token(Token = "0x170002A6")]
	public CGNCDIOFOAE.JFJCDFKGGKN DOMPNPPNAIC
	{
		[Token(Token = "0x6002109")]
		[Address(RVA = "0xD0C389", Offset = "0xD0C389", VA = "0xD0C389")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020F2")]
		[Address(RVA = "0xD0C268", Offset = "0xD0C268", VA = "0xD0C268")]
		set
		{
		}
	}

	[Token(Token = "0x170002A7")]
	public BGPOAAELKBF BLPKLEOPOJN
	{
		[Token(Token = "0x600211C")]
		[Address(RVA = "0xD0C53D", Offset = "0xD0C53D", VA = "0xD0C53D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002139")]
		[Address(RVA = "0xD0C7D2", Offset = "0xD0C7D2", VA = "0xD0C7D2")]
		set
		{
		}
	}

	[Token(Token = "0x170002A8")]
	public Vector2 LABPCPEJBMD
	{
		[Token(Token = "0x6002196")]
		[Address(RVA = "0xD0D789", Offset = "0xD0D789", VA = "0xD0D789")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020DB")]
		[Address(RVA = "0xD0BE9A", Offset = "0xD0BE9A", VA = "0xD0BE9A")]
		set
		{
		}
	}

	[Token(Token = "0x170002A9")]
	public AnimationCurve BAAPOCPDMBF
	{
		[Token(Token = "0x60020D1")]
		[Address(RVA = "0xD0BB87", Offset = "0xD0BB87", VA = "0xD0BB87")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020EB")]
		[Address(RVA = "0xD0C218", Offset = "0xD0C218", VA = "0xD0C218")]
		set
		{
		}
	}

	[Token(Token = "0x170002AA")]
	public float JOIJKEFEPOM
	{
		[Token(Token = "0x60020E5")]
		[Address(RVA = "0xD0C1CC", Offset = "0xD0C1CC", VA = "0xD0C1CC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600211F")]
		[Address(RVA = "0xD0C55C", Offset = "0xD0C55C", VA = "0xD0C55C")]
		set
		{
		}
	}

	[Token(Token = "0x170002AB")]
	public FKNEKMCOLPM LKDDMKOCBGL
	{
		[Token(Token = "0x600210E")]
		[Address(RVA = "0xD0B905", Offset = "0xD0B905", VA = "0xD0B905")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002154")]
		[Address(RVA = "0xD0D3D5", Offset = "0xD0D3D5", VA = "0xD0D3D5")]
		set
		{
		}
	}

	[Token(Token = "0x170002AC")]
	public Canvas EBEAPKNMFFK
	{
		[Token(Token = "0x6002134")]
		[Address(RVA = "0xD0C79F", Offset = "0xD0C79F", VA = "0xD0C79F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002158")]
		[Address(RVA = "0xD0D447", Offset = "0xD0D447", VA = "0xD0D447")]
		set
		{
		}
	}

	[Token(Token = "0x170002AD")]
	public GraphicRaycaster KKPOHNAAKJP
	{
		[Token(Token = "0x6002177")]
		[Address(RVA = "0xD0D632", Offset = "0xD0D632", VA = "0xD0D632")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002145")]
		[Address(RVA = "0xD0D1FA", Offset = "0xD0D1FA", VA = "0xD0D1FA")]
		set
		{
		}
	}

	[Token(Token = "0x170002AE")]
	public OnScreenTransitionUnityEvent EJENJMDLOBM
	{
		[Token(Token = "0x60020DD")]
		[Address(RVA = "0xD0BEBD", Offset = "0xD0BEBD", VA = "0xD0BEBD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002121")]
		[Address(RVA = "0xD0C578", Offset = "0xD0C578", VA = "0xD0C578")]
		set
		{
		}
	}

	[Token(Token = "0x170002AF")]
	public OnScreenTransitionUnityEvent LJKBNILLGFO
	{
		[Token(Token = "0x60020F0")]
		[Address(RVA = "0xD0C255", Offset = "0xD0C255", VA = "0xD0C255")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60020F8")]
		[Address(RVA = "0xD0C2A6", Offset = "0xD0C2A6", VA = "0xD0C2A6")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60020BF")]
	[Address(RVA = "0xD0B8AC", Offset = "0xD0B8AC", VA = "0xD0B8AC")]
	public void CJEAKHMCNAD(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020C0")]
	[Address(RVA = "0xD0B8BB", Offset = "0xD0B8BB", VA = "0xD0B8BB")]
	public void JFPPFJEIGBA(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60020C2")]
	[Address(RVA = "0xD0B8D6", Offset = "0xD0B8D6", VA = "0xD0B8D6")]
	public void Transition(string AENECOJLMAM)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020C3")]
	[Address(RVA = "0xD0BA27", Offset = "0xD0BA27", VA = "0xD0BA27")]
	public void DLGFBEDLEAM(OnScreenTransitionUnityEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020C4")]
	[Address(RVA = "0xD0BA36", Offset = "0xD0BA36", VA = "0xD0BA36")]
	public Vector2 JIAIPPPMGHG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020C5")]
	[Address(RVA = "0xD0BA4A", Offset = "0xD0BA4A", VA = "0xD0BA4A")]
	public bool BJPFDEHFFLK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020C7")]
	[Address(RVA = "0xD0BA62", Offset = "0xD0BA62", VA = "0xD0BA62")]
	public bool OODAOGAHAAE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020CA")]
	[Address(RVA = "0xD0BA83", Offset = "0xD0BA83", VA = "0xD0BA83")]
	public void EHHALLCMBGO(KECBCAPIEEC PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020CB")]
	[Address(RVA = "0xD0BA8F", Offset = "0xD0BA8F", VA = "0xD0BA8F")]
	public KECBCAPIEEC CMDLGBBPMDD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60020CC")]
	[Address(RVA = "0xD0BA97", Offset = "0xD0BA97", VA = "0xD0BA97")]
	public unsafe void NextScreen(bool EKKAPPEMMOO = true)
	{
		if (EKKAPPEMMOO)
		{
			FKNEKMCOLPM fKNEKMCOLPM = default;
			((FKNEKMCOLPM*)(int)fKNEKMCOLPM)->value__ = (EKKAPPEMMOO ? 1 : 0);
		}
	}

	[SpecialName]
	[Token(Token = "0x60020CF")]
	[Address(RVA = "0xD0BB65", Offset = "0xD0BB65", VA = "0xD0BB65")]
	public void FEPNGPEFNEE(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020D0")]
	[Address(RVA = "0xD0BB78", Offset = "0xD0BB78", VA = "0xD0BB78")]
	public void HHHAFNEGBJG(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60020D2")]
	[Address(RVA = "0xD0BB92", Offset = "0xD0BB92", VA = "0xD0BB92", Slot = "6")]
	protected override void Start()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			int num2 = 0;
			num2++;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			if ((object)gameObject == null)
			{
			}
			int num6 = 0;
			while ((object)gameObject != null)
			{
			}
			if ((object)gameObject == null)
			{
			}
			int num7 = 0;
			if ((object)gameObject == null)
			{
			}
			GameObject gameObject2 = default;
			if ((object)gameObject2 == null)
			{
			}
			if ((object)gameObject2 == null)
			{
			}
			int num8 = 0;
			if ((object)gameObject2 == null)
			{
			}
			RectTransform rectTransform = default;
			if ((object)rectTransform != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60020D3")]
	[Address(RVA = "0xD0BE41", Offset = "0xD0BE41", VA = "0xD0BE41")]
	public void ALDFHFAFLLI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020D6")]
	[Address(RVA = "0xD0BE63", Offset = "0xD0BE63", VA = "0xD0BE63")]
	public OnScreenTransitionUnityEvent PFLOFJOGLBP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020D7")]
	[Address(RVA = "0xD0BE6E", Offset = "0xD0BE6E", VA = "0xD0BE6E")]
	public void JHGHFDJOBML(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020D8")]
	[Address(RVA = "0xD0BE7E", Offset = "0xD0BE7E", VA = "0xD0BE7E")]
	public AnimationCurve POOLMGGILDC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020DA")]
	[Address(RVA = "0xD0BE92", Offset = "0xD0BE92", VA = "0xD0BE92")]
	public CGNCDIOFOAE.JFJCDFKGGKN AADDFEICHMG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020DF")]
	[Address(RVA = "0xD0BED1", Offset = "0xD0BED1", VA = "0xD0BED1")]
	public bool FCAJDJPGMPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60020E0")]
	[Address(RVA = "0xD0BEDA", Offset = "0xD0BEDA", VA = "0xD0BEDA", Slot = "17")]
	protected virtual void BJCEJDACOPK()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			if ((object)gameObject == null)
			{
			}
			int num6 = 0;
			while ((object)gameObject != null)
			{
			}
			if ((object)gameObject == null)
			{
			}
			int num7 = 0;
			if ((object)gameObject == null)
			{
			}
			GameObject gameObject2 = default;
			if ((object)gameObject2 == null)
			{
			}
			int num8 = 0;
			if ((object)gameObject2 == null)
			{
			}
			int num9 = 0;
			if ((object)gameObject2 == null)
			{
			}
			RectTransform rectTransform = default;
			if ((object)rectTransform != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60020E3")]
	[Address(RVA = "0xD0C1B0", Offset = "0xD0C1B0", VA = "0xD0C1B0")]
	public void IIKNFPADJCM(AnimationCurve PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020E4")]
	[Address(RVA = "0xD0C1BC", Offset = "0xD0C1BC", VA = "0xD0C1BC")]
	public void NEMGNAKGLAF(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020E6")]
	[Address(RVA = "0xD0C1D7", Offset = "0xD0C1D7", VA = "0xD0C1D7")]
	public bool GAGIDMJHNKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020E7")]
	[Address(RVA = "0xD0C1E3", Offset = "0xD0C1E3", VA = "0xD0C1E3")]
	public void AGIDBBDEAOO(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020E8")]
	[Address(RVA = "0xD0C1F6", Offset = "0xD0C1F6", VA = "0xD0C1F6")]
	public CGNCDIOFOAE.JFJCDFKGGKN ICHKLEGOLMN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020E9")]
	[Address(RVA = "0xD0C201", Offset = "0xD0C201", VA = "0xD0C201")]
	public OnScreenTransitionUnityEvent CMBGCNEKEIH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020EA")]
	[Address(RVA = "0xD0C20C", Offset = "0xD0C20C", VA = "0xD0C20C")]
	public void JKDFICKHPMK(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020ED")]
	[Address(RVA = "0xD0C232", Offset = "0xD0C232", VA = "0xD0C232")]
	public AnimationCurve AJABKIODDEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020EE")]
	[Address(RVA = "0xD0C23A", Offset = "0xD0C23A", VA = "0xD0C23A")]
	public void IMHICPKMBNA(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020F3")]
	[Address(RVA = "0xD0C277", Offset = "0xD0C277", VA = "0xD0C277")]
	public bool GEILEKNJFAM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020F4")]
	[Address(RVA = "0xD0C280", Offset = "0xD0C280", VA = "0xD0C280")]
	public bool MLOGFFBLBKP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020F5")]
	[Address(RVA = "0xD0C289", Offset = "0xD0C289", VA = "0xD0C289")]
	public AnimationCurve BECDIMMOHJH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020F7")]
	[Address(RVA = "0xD0C29A", Offset = "0xD0C29A", VA = "0xD0C29A")]
	public void IOGPBJDAKDM(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020FA")]
	[Address(RVA = "0xD0C2C1", Offset = "0xD0C2C1", VA = "0xD0C2C1")]
	public AnimationCurve DCFLGLKEDMO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020FC")]
	[Address(RVA = "0xD0C2DF", Offset = "0xD0C2DF", VA = "0xD0C2DF")]
	public void CPGOBHFKDPO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60020FD")]
	[Address(RVA = "0xD0C2EE", Offset = "0xD0C2EE", VA = "0xD0C2EE")]
	public bool PDCFEICJIAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60020FE")]
	[Address(RVA = "0xD0C2FA", Offset = "0xD0C2FA", VA = "0xD0C2FA")]
	public void IBPHHHFFLEH(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002101")]
	[Address(RVA = "0xD0C329", Offset = "0xD0C329", VA = "0xD0C329")]
	public void PEFHEGMIIGL(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002102")]
	[Address(RVA = "0xD0C338", Offset = "0xD0C338", VA = "0xD0C338")]
	public CGNCDIOFOAE.JFJCDFKGGKN PHEEBKOMPNP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002104")]
	[Address(RVA = "0xD0C349", Offset = "0xD0C349", VA = "0xD0C349")]
	public void DLDLMHOOBBJ(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002105")]
	[Address(RVA = "0xD0C355", Offset = "0xD0C355", VA = "0xD0C355")]
	public bool PCMDHMDABKK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002106")]
	[Address(RVA = "0xD0C361", Offset = "0xD0C361", VA = "0xD0C361")]
	public void PCFKDJFEJMH(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002107")]
	[Address(RVA = "0xD0C36D", Offset = "0xD0C36D", VA = "0xD0C36D")]
	public void HEOIIBAMKMM(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002108")]
	[Address(RVA = "0xD0C37D", Offset = "0xD0C37D", VA = "0xD0C37D")]
	public bool IONHMMJJNAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600210A")]
	[Address(RVA = "0xD0C394", Offset = "0xD0C394", VA = "0xD0C394")]
	public void PreviousScreen(bool EKKAPPEMMOO = true)
	{
	}

	[SpecialName]
	[Token(Token = "0x600210B")]
	[Address(RVA = "0xD0C3FB", Offset = "0xD0C3FB", VA = "0xD0C3FB")]
	public void BBJNCPOKHFA(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600210C")]
	[Address(RVA = "0xD0C407", Offset = "0xD0C407", VA = "0xD0C407")]
	public void HNKIPPNCKOP(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600210D")]
	[Address(RVA = "0xD0C417", Offset = "0xD0C417", VA = "0xD0C417")]
	public AnimationCurve FKAOLFLIBGG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600210F")]
	[Address(RVA = "0xD0C41F", Offset = "0xD0C41F", VA = "0xD0C41F")]
	public void FPNDDOKFPLF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002110")]
	[Address(RVA = "0xD0C42E", Offset = "0xD0C42E", VA = "0xD0C42E")]
	public void CJHBDKMADJG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002111")]
	[Address(RVA = "0xD0C43D", Offset = "0xD0C43D", VA = "0xD0C43D")]
	public bool AKFFOKHNIGC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002112")]
	[Address(RVA = "0xD0C449", Offset = "0xD0C449", VA = "0xD0C449")]
	public void BDDCBBHDFGA(bool EKKAPPEMMOO = true)
	{
		if (!EKKAPPEMMOO)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6002113")]
	[Address(RVA = "0xD0C4BC", Offset = "0xD0C4BC", VA = "0xD0C4BC")]
	public bool KBAEKGFECLN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002114")]
	[Address(RVA = "0xD0C4C8", Offset = "0xD0C4C8", VA = "0xD0C4C8")]
	public float LIEDEAJGBBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002116")]
	[Address(RVA = "0xD0C4E2", Offset = "0xD0C4E2", VA = "0xD0C4E2")]
	public void DDOCCALOPAK(MaterialScreen[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002117")]
	[Address(RVA = "0xD0C4EE", Offset = "0xD0C4EE", VA = "0xD0C4EE")]
	public bool OGIPMHKOHPB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002119")]
	[Address(RVA = "0xD0C4FF", Offset = "0xD0C4FF", VA = "0xD0C4FF")]
	public void Back()
	{
	}

	[SpecialName]
	[Token(Token = "0x600211A")]
	[Address(RVA = "0xD0C52D", Offset = "0xD0C52D", VA = "0xD0C52D")]
	public int PHDICCAHFAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600211B")]
	[Address(RVA = "0xD0C535", Offset = "0xD0C535", VA = "0xD0C535")]
	public float GLKMMGIPIHE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002120")]
	[Address(RVA = "0xD0C56F", Offset = "0xD0C56F", VA = "0xD0C56F")]
	public bool JBJJIOFOGME()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002122")]
	[Address(RVA = "0xD0C587", Offset = "0xD0C587", VA = "0xD0C587")]
	public void MFNJBIBCFLJ(AnimationCurve PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002123")]
	[Address(RVA = "0xD0C593", Offset = "0xD0C593", VA = "0xD0C593")]
	public AnimationCurve OAPFOEIGLJM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002124")]
	[Address(RVA = "0xD0C59E", Offset = "0xD0C59E", VA = "0xD0C59E")]
	public AnimationCurve PDBKJHLCFBL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002125")]
	[Address(RVA = "0xD0C5A6", Offset = "0xD0C5A6", VA = "0xD0C5A6")]
	public void DPGMAIDCKGI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002126")]
	[Address(RVA = "0xD0C5B2", Offset = "0xD0C5B2", VA = "0xD0C5B2")]
	public KECBCAPIEEC DIDFOJCCPBM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002127")]
	[Address(RVA = "0xD0C5BA", Offset = "0xD0C5BA", VA = "0xD0C5BA")]
	public CGNCDIOFOAE.JFJCDFKGGKN DMDCIHPOFBF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002129")]
	[Address(RVA = "0xD0C5CE", Offset = "0xD0C5CE", VA = "0xD0C5CE")]
	public void OnScreenEndTransition(int LMADIAPPOEE)
	{
		//IL_000c: Expected Obj, but got I4
		//IL_0018: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
		}
	}

	[SpecialName]
	[Token(Token = "0x600212A")]
	[Address(RVA = "0xD0C729", Offset = "0xD0C729", VA = "0xD0C729")]
	public bool DBKPJHDEGBP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600212B")]
	[Address(RVA = "0xD0C732", Offset = "0xD0C732", VA = "0xD0C732")]
	public AnimationCurve HIGINKAFHLA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600212D")]
	[Address(RVA = "0xD0C745", Offset = "0xD0C745", VA = "0xD0C745")]
	public BGPOAAELKBF OGAPBCIEKKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600212F")]
	[Address(RVA = "0xD0C764", Offset = "0xD0C764", VA = "0xD0C764")]
	public float NHIKKBNAAHP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002132")]
	[Address(RVA = "0xD0C784", Offset = "0xD0C784", VA = "0xD0C784")]
	public void KMDBHJICEKI(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002135")]
	[Address(RVA = "0xD0C7AA", Offset = "0xD0C7AA", VA = "0xD0C7AA")]
	public bool ACDMDAHKOGN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002137")]
	[Address(RVA = "0xD0C7BF", Offset = "0xD0C7BF", VA = "0xD0C7BF")]
	public CGNCDIOFOAE.JFJCDFKGGKN HDGMDEFIFNK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002138")]
	[Address(RVA = "0xD0C7CA", Offset = "0xD0C7CA", VA = "0xD0C7CA")]
	public float HFAJKAGGEJD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600213C")]
	[Address(RVA = "0xD0C7F9", Offset = "0xD0C7F9", VA = "0xD0C7F9")]
	public KECBCAPIEEC AEPHNDMHLGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600213D")]
	[Address(RVA = "0xD0C804", Offset = "0xD0C804", VA = "0xD0C804")]
	public OnScreenTransitionUnityEvent OELAEGEJNLF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600213E")]
	[Address(RVA = "0xD0C80F", Offset = "0xD0C80F", VA = "0xD0C80F")]
	public void ONPBLFLIDGE(int LMADIAPPOEE, FKNEKMCOLPM LKDDMKOCBGL)
	{
		if (LMADIAPPOEE == 0)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num = 0;
		if (LMADIAPPOEE == 0)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num2 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num3 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		int num4 = 0;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		int num5 = 0;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		int num6 = 0;
		if ((object)rectTransform == null)
		{
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		if ((object)rectTransform2 == null)
		{
		}
		int num7 = 0;
		if ((object)rectTransform2 == null)
		{
		}
		if ((object)rectTransform2 == null)
		{
		}
		int num8 = 0;
		if ((object)rectTransform2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6002140")]
	[Address(RVA = "0xD0CBF8", Offset = "0xD0CBF8", VA = "0xD0CBF8")]
	public CGNCDIOFOAE.JFJCDFKGGKN CPJCKLODGMI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002141")]
	[Address(RVA = "0xD0CC03", Offset = "0xD0CC03", VA = "0xD0CC03")]
	public bool AGHIONBFCPM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002142")]
	[Address(RVA = "0xD0CC0F", Offset = "0xD0CC0F", VA = "0xD0CC0F")]
	public void KNJOBGCCGEM(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6002143")]
	[Address(RVA = "0xD0CC1E", Offset = "0xD0CC1E", VA = "0xD0CC1E")]
	public void EIOAJEAFJPE(FKNEKMCOLPM LKDDMKOCBGL)
	{
	}

	[Token(Token = "0x6002144")]
	[Address(RVA = "0xD0D1CE", Offset = "0xD0D1CE", VA = "0xD0D1CE")]
	public void FEBBCJHMMNA(FKNEKMCOLPM LKDDMKOCBGL)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002146")]
	[Address(RVA = "0xD0D209", Offset = "0xD0D209", VA = "0xD0D209")]
	public AnimationCurve GACJCGCFLHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002147")]
	[Address(RVA = "0xD0D211", Offset = "0xD0D211", VA = "0xD0D211")]
	public void HPFGNHDFABG(int LMADIAPPOEE)
	{
		//IL_000c: Expected Obj, but got I4
		//IL_0018: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
		}
	}

	[SpecialName]
	[Token(Token = "0x6002148")]
	[Address(RVA = "0xD0D35D", Offset = "0xD0D35D", VA = "0xD0D35D")]
	public CGNCDIOFOAE.JFJCDFKGGKN CDGJMFADDAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002149")]
	[Address(RVA = "0xD0D365", Offset = "0xD0D365", VA = "0xD0D365")]
	public void CAMIBPFLHIJ(OnScreenTransitionUnityEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600214C")]
	[Address(RVA = "0xD0D387", Offset = "0xD0D387", VA = "0xD0D387")]
	public void HIIOKNDCEAD(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6002150")]
	[Address(RVA = "0xD0B910", Offset = "0xD0B910", VA = "0xD0B910")]
	public void Transition(string AENECOJLMAM, FKNEKMCOLPM LKDDMKOCBGL)
	{
		//IL_000f: Expected Obj, but got I4
		int num;
		string text = default;
		do
		{
			num = 0;
			int num2 = 0;
			num2++;
		}
		while (!((string)num == text));
	}

	[Token(Token = "0x6002156")]
	[Address(RVA = "0xD0D3EF", Offset = "0xD0D3EF", VA = "0xD0D3EF")]
	public void Back(FKNEKMCOLPM LKDDMKOCBGL)
	{
	}

	[Token(Token = "0x6002157")]
	[Address(RVA = "0xD0D41B", Offset = "0xD0D41B", VA = "0xD0D41B")]
	public void PDAGMJBIKJN(FKNEKMCOLPM LKDDMKOCBGL)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002159")]
	[Address(RVA = "0xD0D456", Offset = "0xD0D456", VA = "0xD0D456")]
	public int BBDCGJDLLAB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600215A")]
	[Address(RVA = "0xD0D45E", Offset = "0xD0D45E", VA = "0xD0D45E")]
	public ScreenView()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x600215F")]
	[Address(RVA = "0xD0D538", Offset = "0xD0D538", VA = "0xD0D538")]
	public KECBCAPIEEC OBBAGJLPBPF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002160")]
	[Address(RVA = "0xD0D543", Offset = "0xD0D543", VA = "0xD0D543")]
	public void LDMPEMOEHAM(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002166")]
	[Address(RVA = "0xD0D57B", Offset = "0xD0D57B", VA = "0xD0D57B")]
	public void OFGBOLIAADG(OnScreenTransitionUnityEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002167")]
	[Address(RVA = "0xD0D58A", Offset = "0xD0D58A", VA = "0xD0D58A")]
	public bool NEMBPJPPPEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002168")]
	[Address(RVA = "0xD0CC4A", Offset = "0xD0CC4A", VA = "0xD0CC4A")]
	public void Transition(int LMADIAPPOEE, FKNEKMCOLPM LKDDMKOCBGL)
	{
		if (LMADIAPPOEE == 0)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num = 0;
		if (LMADIAPPOEE == 0)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num2 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num3 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num4 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num5 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num6 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		if ((object)rectTransform2 == null)
		{
		}
		int num7 = 0;
		if ((object)rectTransform2 == null)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		int num8 = 0;
		if (LKDDMKOCBGL == FKNEKMCOLPM.In)
		{
		}
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		if ((object)rectTransform3 == null)
		{
		}
		int num9 = 0;
		if ((object)rectTransform3 == null)
		{
		}
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		if ((object)rectTransform4 == null)
		{
		}
		int num10 = 0;
		if ((object)rectTransform4 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		if ((object)gameObject == null)
		{
		}
		int num11 = 0;
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600216A")]
	[Address(RVA = "0xD0D5A3", Offset = "0xD0D5A3", VA = "0xD0D5A3")]
	public KECBCAPIEEC CPDAMCAJGIL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600216D")]
	[Address(RVA = "0xD0D5BE", Offset = "0xD0D5BE", VA = "0xD0D5BE")]
	public void OAEJBPCGCKP(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002170")]
	[Address(RVA = "0xD0D5E2", Offset = "0xD0D5E2", VA = "0xD0D5E2")]
	public float BCBHMPFFBIJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002173")]
	[Address(RVA = "0xD0D5FE", Offset = "0xD0D5FE", VA = "0xD0D5FE")]
	public void POOJLKHAEOD(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002174")]
	[Address(RVA = "0xD0D611", Offset = "0xD0D611", VA = "0xD0D611")]
	public AnimationCurve KPEEOMGMKOP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002175")]
	[Address(RVA = "0xD0D61C", Offset = "0xD0D61C", VA = "0xD0D61C")]
	public OnScreenTransitionUnityEvent EBLAEEBNACK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002179")]
	[Address(RVA = "0xD0D649", Offset = "0xD0D649", VA = "0xD0D649")]
	public void KPDPNGNLJIF(AnimationCurve PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600217A")]
	[Address(RVA = "0xD0CBE4", Offset = "0xD0CBE4", VA = "0xD0CBE4")]
	public MaterialScreen[] IACMMJNMCEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600217B")]
	[Address(RVA = "0xD0C186", Offset = "0xD0C186", VA = "0xD0C186")]
	public MaterialScreen[] PHEFFJDOLIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600217C")]
	[Address(RVA = "0xD0D655", Offset = "0xD0D655", VA = "0xD0D655")]
	public float PABMJFCKLHH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600217D")]
	[Address(RVA = "0xD0D660", Offset = "0xD0D660", VA = "0xD0D660")]
	public void CIFFBCNAOGJ(KECBCAPIEEC PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002183")]
	[Address(RVA = "0xD0D6B2", Offset = "0xD0D6B2", VA = "0xD0D6B2")]
	public void EFHFJOIKLAC(AnimationCurve PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002185")]
	[Address(RVA = "0xD0D6CD", Offset = "0xD0D6CD", VA = "0xD0D6CD")]
	public void BFHJKCFJGNG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002188")]
	[Address(RVA = "0xD0D6ED", Offset = "0xD0D6ED", VA = "0xD0D6ED")]
	public bool CMIDJIPOIIE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600218A")]
	[Address(RVA = "0xD0D706", Offset = "0xD0D706", VA = "0xD0D706")]
	public float JDPILEEFDLG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600218B")]
	[Address(RVA = "0xD0D70E", Offset = "0xD0D70E", VA = "0xD0D70E")]
	public void LMFAKIAIABA(MaterialScreen[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600218C")]
	[Address(RVA = "0xD0D71A", Offset = "0xD0D71A", VA = "0xD0D71A")]
	public FKNEKMCOLPM CHOEFPLCMIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600218D")]
	[Address(RVA = "0xD0D725", Offset = "0xD0D725", VA = "0xD0D725")]
	public void PCPMGILPPDF(OnScreenTransitionUnityEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002190")]
	[Address(RVA = "0xD0D74B", Offset = "0xD0D74B", VA = "0xD0D74B")]
	public void NPIEBEGCCHO(OnScreenTransitionUnityEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6002191")]
	[Address(RVA = "0xD0BB1A", Offset = "0xD0BB1A", VA = "0xD0BB1A")]
	public void Transition(int LMADIAPPOEE)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002192")]
	[Address(RVA = "0xD0D75A", Offset = "0xD0D75A", VA = "0xD0D75A")]
	public CGNCDIOFOAE.JFJCDFKGGKN BCFBPPMFKNB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002193")]
	[Address(RVA = "0xD0D762", Offset = "0xD0D762", VA = "0xD0D762")]
	public void LPAPBGJKLGL(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002194")]
	[Address(RVA = "0xD0D772", Offset = "0xD0D772", VA = "0xD0D772")]
	public OnScreenTransitionUnityEvent GDDHPBKKMCF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002195")]
	[Address(RVA = "0xD0D77D", Offset = "0xD0D77D", VA = "0xD0D77D")]
	public void CFHPBGALPDN(CGNCDIOFOAE.JFJCDFKGGKN PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002197")]
	[Address(RVA = "0xD0D7A0", Offset = "0xD0D7A0", VA = "0xD0D7A0")]
	public Vector2 PFIKGDEFMJL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002198")]
	[Address(RVA = "0xD0D7B7", Offset = "0xD0D7B7", VA = "0xD0D7B7")]
	public bool JFEPLLACHLE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600219A")]
	[Address(RVA = "0xD0D7C8", Offset = "0xD0D7C8", VA = "0xD0D7C8")]
	public void KGALCHJGMEP(FKNEKMCOLPM LKDDMKOCBGL)
	{
	}

	[SpecialName]
	[Token(Token = "0x600219B")]
	[Address(RVA = "0xD0D7F4", Offset = "0xD0D7F4", VA = "0xD0D7F4")]
	public bool LOFLJGLBFDC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600219D")]
	[Address(RVA = "0xD0D808", Offset = "0xD0D808", VA = "0xD0D808", Slot = "18")]
	protected virtual void AENNPJDMOJG()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			uint num2 = num2 + 1;
			if ((object)this == null)
			{
			}
			if ((nint)m_MaterialScreens <= (int)num2)
			{
				int num3 = 0;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			if ((nint)m_MaterialScreens <= (int)num2)
			{
				int num4 = 0;
			}
			if ((object)this == null)
			{
			}
			int num5 = 0;
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			if ((object)this == null)
			{
			}
			if ((nint)m_MaterialScreens <= (int)num2)
			{
				int num6 = 0;
			}
			while ((object)this != null)
			{
			}
			if ((object)this == null)
			{
			}
			if ((nint)m_MaterialScreens <= (int)num2)
			{
				int num7 = 0;
			}
			if ((object)this == null)
			{
			}
			GameObject gameObject2 = default;
			if ((object)gameObject2 == null)
			{
			}
			int num8 = 0;
			if ((object)this == null)
			{
			}
			if ((nint)m_MaterialScreens <= (int)num2)
			{
				int num9 = 0;
			}
			if ((object)this == null)
			{
			}
			RectTransform rectTransform = default;
			if ((object)rectTransform != null)
			{
			}
		}
	}
}
