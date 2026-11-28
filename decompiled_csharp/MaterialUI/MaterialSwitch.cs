using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000CF")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
public class MaterialSwitch : ToggleBase
{
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x400055D")]
	[SerializeField]
	private Color m_BackOnColor;

	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x400055E")]
	[SerializeField]
	private Color m_BackOffColor;

	[FieldOffset(Offset = "0x124")]
	[Token(Token = "0x400055F")]
	[SerializeField]
	private Color m_BackDisabledColor;

	[FieldOffset(Offset = "0x134")]
	[Token(Token = "0x4000560")]
	[SerializeField]
	private Graphic m_SwitchImage;

	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000561")]
	[SerializeField]
	private Graphic m_BackImage;

	[FieldOffset(Offset = "0x13C")]
	[Token(Token = "0x4000562")]
	[SerializeField]
	private Graphic m_ShadowImage;

	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000563")]
	private RectTransform IADMEJGJKIO;

	[FieldOffset(Offset = "0x144")]
	[Token(Token = "0x4000564")]
	private float DMMGLEFLBFD;

	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000565")]
	private Color CCOIPDOKFEF;

	[Token(Token = "0x17000212")]
	public Color IANNDNKLBDI
	{
		[Token(Token = "0x6001B99")]
		[Address(RVA = "0xA1486C", Offset = "0xA1486C", VA = "0xA1486C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001B77")]
		[Address(RVA = "0xA1538C", Offset = "0xA1538C", VA = "0xA1538C")]
		set
		{
		}
	}

	[Token(Token = "0x17000213")]
	public Color FBFBCHLAPGC
	{
		[Token(Token = "0x6001BAB")]
		[Address(RVA = "0xA13EE1", Offset = "0xA13EE1", VA = "0xA13EE1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001B60")]
		[Address(RVA = "0xA13D5D", Offset = "0xA13D5D", VA = "0xA13D5D")]
		set
		{
		}
	}

