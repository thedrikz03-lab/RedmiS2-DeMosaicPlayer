using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x20000E9")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class TabPage : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000672")]
	[SerializeField]
	private bool m_Interactable;

	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x4000673")]
	[SerializeField]
	private bool m_DisableWhenNotVisible;

	[FieldOffset(Offset = "0xE")]
	[Token(Token = "0x4000674")]
	[SerializeField]
	private bool m_ShowDisabledPanel;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000675")]
	[SerializeField]
	private string m_TabName;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000676")]
	[SerializeField]
	private ImageData m_TabIcon;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000677")]
	private CanvasGroup HNOLNLPLBHI;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000678")]
	private RectTransform LCCJFBKCPBN;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000679")]
	private TabView NCCHFCOEBHF;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400067A")]
	private RectTransform KLHDABHPFHC;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400067B")]
	private bool DIEEACIBCDI;

	[Token(Token = "0x170002BA")]
	public bool EIFNGDNBCBN
	{
		[Token(Token = "0x60023E8")]
		[Address(RVA = "0xE74B1A", Offset = "0xE74B1A", VA = "0xE74B1A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60023ED")]
		[Address(RVA = "0xE74B40", Offset = "0xE74B40", VA = "0xE74B40")]
		set
		{
		}
	}

	[Token(Token = "0x170002BB")]
	public bool NNEADJNFHCK
	{
		[Token(Token = "0x60023B7")]
		[Address(RVA = "0xE729A7", Offset = "0xE729A7", VA = "0xE729A7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60023AE")]
		[Address(RVA = "0xE72787", Offset = "0xE72787", VA = "0xE72787")]
		set
		{
		}
	}

	[Token(Token = "0x170002BC")]
	public bool MCAADGFFDKO
	{
		[Token(Token = "0x60023E9")]
		[Address(RVA = "0xE74B23", Offset = "0xE74B23", VA = "0xE74B23")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60023B4")]
		[Address(RVA = "0xE728BC", Offset = "0xE728BC", VA = "0xE728BC")]
		set
		{
		}
	}

	[Token(Token = "0x170002BD")]
	public string IEPHIPNPCAO
	{
		[Token(Token = "0x60023CE")]
		[Address(RVA = "0xE74470", Offset = "0xE74470", VA = "0xE74470")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60023B2")]
		[Address(RVA = "0xE727B4", Offset = "0xE727B4", VA = "0xE727B4")]
		set
		{
		}
	}

	[Token(Token = "0x170002BE")]
	public ImageData GFPACGMHALL
	{
		[Token(Token = "0x60023CF")]
		[Address(RVA = "0xE74478", Offset = "0xE74478", VA = "0xE74478")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60023C7")]
		[Address(RVA = "0xE7424E", Offset = "0xE7424E", VA = "0xE7424E")]
		set
		{
		}
	}

	[Token(Token = "0x170002BF")]
	private CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x60023EA")]
		[Address(RVA = "0xE7312A", Offset = "0xE7312A", VA = "0xE7312A")]
		get
		{
			bool flag = default;
			TabView tabView = default;
			TabView tabView2 = default;
			List<> list = default;
			int num2 = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					if ((object)tabView == null)
					{
					}
					TabItem[] oCIDGEOHBGC = tabView.OCIDGEOHBGC;
					if ((object)tabView2 == null)
					{
					}
					TabPage[] pages = tabView2.m_Pages;
					if (list == null)
					{
					}
					if (oCIDGEOHBGC == null)
					{
					}
					if (oCIDGEOHBGC.Length <= num2)
					{
						break;
					}
				}
			}
			int num3 = 0;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x170002C0")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x60023DF")]
		[Address(RVA = "0xE73280", Offset = "0xE73280", VA = "0xE73280")]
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

	[Token(Token = "0x170002C1")]
	private TabView OGNAKCCJFBE
	{
		[Token(Token = "0x60023DC")]
		[Address(RVA = "0xE7337C", Offset = "0xE7337C", VA = "0xE7337C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[SpecialName]
	[Token(Token = "0x60023A3")]
	[Address(RVA = "0xE7250E", Offset = "0xE7250E", VA = "0xE7250E")]
	public void JHLIFHPHCEN(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60023A4")]
	[Address(RVA = "0xE7251A", Offset = "0xE7251A", VA = "0xE7251A")]
	public void HFINCFNEMJK()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		gameObject.SetActive(value: true);
	}

	[SpecialName]
	[Token(Token = "0x60023A5")]
	[Address(RVA = "0xE7256A", Offset = "0xE7256A", VA = "0xE7256A")]
	public bool LAOLIINFKHE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023A6")]
	[Address(RVA = "0xE72573", Offset = "0xE72573", VA = "0xE72573")]
	public void EFCHNKBKMAI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023A7")]
	[Address(RVA = "0xE7257F", Offset = "0xE7257F", VA = "0xE7257F")]
	private TabView HILFHPLEPDP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023A8")]
	[Address(RVA = "0xE7260E", Offset = "0xE7260E", VA = "0xE7260E")]
	public void KKDMDEPPHMN(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023A9")]
	[Address(RVA = "0xE7261A", Offset = "0xE7261A", VA = "0xE7261A")]
	public bool LNLMDEDKBJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023AA")]
	[Address(RVA = "0xE72623", Offset = "0xE72623", VA = "0xE72623")]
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

	[Token(Token = "0x60023AB")]
	[Address(RVA = "0xE7271F", Offset = "0xE7271F", VA = "0xE7271F")]
	public void NFDKMEMAEJL()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int active = 0;
		gameObject.SetActive((byte)active != 0);
	}

	[SpecialName]
	[Token(Token = "0x60023AC")]
	[Address(RVA = "0xE7276F", Offset = "0xE7276F", VA = "0xE7276F")]
	public void PJHOEEAEBBF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023AD")]
	[Address(RVA = "0xE7277B", Offset = "0xE7277B", VA = "0xE7277B")]
	public void OHJGOJEMPGI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023AF")]
	[Address(RVA = "0xE72793", Offset = "0xE72793", VA = "0xE72793")]
	public void NIPOOOBMAAA(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023B0")]
	[Address(RVA = "0xE7279F", Offset = "0xE7279F", VA = "0xE7279F")]
	public bool JKDAOBAGAEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023B1")]
	[Address(RVA = "0xE727A8", Offset = "0xE727A8", VA = "0xE727A8")]
	public void NENHFDLOAHD(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023B3")]
	[Address(RVA = "0xE727C0", Offset = "0xE727C0", VA = "0xE727C0")]
	public RectTransform OPOMILKBLFM()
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

	[Token(Token = "0x60023B5")]
	[Address(RVA = "0xE728C8", Offset = "0xE728C8", VA = "0xE728C8")]
	public void DisableIfAllowed()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int active = 0;
		gameObject.SetActive((byte)active != 0);
	}

	[SpecialName]
	[Token(Token = "0x60023B6")]
	[Address(RVA = "0xE72918", Offset = "0xE72918", VA = "0xE72918")]
	private TabView PDLNPFDHCCN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023B8")]
	[Address(RVA = "0xE729B0", Offset = "0xE729B0", VA = "0xE729B0")]
	public void HINLCBFDALD(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023B9")]
	[Address(RVA = "0xE729BC", Offset = "0xE729BC", VA = "0xE729BC")]
	public bool CKFDKNHMCIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023BA")]
	[Address(RVA = "0xE729C5", Offset = "0xE729C5", VA = "0xE729C5")]
	private TabView CMLKOCIHIHB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60023BB")]
	[Address(RVA = "0xE72A54", Offset = "0xE72A54", VA = "0xE72A54")]
	public TabPage()
	{
	}

	[SpecialName]
	[Token(Token = "0x60023BC")]
	[Address(RVA = "0xE72A89", Offset = "0xE72A89", VA = "0xE72A89")]
	public void IENBALMHHHF(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023BD")]
	[Address(RVA = "0xE72A95", Offset = "0xE72A95", VA = "0xE72A95")]
	public RectTransform AGLKKOEBFKB()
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

	[Token(Token = "0x60023BE")]
	[Address(RVA = "0xE72B91", Offset = "0xE72B91", VA = "0xE72B91")]
	private void Update()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023BF")]
	[Address(RVA = "0xE7340B", Offset = "0xE7340B", VA = "0xE7340B")]
	public RectTransform GAIDBKMGOHP()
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

	[SpecialName]
	[Token(Token = "0x60023C0")]
	[Address(RVA = "0xE73507", Offset = "0xE73507", VA = "0xE73507")]
	public string FHPJKKIBJIE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023C1")]
	[Address(RVA = "0xE7350F", Offset = "0xE7350F", VA = "0xE7350F")]
	public void OBENDPCEOOH(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023C2")]
	[Address(RVA = "0xE7351B", Offset = "0xE7351B", VA = "0xE7351B")]
	private TabView LLNGIEHKKFN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023C3")]
	[Address(RVA = "0xE735AA", Offset = "0xE735AA", VA = "0xE735AA")]
	private TabView KMMALAPKPLI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60023C4")]
	[Address(RVA = "0xE73639", Offset = "0xE73639", VA = "0xE73639")]
	private void PFAIOHCALIK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023C5")]
	[Address(RVA = "0xE73FEC", Offset = "0xE73FEC", VA = "0xE73FEC")]
	public RectTransform GEEKCHKBCJB()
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

	[SpecialName]
	[Token(Token = "0x60023C6")]
	[Address(RVA = "0xE740E8", Offset = "0xE740E8", VA = "0xE740E8")]
	private CanvasGroup MAAFAHHEGPJ()
	{
		bool flag = default;
		TabView tabView = default;
		TabView tabView2 = default;
		List<> list = default;
		int num2 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				if ((object)tabView == null)
				{
				}
				TabItem[] oCIDGEOHBGC = tabView.OCIDGEOHBGC;
				if ((object)tabView2 == null)
				{
				}
				TabPage[] pages = tabView2.m_Pages;
				if (list == null)
				{
				}
				if (oCIDGEOHBGC == null)
				{
				}
				if (oCIDGEOHBGC.Length <= num2)
				{
					break;
				}
			}
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x60023C8")]
	[Address(RVA = "0xE7425A", Offset = "0xE7425A", VA = "0xE7425A")]
	public bool IADGLKAMGJP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023C9")]
	[Address(RVA = "0xE74263", Offset = "0xE74263", VA = "0xE74263")]
	public void IJIHGHLKBNB(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023CA")]
	[Address(RVA = "0xE7426F", Offset = "0xE7426F", VA = "0xE7426F")]
	public void LDNBNLCEKFJ(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023CB")]
	[Address(RVA = "0xE7427B", Offset = "0xE7427B", VA = "0xE7427B")]
	public string NDBLBGEAMMI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023CC")]
	[Address(RVA = "0xE74283", Offset = "0xE74283", VA = "0xE74283")]
	private CanvasGroup KJDCBECGLBO()
	{
		bool flag = default;
		TabView tabView = default;
		TabView tabView2 = default;
		List<> list = default;
		int num2 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				if ((object)tabView == null)
				{
				}
				TabItem[] oCIDGEOHBGC = tabView.OCIDGEOHBGC;
				if ((object)tabView2 == null)
				{
				}
				TabPage[] pages = tabView2.m_Pages;
				if (list == null)
				{
				}
				if (oCIDGEOHBGC == null)
				{
				}
				if (oCIDGEOHBGC.Length <= num2)
				{
					break;
				}
			}
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x60023CD")]
	[Address(RVA = "0xE74468", Offset = "0xE74468", VA = "0xE74468")]
	public string MDOOJEBDBCM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023D0")]
	[Address(RVA = "0xE74480", Offset = "0xE74480", VA = "0xE74480")]
	public void BHPOICDGEJL(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023D1")]
	[Address(RVA = "0xE73D40", Offset = "0xE73D40", VA = "0xE73D40")]
	private CanvasGroup IENGKDHKHFK()
	{
		bool flag = default;
		TabView tabView = default;
		TabView tabView2 = default;
		List<> list = default;
		int num2 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				if ((object)tabView == null)
				{
				}
				TabItem[] oCIDGEOHBGC = tabView.OCIDGEOHBGC;
				if ((object)tabView2 == null)
				{
				}
				TabPage[] pages = tabView2.m_Pages;
				if (list == null)
				{
				}
				if (oCIDGEOHBGC == null)
				{
				}
				if (oCIDGEOHBGC.Length <= num2)
				{
					break;
				}
			}
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x60023D2")]
	[Address(RVA = "0xE743D9", Offset = "0xE743D9", VA = "0xE743D9")]
	private TabView IINMNIILGDL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023D3")]
	[Address(RVA = "0xE7449C", Offset = "0xE7449C", VA = "0xE7449C")]
	public bool OKHNBBMALEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60023D4")]
	[Address(RVA = "0xE744A5", Offset = "0xE744A5", VA = "0xE744A5")]
	private void LCPAFGKNDHG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023D5")]
	[Address(RVA = "0xE74A3E", Offset = "0xE74A3E", VA = "0xE74A3E")]
	public string PCNLEKHMDEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023D6")]
	[Address(RVA = "0xE74A46", Offset = "0xE74A46", VA = "0xE74A46")]
	public bool NOLIJEPKKIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60023D7")]
	[Address(RVA = "0xE74A4F", Offset = "0xE74A4F", VA = "0xE74A4F")]
	public void HFGIAEOLBPA()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int active = 0;
		gameObject.SetActive((byte)active != 0);
	}

	[SpecialName]
	[Token(Token = "0x60023D8")]
	[Address(RVA = "0xE73BEA", Offset = "0xE73BEA", VA = "0xE73BEA")]
	private CanvasGroup AHHBBNPEMBH()
	{
		bool flag = default;
		TabView tabView = default;
		TabView tabView2 = default;
		List<> list = default;
		int num2 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				if ((object)tabView == null)
				{
				}
				TabItem[] oCIDGEOHBGC = tabView.OCIDGEOHBGC;
				if ((object)tabView2 == null)
				{
				}
				TabPage[] pages = tabView2.m_Pages;
				if (list == null)
				{
				}
				if (oCIDGEOHBGC == null)
				{
				}
				if (oCIDGEOHBGC.Length <= num2)
				{
					break;
				}
			}
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x60023D9")]
	[Address(RVA = "0xE74A9F", Offset = "0xE74A9F", VA = "0xE74A9F")]
	public void KKJMHPLFLJI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023DA")]
	[Address(RVA = "0xE73E96", Offset = "0xE73E96", VA = "0xE73E96")]
	private CanvasGroup MONNNDFJHBN()
	{
		bool flag = default;
		TabView tabView = default;
		TabView tabView2 = default;
		List<> list = default;
		int num2 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				if ((object)tabView == null)
				{
				}
				TabItem[] oCIDGEOHBGC = tabView.OCIDGEOHBGC;
				if ((object)tabView2 == null)
				{
				}
				TabPage[] pages = tabView2.m_Pages;
				if (list == null)
				{
				}
				if (oCIDGEOHBGC == null)
				{
				}
				if (oCIDGEOHBGC.Length <= num2)
				{
					break;
				}
			}
		}
		int num3 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x60023DB")]
	[Address(RVA = "0xE74AAB", Offset = "0xE74AAB", VA = "0xE74AAB")]
	public void IPEBGLELOFH(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023DD")]
	[Address(RVA = "0xE74AB7", Offset = "0xE74AB7", VA = "0xE74AB7")]
	public bool LMOEDMJCAKK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023DE")]
	[Address(RVA = "0xE74AC0", Offset = "0xE74AC0", VA = "0xE74AC0")]
	public ImageData JAJNIABDPNE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023E0")]
	[Address(RVA = "0xE74AC8", Offset = "0xE74AC8", VA = "0xE74AC8")]
	public ImageData AAOLIDHBGLE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023E1")]
	[Address(RVA = "0xE74AD0", Offset = "0xE74AD0", VA = "0xE74AD0")]
	public ImageData NMHODOGLHFI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023E2")]
	[Address(RVA = "0xE74AD8", Offset = "0xE74AD8", VA = "0xE74AD8")]
	public void GIADNOHOIND(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023E3")]
	[Address(RVA = "0xE74AE4", Offset = "0xE74AE4", VA = "0xE74AE4")]
	public bool JBHEBJDFAOF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023E4")]
	[Address(RVA = "0xE74AED", Offset = "0xE74AED", VA = "0xE74AED")]
	public void CJLBEJOMLNP(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023E5")]
	[Address(RVA = "0xE74AF9", Offset = "0xE74AF9", VA = "0xE74AF9")]
	public bool OEOLBLLJENJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023E6")]
	[Address(RVA = "0xE74B02", Offset = "0xE74B02", VA = "0xE74B02")]
	public void DHFLLEDGJID(ImageData PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023E7")]
	[Address(RVA = "0xE74B0E", Offset = "0xE74B0E", VA = "0xE74B0E")]
	public void JCLAIAINDKL(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023EB")]
	[Address(RVA = "0xE74B2C", Offset = "0xE74B2C", VA = "0xE74B2C")]
	public void KEKGGEPJJDC(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023EC")]
	[Address(RVA = "0xE74B38", Offset = "0xE74B38", VA = "0xE74B38")]
	public ImageData EEAHMLHONAC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60023EE")]
	[Address(RVA = "0xE74B4C", Offset = "0xE74B4C", VA = "0xE74B4C")]
	private void NBAIDJGNDPC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023EF")]
	[Address(RVA = "0xE750F1", Offset = "0xE750F1", VA = "0xE750F1")]
	public void MELOECHFFME(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023F0")]
	[Address(RVA = "0xE750FD", Offset = "0xE750FD", VA = "0xE750FD")]
	public void KIIPCLFBICD(string PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023F1")]
	[Address(RVA = "0xE75109", Offset = "0xE75109", VA = "0xE75109")]
	public ImageData LDIIDCBNEOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023F2")]
	[Address(RVA = "0xE75111", Offset = "0xE75111", VA = "0xE75111")]
	public bool BFKOCAECACD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023F3")]
	[Address(RVA = "0xE7511A", Offset = "0xE7511A", VA = "0xE7511A")]
	public bool KGJEFDPLADF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023F4")]
	[Address(RVA = "0xE75123", Offset = "0xE75123", VA = "0xE75123")]
	public void NGBHEFJCBPF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60023F5")]
	[Address(RVA = "0xE7512F", Offset = "0xE7512F", VA = "0xE7512F")]
	public RectTransform CGGMGOCJCED()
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

	[Token(Token = "0x60023F6")]
	[Address(RVA = "0xE7522B", Offset = "0xE7522B", VA = "0xE7522B")]
	private void LPLNAKGFEAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023F7")]
	[Address(RVA = "0xE757DC", Offset = "0xE757DC", VA = "0xE757DC")]
	public ImageData CFDKKBNHNCM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60023F8")]
	[Address(RVA = "0xE757E4", Offset = "0xE757E4", VA = "0xE757E4")]
	public void MKLBPIHNKCC(string PIABGLFGICC)
	{
	}
}
