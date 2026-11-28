using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x20000B4")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogSimpleList : MaterialDialog
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000421")]
	[SerializeField]
	private DialogTitleSection m_TitleSection;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000422")]
	[SerializeField]
	private VerticalScrollLayoutElement m_ListScrollLayoutElement;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000423")]
	private List<DialogSimpleOption> MHFPIGJCPHO;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000424")]
	private OptionDataList AFJECOFIFPN;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000425")]
	[SerializeField]
	private GameObject m_OptionTemplate;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000426")]
	private Action<int> HJLLAGDMEAK;

	[Token(Token = "0x17000152")]
	public DialogTitleSection FINCCEEBPLO
	{
		[Token(Token = "0x6001506")]
		[Address(RVA = "0xAB7F86", Offset = "0xAB7F86", VA = "0xAB7F86")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60014EE")]
		[Address(RVA = "0xAB5527", Offset = "0xAB5527", VA = "0xAB5527")]
		set
		{
		}
	}

	[Token(Token = "0x17000153")]
	public VerticalScrollLayoutElement AIFGBHONCGK
	{
		[Token(Token = "0x6001507")]
		[Address(RVA = "0xAB7F8E", Offset = "0xAB7F8E", VA = "0xAB7F8E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001501")]
		[Address(RVA = "0xAB7F4E", Offset = "0xAB7F4E", VA = "0xAB7F4E")]
		set
		{
		}
	}

	[Token(Token = "0x17000154")]
	public List<DialogSimpleOption> GKFJJJNDFBL
	{
		[Token(Token = "0x600150D")]
		[Address(RVA = "0xAB8198", Offset = "0xAB8198", VA = "0xAB8198")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000155")]
	public OptionDataList JPNEIFBOMHB
	{
		[Token(Token = "0x60014FF")]
		[Address(RVA = "0xAB7659", Offset = "0xAB7659", VA = "0xAB7659")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60014F8")]
		[Address(RVA = "0xAB633E", Offset = "0xAB633E", VA = "0xAB633E")]
		set
		{
		}
	}

	[Token(Token = "0x60014ED")]
	[Address(RVA = "0xAB549F", Offset = "0xAB549F", VA = "0xAB549F")]
	private void ICIMNHIFMBC()
	{
		int num = 0;
		if (!Input.GetKeyDown(KeyCode.None))
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60014EF")]
	[Address(RVA = "0xAB5533", Offset = "0xAB5533", VA = "0xAB5533")]
	public OptionDataList NPIGGGBAGBF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014F0")]
	[Address(RVA = "0xAB553B", Offset = "0xAB553B", VA = "0xAB553B")]
	public DialogTitleSection NKCODNBKIOA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014F1")]
	[Address(RVA = "0xAB5543", Offset = "0xAB5543", VA = "0xAB5543")]
	public void DENGJFOCODH(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014F2")]
	[Address(RVA = "0xAB554F", Offset = "0xAB554F", VA = "0xAB554F")]
	public void EDBPLNHNNLK(OptionDataList PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014F3")]
	[Address(RVA = "0xAB555B", Offset = "0xAB555B", VA = "0xAB555B")]
	public VerticalScrollLayoutElement JEOJIHOBIMJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014F4")]
	[Address(RVA = "0xAB5563", Offset = "0xAB5563", VA = "0xAB5563")]
	public void DEDEGOFOPMK(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014F5")]
	[Address(RVA = "0xAB631E", Offset = "0xAB631E", VA = "0xAB631E")]
	public DialogTitleSection MBJNIJPDKAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014F6")]
	[Address(RVA = "0xAB6326", Offset = "0xAB6326", VA = "0xAB6326")]
	public void HAPNJBFBCKD(OptionDataList PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014F7")]
	[Address(RVA = "0xAB6332", Offset = "0xAB6332", VA = "0xAB6332")]
	public void CJJLKNAKGBI(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60014F9")]
	[Address(RVA = "0xAB634A", Offset = "0xAB634A", VA = "0xAB634A")]
	public OptionDataList MBFGAHLMLIE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014FA")]
	[Address(RVA = "0xAB6352", Offset = "0xAB6352", VA = "0xAB6352")]
	public void KNLEHPANKKF(OptionData POHHONDPJEJ)
	{
		List<OptionData> list = default;
		if (list == null)
		{
		}
		if (list == null)
		{
		}
		List<OptionData> list2 = default;
		if (list2 != null)
		{
		}
	}

	[Token(Token = "0x60014FB")]
	[Address(RVA = "0xAB6C4F", Offset = "0xAB6C4F", VA = "0xAB6C4F")]
	private void KLMIHHOOLKK(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014FC")]
	[Address(RVA = "0xAB745F", Offset = "0xAB745F", VA = "0xAB745F")]
	public void MGOGCGNGNFC(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60014FD")]
	[Address(RVA = "0xAB7558", Offset = "0xAB7558", VA = "0xAB7558")]
	public VerticalScrollLayoutElement CCCJNMFJPCN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60014FE")]
	[Address(RVA = "0xAB7560", Offset = "0xAB7560", VA = "0xAB7560")]
	public void OnItemClick(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001500")]
	[Address(RVA = "0xAB7661", Offset = "0xAB7661", VA = "0xAB7661")]
	public void AddItem(OptionData POHHONDPJEJ)
	{
		List<OptionData> list = default;
		if (list == null)
		{
		}
		if (list == null)
		{
		}
		List<OptionData> list2 = default;
		if (list2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001502")]
	[Address(RVA = "0xAB7F5A", Offset = "0xAB7F5A", VA = "0xAB7F5A")]
	public List<DialogSimpleOption> LDAAJNJAIAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001503")]
	[Address(RVA = "0xAB7F62", Offset = "0xAB7F62", VA = "0xAB7F62")]
	public void NGFGKLDPAHK(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001504")]
	[Address(RVA = "0xAB7F6E", Offset = "0xAB7F6E", VA = "0xAB7F6E")]
	public void MDCBHKJFJPI(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001505")]
	[Address(RVA = "0xAB7F7A", Offset = "0xAB7F7A", VA = "0xAB7F7A")]
	public void KIMACHGLOPJ(OptionDataList PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001508")]
	[Address(RVA = "0xAB6439", Offset = "0xAB6439", VA = "0xAB6439")]
	private void JKBFHEFPBDK(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001509")]
	[Address(RVA = "0xAB7F96", Offset = "0xAB7F96", VA = "0xAB7F96")]
	public void ICAONOECAIA(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600150A")]
	[Address(RVA = "0xAB808F", Offset = "0xAB808F", VA = "0xAB808F")]
	public VerticalScrollLayoutElement JOHIDMIIAKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600150B")]
	[Address(RVA = "0xAB8097", Offset = "0xAB8097", VA = "0xAB8097")]
	public VerticalScrollLayoutElement GCBGGHCIHIF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600150C")]
	[Address(RVA = "0xAB809F", Offset = "0xAB809F", VA = "0xAB809F")]
	public void LCGKBFFIKNI(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600150E")]
	[Address(RVA = "0xAB81A0", Offset = "0xAB81A0", VA = "0xAB81A0")]
	public List<DialogSimpleOption> IPCNMEBEGCH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600150F")]
	[Address(RVA = "0xAB81A8", Offset = "0xAB81A8", VA = "0xAB81A8")]
	public void CANMADAKDMG(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001510")]
	[Address(RVA = "0xAB874B", Offset = "0xAB874B", VA = "0xAB874B")]
	public void LMONDNNHBCL(OptionDataList PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001511")]
	[Address(RVA = "0xAB8757", Offset = "0xAB8757", VA = "0xAB8757")]
	public VerticalScrollLayoutElement BKIAOLLJMGN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001512")]
	[Address(RVA = "0xAB5B0E", Offset = "0xAB5B0E", VA = "0xAB5B0E")]
	private void EIBPHABMJOC(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001513")]
	[Address(RVA = "0xAB875F", Offset = "0xAB875F", VA = "0xAB875F")]
	private void BGCJLFODJDG()
	{
		int num = 0;
		if (!Input.GetKeyDown(KeyCode.None))
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001514")]
	[Address(RVA = "0xAB87E7", Offset = "0xAB87E7", VA = "0xAB87E7")]
	public OptionDataList MHGAMAOGICD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001515")]
	[Address(RVA = "0xAB87EF", Offset = "0xAB87EF", VA = "0xAB87EF")]
	public void LJGCLPOEMCE(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001516")]
	[Address(RVA = "0xAA1AF2", Offset = "0xAA1AF2", VA = "0xAA1AF2")]
	public void Initialize(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001517")]
	[Address(RVA = "0xAB87FB", Offset = "0xAB87FB", VA = "0xAB87FB")]
	private void GDHBOADODJP()
	{
		int num = 0;
		if (!Input.GetKeyDown(KeyCode.None))
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001518")]
	[Address(RVA = "0xAB8883", Offset = "0xAB8883", VA = "0xAB8883")]
	public void FFBIHAACCFM(OptionDataList PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001519")]
	[Address(RVA = "0xAB888F", Offset = "0xAB888F", VA = "0xAB888F")]
	public void MDECLGDIAAE(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600151A")]
	[Address(RVA = "0xAB889B", Offset = "0xAB889B", VA = "0xAB889B")]
	public DialogTitleSection EMPHPKGMFKP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600151B")]
	[Address(RVA = "0xAB88A3", Offset = "0xAB88A3", VA = "0xAB88A3")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600151C")]
	[Address(RVA = "0xAB8915", Offset = "0xAB8915", VA = "0xAB8915")]
	private void Update()
	{
		int num = 0;
		if (!Input.GetKeyDown(KeyCode.None))
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600151D")]
	[Address(RVA = "0xAB899D", Offset = "0xAB899D", VA = "0xAB899D")]
	public void POFIOPDLJJF(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600151E")]
	[Address(RVA = "0xAB89A9", Offset = "0xAB89A9", VA = "0xAB89A9")]
	public void MPNGHBNIJNE(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600151F")]
	[Address(RVA = "0xAB89B5", Offset = "0xAB89B5", VA = "0xAB89B5")]
	public List<DialogSimpleOption> ODFCHGDHFEG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001520")]
	[Address(RVA = "0xAB89BD", Offset = "0xAB89BD", VA = "0xAB89BD")]
	public void NNLNAKIJHNP(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001521")]
	[Address(RVA = "0xAB8F21", Offset = "0xAB8F21", VA = "0xAB8F21")]
	public void ClearItems()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001522")]
	[Address(RVA = "0xAB9099", Offset = "0xAB9099", VA = "0xAB9099")]
	public DialogTitleSection EIGJJAEBPPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001523")]
	[Address(RVA = "0xAB7748", Offset = "0xAB7748", VA = "0xAB7748")]
	private void AJCOGEOACGC(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001524")]
	[Address(RVA = "0xAB90A1", Offset = "0xAB90A1", VA = "0xAB90A1")]
	public void GAEJCPNOBHJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001525")]
	[Address(RVA = "0xAB9216", Offset = "0xAB9216", VA = "0xAB9216")]
	public void KBNFHGFHNBI(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001526")]
	[Address(RVA = "0xAB9222", Offset = "0xAB9222", VA = "0xAB9222")]
	public DialogSimpleList()
	{
		int num = 0;
	}

	[Token(Token = "0x6001527")]
	[Address(RVA = "0xAB9291", Offset = "0xAB9291", VA = "0xAB9291")]
	private void KHJAHNNHKBE()
	{
		int num = 0;
		if (!Input.GetKeyDown(KeyCode.None))
		{
		}
	}

	[Token(Token = "0x6001528")]
	[Address(RVA = "0xAA67FB", Offset = "0xAA67FB", VA = "0xAA67FB")]
	public void PHCNGDPMNDO(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