	[Token(Token = "0x17000214")]
	public Color CBKEADCKMGM
	{
		[Token(Token = "0x6001BB6")]
		[Address(RVA = "0xA16D01", Offset = "0xA16D01", VA = "0xA16D01")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001BA1")]
		[Address(RVA = "0xA16E76", Offset = "0xA16E76", VA = "0xA16E76")]
		set
		{
		}
	}

	[Token(Token = "0x17000215")]
	public Graphic HBHFABFOJGI
	{
		[Token(Token = "0x6001BC2")]
		[Address(RVA = "0xA13ECB", Offset = "0xA13ECB", VA = "0xA13ECB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001BC4")]
		[Address(RVA = "0xA18082", Offset = "0xA18082", VA = "0xA18082")]
		set
		{
		}
	}

	[Token(Token = "0x17000216")]
	public Graphic EHOHCBOHKPG
	{
		[Token(Token = "0x6001B92")]
		[Address(RVA = "0xA13ED6", Offset = "0xA13ED6", VA = "0xA13ED6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001BB1")]
		[Address(RVA = "0xA174E8", Offset = "0xA174E8", VA = "0xA174E8")]
		set
		{
		}
	}

	[Token(Token = "0x17000217")]
	public Graphic LMKPMDJNKDB
	{
		[Token(Token = "0x6001B7B")]
		[Address(RVA = "0xA1553D", Offset = "0xA1553D", VA = "0xA1553D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001B71")]
		[Address(RVA = "0xA15159", Offset = "0xA15159", VA = "0xA15159")]
		set
		{
		}
	}

	[Token(Token = "0x17000218")]
	public RectTransform MGGPMEFKAMB
	{
		[Token(Token = "0x6001B90")]
		[Address(RVA = "0xA13891", Offset = "0xA13891", VA = "0xA13891")]
		get
		{
			bool flag = default;
			bool flag2 = default;
			Transform transform = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					int num2 = 0;
					if (flag2 && (object)transform != null)
					{
						break;
					}
				}
			}
			int num3 = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B57")]
	[Address(RVA = "0xA13573", Offset = "0xA13573", VA = "0xA13573")]
	public Graphic LDIEAJGAAPB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B58")]
	[Address(RVA = "0xA1357E", Offset = "0xA1357E", VA = "0xA1357E", Slot = "106")]
	public virtual void FGAMFJKIALJ()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B59")]
	[Address(RVA = "0xA139ED", Offset = "0xA139ED", VA = "0xA139ED")]
	public Color FFGAJKEOLLM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001B5A")]
	[Address(RVA = "0xA13A11", Offset = "0xA13A11", VA = "0xA13A11")]
	public void JLKDJPGHKHH(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B5B")]
	[Address(RVA = "0xA13A32", Offset = "0xA13A32", VA = "0xA13A32")]
	public RectTransform MJCOLHLNKMF()
	{
		bool flag = default;
		bool flag2 = default;
		Transform transform = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				int num2 = 0;
				if (flag2 && (object)transform != null)
				{
					break;
				}
			}
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6001B5C")]
	[Address(RVA = "0xA13B8E", Offset = "0xA13B8E", VA = "0xA13B8E")]
	public void AKGIIADHGMF(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B5D")]
	[Address(RVA = "0xA13BAF", Offset = "0xA13BAF", VA = "0xA13BAF", Slot = "107")]
	public virtual void CMHAMMGCAGH()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B5E")]
	[Address(RVA = "0xA13D3F", Offset = "0xA13D3F", VA = "0xA13D3F")]
	public void IKEHAFBIMLJ(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B5F")]
	[Address(RVA = "0xA13D4E", Offset = "0xA13D4E", VA = "0xA13D4E")]
	public void BPPKJFCJPDJ(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B61")]
	[Address(RVA = "0xA1386D", Offset = "0xA1386D", VA = "0xA1386D")]
	public Color LOCKDPFGBIH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B62")]
	[Address(RVA = "0xA13D7E", Offset = "0xA13D7E", VA = "0xA13D7E", Slot = "101")]
	public override void AnimOffComplete()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B63")]
	[Address(RVA = "0xA13F05", Offset = "0xA13F05", VA = "0xA13F05")]
	public void OEMAHCJENAL(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B64")]
	[Address(RVA = "0xA13F14", Offset = "0xA13F14", VA = "0xA13F14")]
	public Graphic BDBNJEPHCAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B65")]
	[Address(RVA = "0xA13F1F", Offset = "0xA13F1F", VA = "0xA13F1F", Slot = "108")]
	public virtual void GKBFANJAOHC()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B66")]
	[Address(RVA = "0xA141A1", Offset = "0xA141A1", VA = "0xA141A1", Slot = "109")]
	public virtual void FJLBPAOPCDM()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B67")]
	[Address(RVA = "0xA144A9", Offset = "0xA144A9", VA = "0xA144A9")]
	public Color AALHMCACKCG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B68")]
	[Address(RVA = "0xA144CD", Offset = "0xA144CD", VA = "0xA144CD", Slot = "110")]
	public virtual void BFFNEDAPLJO()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B69")]
	[Address(RVA = "0xA145DD", Offset = "0xA145DD", VA = "0xA145DD", Slot = "111")]
	public virtual void MCIFJELLFDD()
	{
		int num = 0;
	}

	[Token(Token = "0x6001B6A")]
	[Address(RVA = "0xA1471B", Offset = "0xA1471B", VA = "0xA1471B", Slot = "112")]
	public virtual void POHDKHMEHJP()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B6B")]
	[Address(RVA = "0xA14890", Offset = "0xA14890", VA = "0xA14890")]
	public Color LAHHEIBGHHC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B6C")]
	[Address(RVA = "0xA148B4", Offset = "0xA148B4", VA = "0xA148B4", Slot = "113")]
	public virtual void JPHEFPCHMOD()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B6D")]
	[Address(RVA = "0xA14485", Offset = "0xA14485", VA = "0xA14485")]
	public Color IJBBMBNPPGF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B6E")]
	[Address(RVA = "0xA14B98", Offset = "0xA14B98", VA = "0xA14B98", Slot = "114")]
	public virtual void JADKBDPILJP()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B6F")]
	[Address(RVA = "0xA14CF4", Offset = "0xA14CF4", VA = "0xA14CF4", Slot = "115")]
	public virtual void EIHBHCJDJHJ()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B70")]
	[Address(RVA = "0xA14FD8", Offset = "0xA14FD8", VA = "0xA14FD8", Slot = "96")]
	public override void TurnOnInstant()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B72")]
	[Address(RVA = "0xA15168", Offset = "0xA15168", VA = "0xA15168")]
	public void ELAHGAMDCLJ(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B73")]
	[Address(RVA = "0xA15189", Offset = "0xA15189", VA = "0xA15189", Slot = "116")]
	public virtual void DEDNIBODOMF()
	{
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (!flag || (object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001B74")]
	[Address(RVA = "0xA15359", Offset = "0xA15359", VA = "0xA15359")]
	public void CDGGHFEPFAF(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B75")]
	[Address(RVA = "0xA14B8D", Offset = "0xA14B8D", VA = "0xA14B8D")]
	public Graphic IHDFAAFEJBA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001B76")]
	[Address(RVA = "0xA15368", Offset = "0xA15368", VA = "0xA15368")]
	public Color BCHPGICNGHJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001B78")]
	[Address(RVA = "0xA14FCD", Offset = "0xA14FCD", VA = "0xA14FCD")]
	public Graphic BDBEGENKAOJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001B79")]
	[Address(RVA = "0xA153AD", Offset = "0xA153AD", VA = "0xA153AD")]
	public void EBFCDMIOOLH(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B7A")]
	[Address(RVA = "0xA153BC", Offset = "0xA153BC", VA = "0xA153BC", Slot = "104")]
	public override void TurnOffInstant()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B7C")]
	[Address(RVA = "0xA15548", Offset = "0xA15548", VA = "0xA15548", Slot = "117")]
	public virtual void OLJCJFBHNGH()
	{
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (!flag || (object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001B7D")]
	[Address(RVA = "0xA15703", Offset = "0xA15703", VA = "0xA15703")]
	public void JCAHOICDMJC(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B7E")]
	[Address(RVA = "0xA15712", Offset = "0xA15712", VA = "0xA15712", Slot = "94")]
	public override void AnimOn()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B7F")]
	[Address(RVA = "0xA1418B", Offset = "0xA1418B", VA = "0xA1418B")]
	public Graphic KHJPJKGNLGK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B80")]
	[Address(RVA = "0xA159E3", Offset = "0xA159E3", VA = "0xA159E3", Slot = "93")]
	public override void TurnOn()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B81")]
	[Address(RVA = "0xA15AF3", Offset = "0xA15AF3", VA = "0xA15AF3", Slot = "118")]
	public virtual void KJDHLKDAEFD()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B82")]
	[Address(RVA = "0xA15C78", Offset = "0xA15C78", VA = "0xA15C78", Slot = "119")]
	public virtual void HMJLPOOOCOL()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B83")]
	[Address(RVA = "0xA15DFD", Offset = "0xA15DFD", VA = "0xA15DFD")]
	public void LBDEJNFOGDG(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B84")]
	[Address(RVA = "0xA15E0C", Offset = "0xA15E0C", VA = "0xA15E0C")]
	public void PNFFKIBONEB(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B85")]
	[Address(RVA = "0xA146EC", Offset = "0xA146EC", VA = "0xA146EC")]
	public Color LPJHLMHHPBI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B86")]
	[Address(RVA = "0xA15E1B", Offset = "0xA15E1B", VA = "0xA15E1B", Slot = "105")]
	public override void TurnOff()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B87")]
	[Address(RVA = "0xA15F2B", Offset = "0xA15F2B", VA = "0xA15F2B", Slot = "120")]
	public virtual void LOBDOLKCLBF()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B88")]
	[Address(RVA = "0xA1603B", Offset = "0xA1603B", VA = "0xA1603B")]
	public void HMONBMJHCBI(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B89")]
	[Address(RVA = "0xA1604A", Offset = "0xA1604A", VA = "0xA1604A")]
	public void ODMIMJJHOKO(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B8A")]
	[Address(RVA = "0xA1606B", Offset = "0xA1606B", VA = "0xA1606B")]
	public MaterialSwitch()
	{
		int num = 0;
		Color black = Color.black;
		Color black2 = Color.black;
		Color black3 = Color.black;
	}

	[SpecialName]
	[Token(Token = "0x6001B8B")]
	[Address(RVA = "0xA16120", Offset = "0xA16120", VA = "0xA16120")]
	public void NJJIPEPPKIO(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B8C")]
	[Address(RVA = "0xA16141", Offset = "0xA16141", VA = "0xA16141")]
	public void BGAEOBNPLDG(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B8D")]
	[Address(RVA = "0xA16162", Offset = "0xA16162", VA = "0xA16162", Slot = "121")]
	public virtual void MLHOHHKILMG()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B8E")]
	[Address(RVA = "0xA13862", Offset = "0xA13862", VA = "0xA13862")]
	public Graphic OIDJKLGPCAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B8F")]
	[Address(RVA = "0xA1630B", Offset = "0xA1630B", VA = "0xA1630B", Slot = "122")]
	public virtual void KALGMPLKPHP()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B91")]
	[Address(RVA = "0xA1641B", Offset = "0xA1641B", VA = "0xA1641B")]
	public void CBGKOACJBKG(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B93")]
	[Address(RVA = "0xA1642A", Offset = "0xA1642A", VA = "0xA1642A")]
	public void AAELLKBPDKG(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B94")]
	[Address(RVA = "0xA1644B", Offset = "0xA1644B", VA = "0xA1644B")]
	public void KPHINPKOBAA(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B95")]
	[Address(RVA = "0xA1646C", Offset = "0xA1646C", VA = "0xA1646C")]
	public void NJDDFMNALGK(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B96")]
	[Address(RVA = "0xA1647B", Offset = "0xA1647B", VA = "0xA1647B", Slot = "102")]
	public override void Enable()
	{
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (!flag || (object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		if ((object)toggle == null)
		{
		}
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001B97")]
	[Address(RVA = "0xA1662B", Offset = "0xA1662B", VA = "0xA1662B")]
	public void EBECLKOOKJJ(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B98")]
	[Address(RVA = "0xA1664C", Offset = "0xA1664C", VA = "0xA1664C")]
	public void NPBHKBPLAIC(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001B9A")]
	[Address(RVA = "0xA1666D", Offset = "0xA1666D", VA = "0xA1666D", Slot = "123")]
	public virtual void DLBCCCNCIHB()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B9B")]
	[Address(RVA = "0xA167BE", Offset = "0xA167BE", VA = "0xA167BE", Slot = "99")]
	public override void AnimOff()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001B9C")]
	[Address(RVA = "0xA16A8F", Offset = "0xA16A8F", VA = "0xA16A8F", Slot = "97")]
	public override void AnimOnComplete()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001B9D")]
	[Address(RVA = "0xA16BDC", Offset = "0xA16BDC", VA = "0xA16BDC")]
	public void IIFJFCJKGPB(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001B9E")]
	[Address(RVA = "0xA16BEB", Offset = "0xA16BEB", VA = "0xA16BEB")]
	public Graphic IOIJMEBIGIM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001B9F")]
	[Address(RVA = "0xA16BF6", Offset = "0xA16BF6", VA = "0xA16BF6", Slot = "92")]
	public override void Disable()
	{
		int num = 0;
	}

	[Token(Token = "0x6001BA0")]
	[Address(RVA = "0xA16D25", Offset = "0xA16D25", VA = "0xA16D25", Slot = "124")]
	public virtual void DFFMGLKBDPP()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001BA2")]
	[Address(RVA = "0xA14710", Offset = "0xA14710", VA = "0xA14710")]
	public Graphic OFHNALBFGPM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001BA3")]
	[Address(RVA = "0xA16E97", Offset = "0xA16E97", VA = "0xA16E97")]
	public void DNBLAEHOFPE(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001BA4")]
	[Address(RVA = "0xA1402F", Offset = "0xA1402F", VA = "0xA1402F")]
	public RectTransform NJLPLNJLLBM()
	{
		bool flag = default;
		bool flag2 = default;
		Transform transform = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				int num2 = 0;
				if (flag2 && (object)transform != null)
				{
					break;
				}
			}
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001BA5")]
	[Address(RVA = "0xA16EA6", Offset = "0xA16EA6", VA = "0xA16EA6", Slot = "125")]
	public virtual void POFNGGCANMO()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001BA6")]
	[Address(RVA = "0xA13D34", Offset = "0xA13D34", VA = "0xA13D34")]
	public Graphic FNGILNMFBLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001BA7")]
	[Address(RVA = "0xA1717F", Offset = "0xA1717F", VA = "0xA1717F")]
	public void ADMGIFGEIHD(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001BA8")]
	[Address(RVA = "0xA171A0", Offset = "0xA171A0", VA = "0xA171A0", Slot = "126")]
	public virtual void FJPGGCAGGCE()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001BA9")]
	[Address(RVA = "0xA14CE9", Offset = "0xA14CE9", VA = "0xA14CE9")]
	public Graphic PBOGKKIGFDE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001BAA")]
	[Address(RVA = "0xA17325", Offset = "0xA17325", VA = "0xA17325", Slot = "127")]
	public virtual void KAOCBLKMMIB()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001BAC")]
	[Address(RVA = "0xA17476", Offset = "0xA17476", VA = "0xA17476")]
	public void COENHGDNJKN(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001BAD")]
	[Address(RVA = "0xA17485", Offset = "0xA17485", VA = "0xA17485")]
	public void BMGBNFMNEOJ(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001BAE")]
	[Address(RVA = "0xA174A6", Offset = "0xA174A6", VA = "0xA174A6")]
	public void BDFCNJIHOPL(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001BAF")]
	[Address(RVA = "0xA174C7", Offset = "0xA174C7", VA = "0xA174C7")]
	public void CIGACFFAMGC(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001BB0")]
	[Address(RVA = "0xA156F8", Offset = "0xA156F8", VA = "0xA156F8")]
	public Graphic LBOIMJPEFEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001BB2")]
	[Address(RVA = "0xA174F7", Offset = "0xA174F7", VA = "0xA174F7", Slot = "128")]
	public virtual void DOLLMJGCBKI()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001BB3")]
	[Address(RVA = "0xA177D0", Offset = "0xA177D0", VA = "0xA177D0", Slot = "129")]
	public virtual void FMCNAJMBJKA()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001BB4")]
	[Address(RVA = "0xA178E0", Offset = "0xA178E0", VA = "0xA178E0", Slot = "130")]
	public virtual void AKNFFBPBDCL()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001BB5")]
	[Address(RVA = "0xA15335", Offset = "0xA15335", VA = "0xA15335")]
	public Color FAMKPNOHMFG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001BB7")]
	[Address(RVA = "0xA179F0", Offset = "0xA179F0", VA = "0xA179F0")]
	public void AGJPOKFLNCF(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001BB8")]
	[Address(RVA = "0xA17A11", Offset = "0xA17A11", VA = "0xA17A11", Slot = "131")]
	public virtual void KDFHCIJFPJK()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001BB9")]
	[Address(RVA = "0xA162E7", Offset = "0xA162E7", VA = "0xA162E7")]
	public Color KLAHLEFCPLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001BBA")]
	[Address(RVA = "0xA13857", Offset = "0xA13857", VA = "0xA13857")]
	public Graphic LNCHJMGCKCC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001BBB")]
	[Address(RVA = "0xA1447A", Offset = "0xA1447A", VA = "0xA1447A")]
	public Graphic JNNGBFOICHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001BBC")]
	[Address(RVA = "0xA17B20", Offset = "0xA17B20", VA = "0xA17B20")]
	public void MDAJGCMFNNM(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001BBD")]
	[Address(RVA = "0xA17B2F", Offset = "0xA17B2F", VA = "0xA17B2F", Slot = "132")]
	public virtual void IHOEENIHHHG()
	{
		int num = 0;
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001BBE")]
	[Address(RVA = "0xA17E08", Offset = "0xA17E08", VA = "0xA17E08")]
	public void OIPFKEAKNFH(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001BBF")]
	[Address(RVA = "0xA14196", Offset = "0xA14196", VA = "0xA14196")]
	public Graphic HNJONPODHKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001BC0")]
	[Address(RVA = "0xA17E17", Offset = "0xA17E17", VA = "0xA17E17", Slot = "133")]
	public virtual void GAMMLBCDDKN()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001BC1")]
	[Address(RVA = "0xA17F22", Offset = "0xA17F22", VA = "0xA17F22")]
	public void DPMMPBHOCKG(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001BC3")]
	[Address(RVA = "0xA17F31", Offset = "0xA17F31", VA = "0xA17F31", Slot = "134")]
	public virtual void BHHKJMGOFJI()
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001BC5")]
	[Address(RVA = "0xA18091", Offset = "0xA18091", VA = "0xA18091", Slot = "135")]
	public virtual void PHOIDHNBDJE()
	{
		int num = 0;
		Toggle toggle = default;
		if ((object)toggle == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			if ((object)toggle == null)
			{
			}
			if ((object)toggle != null)
			{
			}
		}
		int num2 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}
}
