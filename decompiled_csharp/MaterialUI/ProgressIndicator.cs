using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000DC")]
public class ProgressIndicator : MonoBehaviour, ILayoutElement
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40005D2")]
	[Attribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	[SerializeField]
	protected float m_CurrentProgress;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005D3")]
	[SerializeField]
	private RectTransform m_BaseObjectOverride;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40005D4")]
	private RectTransform LCCJFBKCPBN;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005D5")]
	[SerializeField]
	protected bool m_StartsIndeterminate;

	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x40005D6")]
	[SerializeField]
	protected bool m_StartsHidden;

	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x40005D7")]
	protected bool PDIHPDJGKBL;

	[Token(Token = "0x17000238")]
	public float AKAGPAOCEON
	{
		[Token(Token = "0x6001FA4")]
		[Address(RVA = "0xF84B3B", Offset = "0xF84B3B", VA = "0xF84B3B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000239")]
	public RectTransform JBGONCAPLEL
	{
		[Token(Token = "0x6001F8F")]
		[Address(RVA = "0xF84A15", Offset = "0xF84A15", VA = "0xF84A15")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001F97")]
		[Address(RVA = "0xF84A48", Offset = "0xF84A48", VA = "0xF84A48")]
		set
		{
		}
	}

	[Token(Token = "0x1700023A")]
	protected RectTransform BPBCKDKCOPF
	{
		[Token(Token = "0x6001F84")]
		[Address(RVA = "0xF84653", Offset = "0xF84653", VA = "0xF84653")]
		get
		{
			int num = 0;
			bool flag = default;
			if (flag)
			{
			}
			RectTransform result = default;
			return result;
		}
	}

	[Token(Token = "0x1700023B")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x6001FA6")]
		[Address(RVA = "0xF846D7", Offset = "0xF846D7", VA = "0xF846D7")]
		get
		{
			bool flag = default;
			Transform transform = default;
			do
			{
				int num = 0;
			}
			while (!flag || (object)transform == null);
			int num2 = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x1700023C")]
	public float KBNMBCAFGDO
	{
		[Token(Token = "0x6001F9F")]
		[Address(RVA = "0xF84ADD", Offset = "0xF84ADD", VA = "0xF84ADD", Slot = "7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700023D")]
	public float OIBANHBLLBM
	{
		[Token(Token = "0x6001F87")]
		[Address(RVA = "0xF847D8", Offset = "0xF847D8", VA = "0xF847D8", Slot = "6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700023E")]
	public float EEKLFALBKOG
	{
		[Token(Token = "0x6001F82")]
		[Address(RVA = "0xF8463B", Offset = "0xF8463B", VA = "0xF8463B", Slot = "8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700023F")]
	public float IBGMCGPECGG
	{
		[Token(Token = "0x6001FA9")]
		[Address(RVA = "0xF84B97", Offset = "0xF84B97", VA = "0xF84B97", Slot = "10")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000240")]
	public float KPMCBLPJCAG
	{
		[Token(Token = "0x6001FA3")]
		[Address(RVA = "0xF84B0D", Offset = "0xF84B0D", VA = "0xF84B0D", Slot = "9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000241")]
	public float KEJHBKBIAND
	{
		[Token(Token = "0x6001F7D")]
		[Address(RVA = "0xF84525", Offset = "0xF84525", VA = "0xF84525", Slot = "11")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000242")]
	public int IPFDMLHBOBE
	{
		[Token(Token = "0x6001F86")]
		[Address(RVA = "0xF847D4", Offset = "0xF847D4", VA = "0xF847D4", Slot = "12")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x6001F79")]
	[Address(RVA = "0xF844BD", Offset = "0xF844BD", VA = "0xF844BD")]
	public ProgressIndicator()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F7A")]
	[Address(RVA = "0xF844E3", Offset = "0xF844E3", VA = "0xF844E3", Slot = "13")]
	public float IKIAKIAPJPL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F7B")]
	[Address(RVA = "0xF844F6", Offset = "0xF844F6", VA = "0xF844F6", Slot = "14")]
	public float DBDJCAHLIEI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F7C")]
	[Address(RVA = "0xF84524", Offset = "0xF84524", VA = "0xF84524", Slot = "15")]
	public void FAKPJPGMGMH()
	{
	}

	[Token(Token = "0x6001F7E")]
	[Address(RVA = "0xF8452A", Offset = "0xF8452A", VA = "0xF8452A", Slot = "16")]
	public virtual void LCDHEFJJJED(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F7F")]
	[Address(RVA = "0xF8452B", Offset = "0xF8452B", VA = "0xF8452B")]
	public RectTransform PIDJGFDPHPD()
	{
		bool flag = default;
		Transform transform = default;
		do
		{
			int num = 0;
		}
		while (!flag || (object)transform == null);
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001F80")]
	[Address(RVA = "0xF84627", Offset = "0xF84627", VA = "0xF84627", Slot = "17")]
	public virtual void ELMCFNLHLBM(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x6001F81")]
	[Address(RVA = "0xF84628", Offset = "0xF84628", VA = "0xF84628", Slot = "18")]
	public virtual float EIPCJKGALFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F83")]
	[Address(RVA = "0xF84640", Offset = "0xF84640", VA = "0xF84640", Slot = "19")]
	public float HBCAOLLDDDF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F85")]
	[Address(RVA = "0xF847D3", Offset = "0xF847D3", VA = "0xF847D3", Slot = "20")]
	public virtual void KCFEAPOBNGM(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x6001F88")]
	[Address(RVA = "0xF84806", Offset = "0xF84806", VA = "0xF84806", Slot = "21")]
	public virtual float JHPILHBPKDB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F89")]
	[Address(RVA = "0xF84819", Offset = "0xF84819", VA = "0xF84819")]
	public RectTransform HBKPCKMFGIB()
	{
		bool flag = default;
		Transform transform = default;
		do
		{
			int num = 0;
		}
		while (!flag || (object)transform == null);
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001F8A")]
	[Address(RVA = "0xF84915", Offset = "0xF84915", VA = "0xF84915", Slot = "22")]
	public virtual void StartIndeterminate()
	{
	}

	[Token(Token = "0x6001F8B")]
	[Address(RVA = "0xF84916", Offset = "0xF84916", VA = "0xF84916", Slot = "23")]
	public virtual void SetProgress(float LMFHNKDEFJG, bool EKGNGKBOAHP = true)
	{
	}

	[Token(Token = "0x6001F8C")]
	[Address(RVA = "0xF84917", Offset = "0xF84917", VA = "0xF84917", Slot = "24")]
	public virtual void DAOKDEOEJMJ()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F8D")]
	[Address(RVA = "0xF84918", Offset = "0xF84918", VA = "0xF84918")]
	public RectTransform CIDOLNCFNOF()
	{
		bool flag = default;
		Transform transform = default;
		do
		{
			int num = 0;
		}
		while (!flag || (object)transform == null);
		int num2 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001F8E")]
	[Address(RVA = "0xF84A14", Offset = "0xF84A14", VA = "0xF84A14", Slot = "5")]
	public void CalculateLayoutInputVertical()
	{
	}

	[Token(Token = "0x6001F90")]
	[Address(RVA = "0xF84A1D", Offset = "0xF84A1D", VA = "0xF84A1D", Slot = "4")]
	public void CalculateLayoutInputHorizontal()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F91")]
	[Address(RVA = "0xF84A1E", Offset = "0xF84A1E", VA = "0xF84A1E", Slot = "25")]
	public float DOINPDOKMJP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F92")]
	[Address(RVA = "0xF84A31", Offset = "0xF84A31", VA = "0xF84A31", Slot = "26")]
	public virtual void DKJDABJAEDJ()
	{
	}

	[Token(Token = "0x6001F93")]
	[Address(RVA = "0xF84A32", Offset = "0xF84A32", VA = "0xF84A32", Slot = "27")]
	public virtual void EDCBBJFAIEF()
	{
	}

	[Token(Token = "0x6001F94")]
	[Address(RVA = "0xF84A33", Offset = "0xF84A33", VA = "0xF84A33", Slot = "28")]
	public virtual float LGCLDGJOGDB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F95")]
	[Address(RVA = "0xF84A46", Offset = "0xF84A46", VA = "0xF84A46", Slot = "29")]
	public virtual void Show(bool PDBGKFKLCMF = true)
	{
	}

	[Token(Token = "0x6001F96")]
	[Address(RVA = "0xF84A47", Offset = "0xF84A47", VA = "0xF84A47", Slot = "30")]
	public virtual void SetColor(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F98")]
	[Address(RVA = "0xF84A54", Offset = "0xF84A54", VA = "0xF84A54", Slot = "31")]
	public float BPKGKMPIGHH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F99")]
	[Address(RVA = "0xF84A82", Offset = "0xF84A82", VA = "0xF84A82", Slot = "32")]
	public float KDDCPLCNMMP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F9A")]
	[Address(RVA = "0xF84A95", Offset = "0xF84A95", VA = "0xF84A95", Slot = "33")]
	public virtual void Hide()
	{
	}

	[Token(Token = "0x6001F9B")]
	[Address(RVA = "0xF84A96", Offset = "0xF84A96", VA = "0xF84A96", Slot = "34")]
	public virtual float GetMinWidth()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F9C")]
	[Address(RVA = "0xF84A9B", Offset = "0xF84A9B", VA = "0xF84A9B", Slot = "35")]
	public float AGKOGPFJCEJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F9D")]
	[Address(RVA = "0xF84AC9", Offset = "0xF84AC9", VA = "0xF84AC9", Slot = "36")]
	public void IDGKFDLHAKL()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F9E")]
	[Address(RVA = "0xF84ACA", Offset = "0xF84ACA", VA = "0xF84ACA", Slot = "37")]
	public float BELHNJGDLPM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FA0")]
	[Address(RVA = "0xF84AE2", Offset = "0xF84AE2", VA = "0xF84AE2", Slot = "38")]
	public float EDHNIGLLLLP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001FA1")]
	[Address(RVA = "0xF84AF5", Offset = "0xF84AF5", VA = "0xF84AF5", Slot = "39")]
	public virtual float BLKNLEGPBPN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001FA2")]
	[Address(RVA = "0xF84B08", Offset = "0xF84B08", VA = "0xF84B08", Slot = "40")]
	public virtual float GetMinHeight()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FA5")]
	[Address(RVA = "0xF84B43", Offset = "0xF84B43", VA = "0xF84B43", Slot = "41")]
	public float JIEKBGNNMMP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FA7")]
	[Address(RVA = "0xF84B56", Offset = "0xF84B56", VA = "0xF84B56", Slot = "42")]
	public float FIILJHLDMAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FA8")]
	[Address(RVA = "0xF84B84", Offset = "0xF84B84", VA = "0xF84B84", Slot = "43")]
	public float FMLFJOGACBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001FAA")]
	[Address(RVA = "0xF84B9C", Offset = "0xF84B9C", VA = "0xF84B9C", Slot = "44")]
	public virtual float PNGFMAJIHIM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001FAB")]
	[Address(RVA = "0xF84BAF", Offset = "0xF84BAF", VA = "0xF84BAF", Slot = "45")]
	public virtual void EOBFMAMENCN()
	{
	}

	[Token(Token = "0x6001FAC")]
	[Address(RVA = "0xF84BB0", Offset = "0xF84BB0", VA = "0xF84BB0", Slot = "46")]
	public virtual void LMHNNGJCAMK(float LMFHNKDEFJG, bool EKGNGKBOAHP = true)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FAD")]
	[Address(RVA = "0xF84BB1", Offset = "0xF84BB1", VA = "0xF84BB1", Slot = "47")]
	public float BPPJGFKJCCH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001FAE")]
	[Address(RVA = "0xF84BDF", Offset = "0xF84BDF", VA = "0xF84BDF", Slot = "48")]
	public void EMOLNLKCGPE()
	{
	}

	[Token(Token = "0x6001FAF")]
	[Address(RVA = "0xF84BE0", Offset = "0xF84BE0", VA = "0xF84BE0", Slot = "49")]
	public virtual void MNPBNGIBKEF()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001FB0")]
	[Address(RVA = "0xF84BE1", Offset = "0xF84BE1", VA = "0xF84BE1")]
	public RectTransform DLLMGEAOIOH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001FB1")]
	[Address(RVA = "0xF84BE9", Offset = "0xF84BE9", VA = "0xF84BE9")]
	protected RectTransform MHNNNDJMHJF()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		RectTransform result = default;
		return result;
	}
}
