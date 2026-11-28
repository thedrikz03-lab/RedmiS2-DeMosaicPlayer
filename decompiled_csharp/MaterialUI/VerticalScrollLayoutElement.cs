using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000A2")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class VerticalScrollLayoutElement : MonoBehaviour, ILayoutElement
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40003C2")]
	[SerializeField]
	private float m_MaxHeight;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003C3")]
	[SerializeField]
	private RectTransform m_ContentRectTransform;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003C4")]
	[SerializeField]
	private ScrollRect m_ScrollRect;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003C5")]
	private RectTransform ALHKNDCEKEB;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40003C6")]
	[SerializeField]
	private Image m_ScrollHandleImage;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003C7")]
	[SerializeField]
	private ScrollRect.MovementType m_MovementTypeWhenScrollable;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40003C8")]
	[SerializeField]
	private Image[] m_ShowWhenScrollable;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003C9")]
	private bool GKINDFOLEKK;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40003CA")]
	private float IHBGFHMPAHE;

	[Token(Token = "0x170000ED")]
	public float MMFBAMFLOOK
	{
		[Token(Token = "0x6000E45")]
		[Address(RVA = "0xDCF161", Offset = "0xDCF161", VA = "0xDCF161")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E80")]
		[Address(RVA = "0xDCF502", Offset = "0xDCF502", VA = "0xDCF502")]
		set
		{
		}
	}

	[Token(Token = "0x170000EE")]
	public RectTransform LMKBHOKODCP
	{
		[Token(Token = "0x6000E94")]
		[Address(RVA = "0xDCED5F", Offset = "0xDCED5F", VA = "0xDCED5F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E32")]
		[Address(RVA = "0xDCE177", Offset = "0xDCE177", VA = "0xDCE177")]
		set
		{
		}
	}

	[Token(Token = "0x170000EF")]
	public ScrollRect EENHIIDMEFI
	{
		[Token(Token = "0x6000E6F")]
		[Address(RVA = "0xDCF3CD", Offset = "0xDCF3CD", VA = "0xDCF3CD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E5C")]
		[Address(RVA = "0xDCF2C9", Offset = "0xDCF2C9", VA = "0xDCF2C9")]
		set
		{
		}
	}

	[Token(Token = "0x170000F0")]
	public RectTransform HFKHBICGHBO
	{
		[Token(Token = "0x6000E71")]
		[Address(RVA = "0xDCF3DE", Offset = "0xDCF3DE", VA = "0xDCF3DE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E9B")]
		[Address(RVA = "0xDCF763", Offset = "0xDCF763", VA = "0xDCF763")]
		set
		{
		}
	}

	[Token(Token = "0x170000F1")]
	public Image KHAFIIEABBK
	{
		[Token(Token = "0x6000E81")]
		[Address(RVA = "0xDCF52E", Offset = "0xDCF52E", VA = "0xDCF52E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E91")]
		[Address(RVA = "0xDCF677", Offset = "0xDCF677", VA = "0xDCF677")]
		set
		{
		}
	}

	[Token(Token = "0x170000F2")]
	public ScrollRect.MovementType NPNPLNAHBBK
	{
		[Token(Token = "0x6000E58")]
		[Address(RVA = "0xDCF26F", Offset = "0xDCF26F", VA = "0xDCF26F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E3C")]
		[Address(RVA = "0xDCE967", Offset = "0xDCE967", VA = "0xDCE967")]
		set
		{
		}
	}

	[Token(Token = "0x170000F3")]
	public bool MINDFDDBLJN
	{
		[Token(Token = "0x6000E3F")]
		[Address(RVA = "0xDCED77", Offset = "0xDCED77", VA = "0xDCED77")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000F4")]
	public float OIBANHBLLBM
	{
		[Token(Token = "0x6000E2E")]
		[Address(RVA = "0xDCE15D", Offset = "0xDCE15D", VA = "0xDCE15D", Slot = "6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000F5")]
	public float KBNMBCAFGDO
	{
		[Token(Token = "0x6000E79")]
		[Address(RVA = "0xDCF48D", Offset = "0xDCF48D", VA = "0xDCF48D", Slot = "7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000F6")]
	public float EEKLFALBKOG
	{
		[Token(Token = "0x6000E31")]
		[Address(RVA = "0xDCE172", Offset = "0xDCE172", VA = "0xDCE172", Slot = "8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000F7")]
	public float KPMCBLPJCAG
	{
		[Token(Token = "0x6000E34")]
		[Address(RVA = "0xDCE8EE", Offset = "0xDCE8EE", VA = "0xDCE8EE", Slot = "9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000F8")]
	public float IBGMCGPECGG
	{
		[Token(Token = "0x6000E54")]
		[Address(RVA = "0xDCF25F", Offset = "0xDCF25F", VA = "0xDCF25F", Slot = "10")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000F9")]
	public float KEJHBKBIAND
	{
		[Token(Token = "0x6000E86")]
		[Address(RVA = "0xDCF5BA", Offset = "0xDCF5BA", VA = "0xDCF5BA", Slot = "11")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000FA")]
	public int IPFDMLHBOBE
	{
		[Token(Token = "0x6000E38")]
		[Address(RVA = "0xDCE92C", Offset = "0xDCE92C", VA = "0xDCE92C", Slot = "12")]
		get
		{
			return 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000E2F")]
	[Address(RVA = "0xDCE162", Offset = "0xDCE162", VA = "0xDCE162", Slot = "13")]
	public float BBLDHEMOMCO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E30")]
	[Address(RVA = "0xDCE16A", Offset = "0xDCE16A", VA = "0xDCE16A")]
	public float KDKKOMJGGIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E33")]
	[Address(RVA = "0xDCE537", Offset = "0xDCE537", VA = "0xDCE537")]
	public void ECFODNGJNNM(ScrollRect PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000E35")]
	[Address(RVA = "0xDCE8F6", Offset = "0xDCE8F6", VA = "0xDCE8F6")]
	public VerticalScrollLayoutElement()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E36")]
	[Address(RVA = "0xDCE91C", Offset = "0xDCE91C", VA = "0xDCE91C")]
	public ScrollRect OAMJHKHEHAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E37")]
	[Address(RVA = "0xDCE924", Offset = "0xDCE924", VA = "0xDCE924")]
	public ScrollRect CALJHCAOLKE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E39")]
	[Address(RVA = "0xDCE92F", Offset = "0xDCE92F", VA = "0xDCE92F")]
	public void DBPDBOOIDOB(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E3A")]
	[Address(RVA = "0xDCE957", Offset = "0xDCE957", VA = "0xDCE957")]
	public Image DAGEOKCOOFH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E3B")]
	[Address(RVA = "0xDCE95F", Offset = "0xDCE95F", VA = "0xDCE95F")]
	public RectTransform NALMFOHHNKG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E3D")]
	[Address(RVA = "0xDCE98F", Offset = "0xDCE98F", VA = "0xDCE98F", Slot = "14")]
	public void FDOANHDBHHA()
	{
	}

	[Token(Token = "0x6000E3E")]
	[Address(RVA = "0xDCE55F", Offset = "0xDCE55F", VA = "0xDCE55F")]
	private void PAIGLADKLDO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E40")]
	[Address(RVA = "0xDCED80", Offset = "0xDCED80", VA = "0xDCED80")]
	public float CHEOBEGJNGM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E41")]
	[Address(RVA = "0xDCED88", Offset = "0xDCED88", VA = "0xDCED88")]
	public void KOBAPAMBPKN(ScrollRect.MovementType PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E42")]
	[Address(RVA = "0xDCF129", Offset = "0xDCF129", VA = "0xDCF129", Slot = "15")]
	public float KGBLLPBDCFO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E43")]
	[Address(RVA = "0xDCF131", Offset = "0xDCF131", VA = "0xDCF131")]
	public void BGCOPHHCMBI(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E44")]
	[Address(RVA = "0xDCF159", Offset = "0xDCF159", VA = "0xDCF159")]
	public ScrollRect FJBNPJHCGNG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E46")]
	[Address(RVA = "0xDCF169", Offset = "0xDCF169", VA = "0xDCF169", Slot = "16")]
	public float NMDNMKAPMOL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E47")]
	[Address(RVA = "0xDCF17C", Offset = "0xDCF17C", VA = "0xDCF17C")]
	public Image PCNCHOJHJDL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E48")]
	[Address(RVA = "0xDCF184", Offset = "0xDCF184", VA = "0xDCF184", Slot = "17")]
	public float BBMGDAJKKBJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E49")]
	[Address(RVA = "0xDCF197", Offset = "0xDCF197", VA = "0xDCF197", Slot = "18")]
	public float BKLAPGOIGFN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E4A")]
	[Address(RVA = "0xDCF1AA", Offset = "0xDCF1AA", VA = "0xDCF1AA", Slot = "19")]
	public float OGJNCGBKCDK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E4B")]
	[Address(RVA = "0xDCF1B2", Offset = "0xDCF1B2", VA = "0xDCF1B2", Slot = "20")]
	public float CIOHEIFEFMI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E4C")]
	[Address(RVA = "0xDCF1BA", Offset = "0xDCF1BA", VA = "0xDCF1BA", Slot = "21")]
	public void HGFOGBPJIIL()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E4D")]
	[Address(RVA = "0xDCF1BB", Offset = "0xDCF1BB", VA = "0xDCF1BB")]
	public RectTransform KOHPAAMBNND()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E4E")]
	[Address(RVA = "0xDCF1C3", Offset = "0xDCF1C3", VA = "0xDCF1C3", Slot = "22")]
	public float GDPFLHFBAML()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E4F")]
	[Address(RVA = "0xDCF1D6", Offset = "0xDCF1D6", VA = "0xDCF1D6")]
	public ScrollRect.MovementType MPBKINHLLDN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E50")]
	[Address(RVA = "0xDCF1DE", Offset = "0xDCF1DE", VA = "0xDCF1DE")]
	public void DGLFCOBHJGG(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E51")]
	[Address(RVA = "0xDCF206", Offset = "0xDCF206", VA = "0xDCF206")]
	public void HFMNJLNHMOK(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E52")]
	[Address(RVA = "0xDCF22E", Offset = "0xDCF22E", VA = "0xDCF22E")]
	public void FIMCDOEIEOP(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E53")]
	[Address(RVA = "0xDCF256", Offset = "0xDCF256", VA = "0xDCF256")]
	public bool EMHHAFIHPJA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E55")]
	[Address(RVA = "0xDCF267", Offset = "0xDCF267", VA = "0xDCF267")]
	public RectTransform ICBMFOMJFGP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E56")]
	[Address(RVA = "0xDCE19F", Offset = "0xDCE19F", VA = "0xDCE19F")]
	private void BNAICOBHJDP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E57")]
	[Address(RVA = "0xDCF277", Offset = "0xDCF277", VA = "0xDCF277", Slot = "5")]
	public void CalculateLayoutInputVertical()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E59")]
	[Address(RVA = "0xDCF298", Offset = "0xDCF298", VA = "0xDCF298")]
	public void HIMBGGPJBMD(ScrollRect PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000E5A")]
	[Address(RVA = "0xDCF2C0", Offset = "0xDCF2C0", VA = "0xDCF2C0", Slot = "23")]
	public void MJCHOHIBDBK()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E5B")]
	[Address(RVA = "0xDCF2C1", Offset = "0xDCF2C1", VA = "0xDCF2C1")]
	public RectTransform BLDIKDCEMNM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E5D")]
	[Address(RVA = "0xDCED57", Offset = "0xDCED57", VA = "0xDCED57")]
	public RectTransform AOMKHHNJGKO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E5E")]
	[Address(RVA = "0xDCF2F1", Offset = "0xDCF2F1", VA = "0xDCF2F1")]
	public ScrollRect PFDGFEIEHNA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E5F")]
	[Address(RVA = "0xDCF2F9", Offset = "0xDCF2F9", VA = "0xDCF2F9")]
	public void CIJEMFJABLA(Image PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E60")]
	[Address(RVA = "0xDCF321", Offset = "0xDCF321", VA = "0xDCF321")]
	public RectTransform OHGMAPNOHEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E61")]
	[Address(RVA = "0xDCF329", Offset = "0xDCF329", VA = "0xDCF329")]
	public Image PFEDCFLNKIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E62")]
	[Address(RVA = "0xDCED6F", Offset = "0xDCED6F", VA = "0xDCED6F")]
	public ScrollRect.MovementType OBIEIIDANCJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E63")]
	[Address(RVA = "0xDCF331", Offset = "0xDCF331", VA = "0xDCF331")]
	public RectTransform HJLLNHOFBBB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E64")]
	[Address(RVA = "0xDCF339", Offset = "0xDCF339", VA = "0xDCF339", Slot = "24")]
	public float OMBPJPIHIKM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E65")]
	[Address(RVA = "0xDCF341", Offset = "0xDCF341", VA = "0xDCF341", Slot = "25")]
	public float JLJAIEPOFLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E66")]
	[Address(RVA = "0xDCF349", Offset = "0xDCF349", VA = "0xDCF349", Slot = "26")]
	public void FBPGPIGCFLA()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E67")]
	[Address(RVA = "0xDCF36A", Offset = "0xDCF36A", VA = "0xDCF36A")]
	public Image OBLEODKKHNG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E68")]
	[Address(RVA = "0xDCF372", Offset = "0xDCF372", VA = "0xDCF372")]
	public float KKLACKFIPFO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E69")]
	[Address(RVA = "0xDCF37A", Offset = "0xDCF37A", VA = "0xDCF37A", Slot = "27")]
	public float HPEPIDEHBKM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E6A")]
	[Address(RVA = "0xDCEDB0", Offset = "0xDCEDB0", VA = "0xDCEDB0")]
	private void NNJMGIGPADN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E6B")]
	[Address(RVA = "0xDCF382", Offset = "0xDCF382", VA = "0xDCF382", Slot = "28")]
	public float FFGCEPILJEP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E6C")]
	[Address(RVA = "0xDCF38A", Offset = "0xDCF38A", VA = "0xDCF38A", Slot = "29")]
	public float JKAMDJCLKEP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E6D")]
	[Address(RVA = "0xDCF392", Offset = "0xDCF392", VA = "0xDCF392", Slot = "30")]
	public float BFPDGGAHIOD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E6E")]
	[Address(RVA = "0xDCF3A5", Offset = "0xDCF3A5", VA = "0xDCF3A5")]
	public void PKLACNBPIBP(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E70")]
	[Address(RVA = "0xDCF3D5", Offset = "0xDCF3D5", VA = "0xDCF3D5")]
	public bool CBKDAOMLAIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E72")]
	[Address(RVA = "0xDCF3E6", Offset = "0xDCF3E6", VA = "0xDCF3E6")]
	public RectTransform DPIEIHBLKFN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E73")]
	[Address(RVA = "0xDCF3EE", Offset = "0xDCF3EE", VA = "0xDCF3EE", Slot = "31")]
	public float PBIAJMMEKJE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E74")]
	[Address(RVA = "0xDCF3F6", Offset = "0xDCF3F6", VA = "0xDCF3F6", Slot = "32")]
	public float LDIOFIBKABL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E75")]
	[Address(RVA = "0xDCF409", Offset = "0xDCF409", VA = "0xDCF409")]
	public void KHIAJIMMBAD(ScrollRect.MovementType PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E76")]
	[Address(RVA = "0xDCF431", Offset = "0xDCF431", VA = "0xDCF431")]
	public float POMCDOAANCA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E77")]
	[Address(RVA = "0xDCF439", Offset = "0xDCF439", VA = "0xDCF439")]
	public void CMKAAOHFANE(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E78")]
	[Address(RVA = "0xDCF465", Offset = "0xDCF465", VA = "0xDCF465")]
	public void FCPDGKJCFJD(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E7A")]
	[Address(RVA = "0xDCF492", Offset = "0xDCF492", VA = "0xDCF492", Slot = "33")]
	public float MCNMJPGIGBA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E7B")]
	[Address(RVA = "0xDCF49A", Offset = "0xDCF49A", VA = "0xDCF49A")]
	public RectTransform DGPGKPOHOGJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E7C")]
	[Address(RVA = "0xDCF4A2", Offset = "0xDCF4A2", VA = "0xDCF4A2", Slot = "34")]
	public float HGDGJDIHDDK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E7D")]
	[Address(RVA = "0xDCF4AA", Offset = "0xDCF4AA", VA = "0xDCF4AA")]
	public RectTransform FNJPGOJGNIL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E7E")]
	[Address(RVA = "0xDCF4B2", Offset = "0xDCF4B2", VA = "0xDCF4B2")]
	public void PNMGKEANAHL(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E7F")]
	[Address(RVA = "0xDCF4DA", Offset = "0xDCF4DA", VA = "0xDCF4DA")]
	public void IHDOPHODBBO(ScrollRect.MovementType PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E82")]
	[Address(RVA = "0xDCF536", Offset = "0xDCF536", VA = "0xDCF536", Slot = "35")]
	public float CLJHMEKIKOO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E83")]
	[Address(RVA = "0xDCF549", Offset = "0xDCF549", VA = "0xDCF549", Slot = "36")]
	public void NFCHFPBEJMO()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E84")]
	[Address(RVA = "0xDCF56A", Offset = "0xDCF56A", VA = "0xDCF56A")]
	public void LCPMDGKNAAI(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E85")]
	[Address(RVA = "0xDCF592", Offset = "0xDCF592", VA = "0xDCF592")]
	public void CGNFOPEEJMI(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E87")]
	[Address(RVA = "0xDCF5C2", Offset = "0xDCF5C2", VA = "0xDCF5C2", Slot = "37")]
	public float AOMDLICDJDO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E88")]
	[Address(RVA = "0xDCF5CA", Offset = "0xDCF5CA", VA = "0xDCF5CA", Slot = "38")]
	public float BDBGJDDDEFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E89")]
	[Address(RVA = "0xDCF5D2", Offset = "0xDCF5D2", VA = "0xDCF5D2")]
	public ScrollRect GFIHAGNDJKE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E8A")]
	[Address(RVA = "0xDCF5DA", Offset = "0xDCF5DA", VA = "0xDCF5DA", Slot = "39")]
	public void EPILDEBEIJA()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E8B")]
	[Address(RVA = "0xDCF5FB", Offset = "0xDCF5FB", VA = "0xDCF5FB")]
	public void JEPLAIIGGEI(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E8C")]
	[Address(RVA = "0xDCF623", Offset = "0xDCF623", VA = "0xDCF623", Slot = "40")]
	public float HHGDKHOOJCJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E8D")]
	[Address(RVA = "0xDCF636", Offset = "0xDCF636", VA = "0xDCF636")]
	public Image DHAFIPKFGCH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E8E")]
	[Address(RVA = "0xDCF63E", Offset = "0xDCF63E", VA = "0xDCF63E")]
	public ScrollRect.MovementType BMLIDCDPIDI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E8F")]
	[Address(RVA = "0xDCF646", Offset = "0xDCF646", VA = "0xDCF646")]
	public bool IIALCOGMHEP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E90")]
	[Address(RVA = "0xDCF64F", Offset = "0xDCF64F", VA = "0xDCF64F")]
	public void OEHNKLIBNNA(ScrollRect.MovementType PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E92")]
	[Address(RVA = "0xDCF69F", Offset = "0xDCF69F", VA = "0xDCF69F", Slot = "41")]
	public float CDEJCDOJOGG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E93")]
	[Address(RVA = "0xDCF6B2", Offset = "0xDCF6B2", VA = "0xDCF6B2", Slot = "42")]
	public float AFKJGELDOKL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E95")]
	[Address(RVA = "0xDCF6BA", Offset = "0xDCF6BA", VA = "0xDCF6BA")]
	public void ANKCECDFFLG(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E96")]
	[Address(RVA = "0xDCF6E2", Offset = "0xDCF6E2", VA = "0xDCF6E2")]
	public float NMPFIJMLLCL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E97")]
	[Address(RVA = "0xDCF6EA", Offset = "0xDCF6EA", VA = "0xDCF6EA")]
	public void IIEBJCCPKDD(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E98")]
	[Address(RVA = "0xDCF712", Offset = "0xDCF712", VA = "0xDCF712")]
	public void LIHNDFAFPBB(RectTransform PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000E99")]
	[Address(RVA = "0xDCF73A", Offset = "0xDCF73A", VA = "0xDCF73A", Slot = "43")]
	public void CFHADFKOEPF()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E9A")]
	[Address(RVA = "0xDCF75B", Offset = "0xDCF75B", VA = "0xDCF75B", Slot = "44")]
	public float GMHHABBLJIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E9C")]
	[Address(RVA = "0xDCF78B", Offset = "0xDCF78B", VA = "0xDCF78B")]
	public bool ECBGKLDIGPO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0xDCF794", Offset = "0xDCF794", VA = "0xDCF794")]
	public void FOGEFJCMMMB(Image PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000E9E")]
	[Address(RVA = "0xDCF7BC", Offset = "0xDCF7BC", VA = "0xDCF7BC")]
	public RectTransform CEEDMLOGDIC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E9F")]
	[Address(RVA = "0xDCF7C4", Offset = "0xDCF7C4", VA = "0xDCF7C4")]
	public ScrollRect.MovementType DOJHHIEOFFL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EA0")]
	[Address(RVA = "0xDCF7CC", Offset = "0xDCF7CC", VA = "0xDCF7CC")]
	public void KCHHBHBPMGI(ScrollRect.MovementType PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EA1")]
	[Address(RVA = "0xDCF7F4", Offset = "0xDCF7F4", VA = "0xDCF7F4")]
	public ScrollRect.MovementType KFNAEIKPCPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EA2")]
	[Address(RVA = "0xDCF7FC", Offset = "0xDCF7FC", VA = "0xDCF7FC", Slot = "45")]
	public float IJLKGADEMPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EA3")]
	[Address(RVA = "0xDCF804", Offset = "0xDCF804", VA = "0xDCF804")]
	public void MJOJMPNJFMG(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EA4")]
	[Address(RVA = "0xDCF82C", Offset = "0xDCF82C", VA = "0xDCF82C")]
	public void GMENEFACFCP(ScrollRect PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000EA5")]
	[Address(RVA = "0xDCF854", Offset = "0xDCF854", VA = "0xDCF854", Slot = "4")]
	public void CalculateLayoutInputHorizontal()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EA6")]
	[Address(RVA = "0xDCF855", Offset = "0xDCF855", VA = "0xDCF855", Slot = "46")]
	public float NMHHELHPJIH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EA7")]
	[Address(RVA = "0xDCF85D", Offset = "0xDCF85D", VA = "0xDCF85D")]
	public void NKGPOFGDKGM(ScrollRect PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EA8")]
	[Address(RVA = "0xDCF885", Offset = "0xDCF885", VA = "0xDCF885", Slot = "47")]
	public float CDFMHDDDKIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EA9")]
	[Address(RVA = "0xDCF88D", Offset = "0xDCF88D", VA = "0xDCF88D")]
	public Image DGGAHHKAGIJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EAA")]
	[Address(RVA = "0xDCED67", Offset = "0xDCED67", VA = "0xDCED67")]
	public float KPJBOIFNPGC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EAB")]
	[Address(RVA = "0xDCF895", Offset = "0xDCF895", VA = "0xDCF895")]
	public ScrollRect.MovementType FCLHLHNCCEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EAC")]
	[Address(RVA = "0xDCF89D", Offset = "0xDCF89D", VA = "0xDCF89D")]
	public void JBNEMJLDILE(ScrollRect.MovementType PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000EAD")]
	[Address(RVA = "0xDCE9B0", Offset = "0xDCE9B0", VA = "0xDCE9B0")]
	private void CBMEGNLGLIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EAE")]
	[Address(RVA = "0xDCF8C5", Offset = "0xDCF8C5", VA = "0xDCF8C5")]
	public ScrollRect LLEBODEHBIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EAF")]
	[Address(RVA = "0xDCF8CD", Offset = "0xDCF8CD", VA = "0xDCF8CD", Slot = "48")]
	public float EGGJPFDPGAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EB0")]
	[Address(RVA = "0xDCF8E0", Offset = "0xDCF8E0", VA = "0xDCF8E0", Slot = "49")]
	public float BBIPOAHIPIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
