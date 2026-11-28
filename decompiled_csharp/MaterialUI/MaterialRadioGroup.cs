using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MaterialUI;

[Token(Token = "0x20000DE")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MaterialRadioGroup : UIBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40005DB")]
	[SerializeField]
	private bool m_IsControllingChildren;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005DC")]
	[SerializeField]
	private float m_AnimationDuration;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40005DD")]
	[SerializeField]
	private Color m_OnColor;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40005DE")]
	[SerializeField]
	private Color m_OffColor;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40005DF")]
	[SerializeField]
	private Color m_DisabledColor;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40005E0")]
	[SerializeField]
	private bool m_ChangeGraphicColor;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005E1")]
	[SerializeField]
	private Color m_GraphicOnColor;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40005E2")]
	[SerializeField]
	private Color m_GraphicOffColor;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40005E3")]
	[SerializeField]
	private Color m_GraphicDisabledColor;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40005E4")]
	[SerializeField]
	private bool m_ChangeRippleColor;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40005E5")]
	[SerializeField]
	private Color m_RippleOnColor;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40005E6")]
	[SerializeField]
	private Color m_RippleOffColor;

	[Token(Token = "0x17000243")]
	public bool PGKPAGFJDDJ
	{
		[Token(Token = "0x6001FFB")]
		[Address(RVA = "0xB0A3D5", Offset = "0xB0A3D5", VA = "0xB0A3D5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001FE0")]
		[Address(RVA = "0xB09640", Offset = "0xB09640", VA = "0xB09640")]
		set
		{
		}
	}

	[Token(Token = "0x17000244")]
	public float EAKPFFJJHKD
	{
		[Token(Token = "0x6001FE1")]
		[Address(RVA = "0xB0964C", Offset = "0xB0964C", VA = "0xB0964C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001FF8")]
		[Address(RVA = "0xB09E16", Offset = "0xB09E16", VA = "0xB09E16")]
		set
		{
		}
	}

	[Token(Token = "0x17000245")]
	public Color KOOPFJGDBCH
	{
		[Token(Token = "0x6002003")]
		[Address(RVA = "0xB0A486", Offset = "0xB0A486", VA = "0xB0A486")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002001")]
		[Address(RVA = "0xB0A44D", Offset = "0xB0A44D", VA = "0xB0A44D")]
		set
		{
		}
	}

	[Token(Token = "0x17000246")]
	public Color HGAPHBENAMK
	{
		[Token(Token = "0x6001FEB")]
		[Address(RVA = "0xB09711", Offset = "0xB09711", VA = "0xB09711")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001FFE")]
		[Address(RVA = "0xB0A3F6", Offset = "0xB0A3F6", VA = "0xB0A3F6")]
		set
		{
		}
	}

	[Token(Token = "0x17000247")]
	public Color JJBLLKHBJBA
	{
		[Token(Token = "0x6002000")]
		[Address(RVA = "0xB0A42F", Offset = "0xB0A42F", VA = "0xB0A42F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002008")]
		[Address(RVA = "0xB0A510", Offset = "0xB0A510", VA = "0xB0A510")]
		set
		{
		}
	}

	[Token(Token = "0x17000248")]
	public bool NGOFILBGBEJ
	{
		[Token(Token = "0x6001FF7")]
		[Address(RVA = "0xB09E0D", Offset = "0xB09E0D", VA = "0xB09E0D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001FFD")]
		[Address(RVA = "0xB0A3EA", Offset = "0xB0A3EA", VA = "0xB0A3EA")]
		set
		{
		}
	}

	[Token(Token = "0x17000249")]
	public Color FDLHAHBFIKM
	{
		[Token(Token = "0x6001FE8")]
		[Address(RVA = "0xB096E1", Offset = "0xB096E1", VA = "0xB096E1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001FE3")]
		[Address(RVA = "0xB09672", Offset = "0xB09672", VA = "0xB09672")]
		set
		{
		}
	}

	[Token(Token = "0x1700024A")]
	public Color OOCAOHHOFEA
	{
		[Token(Token = "0x6001FFF")]
		[Address(RVA = "0xB0A411", Offset = "0xB0A411", VA = "0xB0A411")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002006")]
		[Address(RVA = "0xB0A4DA", Offset = "0xB0A4DA", VA = "0xB0A4DA")]
		set
		{
		}
	}

	[Token(Token = "0x1700024B")]
	public Color ALLKMDICPPC
	{
		[Token(Token = "0x6001FE2")]
		[Address(RVA = "0xB09654", Offset = "0xB09654", VA = "0xB09654")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002013")]
		[Address(RVA = "0xB0A624", Offset = "0xB0A624", VA = "0xB0A624")]
		set
		{
		}
	}

	[Token(Token = "0x1700024C")]
	public bool HIFDDFHGAGD
	{
		[Token(Token = "0x6001FEE")]
		[Address(RVA = "0xB09D17", Offset = "0xB09D17", VA = "0xB09D17")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001FFC")]
		[Address(RVA = "0xB0A3DE", Offset = "0xB0A3DE", VA = "0xB0A3DE")]
		set
		{
		}
	}

	[Token(Token = "0x1700024D")]
	public Color MPFIDBFGLEB
	{
		[Token(Token = "0x6001FF4")]
		[Address(RVA = "0xB09DB0", Offset = "0xB09DB0", VA = "0xB09DB0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002002")]
		[Address(RVA = "0xB0A468", Offset = "0xB0A468", VA = "0xB0A468")]
		set
		{
		}
	}

	[Token(Token = "0x1700024E")]
	public Color DMJLMBGECEM
	{
		[Token(Token = "0x6001FEC")]
		[Address(RVA = "0xB0972F", Offset = "0xB0972F", VA = "0xB0972F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002009")]
		[Address(RVA = "0xB0A52B", Offset = "0xB0A52B", VA = "0xB0A52B")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001FDF")]
	[Address(RVA = "0xB09634", Offset = "0xB09634", VA = "0xB09634")]
	public void DJDHADDKKMP(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FE4")]
	[Address(RVA = "0xB0968D", Offset = "0xB0968D", VA = "0xB0968D")]
	public void MBGGHPBOJOA(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FE5")]
	[Address(RVA = "0xB09699", Offset = "0xB09699", VA = "0xB09699")]
	public void KBDDMDNHLDA(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FE6")]
	[Address(RVA = "0xB096B7", Offset = "0xB096B7", VA = "0xB096B7")]
	public Color JKHOLCCIFGE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FE7")]
	[Address(RVA = "0xB096D5", Offset = "0xB096D5", VA = "0xB096D5")]
	public void OJAAEECMAHL(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FE9")]
	[Address(RVA = "0xB096FF", Offset = "0xB096FF", VA = "0xB096FF")]
	public bool JNLIKEAAFEC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FEA")]
	[Address(RVA = "0xB09708", Offset = "0xB09708", VA = "0xB09708")]
	public bool BAIDFLLFEOL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001FED")]
	[Address(RVA = "0xB09753", Offset = "0xB09753", VA = "0xB09753", Slot = "17")]
	protected virtual void EBNKBALKPPJ()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FEF")]
	[Address(RVA = "0xB09D20", Offset = "0xB09D20", VA = "0xB09D20")]
	public Color GPPLMAFGNIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FF0")]
	[Address(RVA = "0xB09D3E", Offset = "0xB09D3E", VA = "0xB09D3E")]
	public void KNOHCGHPGMJ(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FF1")]
	[Address(RVA = "0xB09D59", Offset = "0xB09D59", VA = "0xB09D59")]
	public void MCNPPGOIMEE(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FF2")]
	[Address(RVA = "0xB09D74", Offset = "0xB09D74", VA = "0xB09D74")]
	public Color NFIPHLBLPGJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FF3")]
	[Address(RVA = "0xB09D92", Offset = "0xB09D92", VA = "0xB09D92")]
	public Color GMIKDDHIGBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FF5")]
	[Address(RVA = "0xB09DD1", Offset = "0xB09DD1", VA = "0xB09DD1")]
	public void ECHNCPILKNP(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FF6")]
	[Address(RVA = "0xB09DEC", Offset = "0xB09DEC", VA = "0xB09DEC")]
	public void NBCLOGIKKHN(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001FF9")]
	[Address(RVA = "0xB09E26", Offset = "0xB09E26", VA = "0xB09E26")]
	public void Refresh()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FFA")]
	[Address(RVA = "0xB0A3B7", Offset = "0xB0A3B7", VA = "0xB0A3B7")]
	public void BGPJFMANILL(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002004")]
	[Address(RVA = "0xB0A4A4", Offset = "0xB0A4A4", VA = "0xB0A4A4")]
	public void PFHFAHONCBA(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6002005")]
	[Address(RVA = "0xB0A4B4", Offset = "0xB0A4B4", VA = "0xB0A4B4")]
	public MaterialRadioGroup()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002007")]
	[Address(RVA = "0xB0A4F5", Offset = "0xB0A4F5", VA = "0xB0A4F5")]
	public void FDDLMFENFMJ(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600200A")]
	[Address(RVA = "0xB0A54C", Offset = "0xB0A54C", VA = "0xB0A54C")]
	public void KFFOHECMDNO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600200B")]
	[Address(RVA = "0xB0A558", Offset = "0xB0A558", VA = "0xB0A558")]
	public void BFDMIDIABJO(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600200C")]
	[Address(RVA = "0xB0A576", Offset = "0xB0A576", VA = "0xB0A576")]
	public void KPMEHMOOHPL(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600200D")]
	[Address(RVA = "0xB0A591", Offset = "0xB0A591", VA = "0xB0A591")]
	public bool GNHIPDFACKB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600200E")]
	[Address(RVA = "0xB0A59A", Offset = "0xB0A59A", VA = "0xB0A59A")]
	public void LHHIOKIMLEO(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600200F")]
	[Address(RVA = "0xB0A5B5", Offset = "0xB0A5B5", VA = "0xB0A5B5")]
	public void LPFFJPKFIHG(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6002010")]
	[Address(RVA = "0xB0A5D3", Offset = "0xB0A5D3", VA = "0xB0A5D3")]
	public Color FOEFMHBCFBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002011")]
	[Address(RVA = "0xB09786", Offset = "0xB09786", VA = "0xB09786")]
	public void KIBAIELFIPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002012")]
	[Address(RVA = "0xB0A5F1", Offset = "0xB0A5F1", VA = "0xB0A5F1", Slot = "6")]
	protected override void Start()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002014")]
	[Address(RVA = "0xB0A63F", Offset = "0xB0A63F", VA = "0xB0A63F")]
	public Color ICEPKDKLFMJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
