using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000B0")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogRadioList : MaterialDialog
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400040C")]
	[SerializeField]
	private DialogTitleSection m_TitleSection;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400040D")]
	[SerializeField]
	private DialogButtonSection m_ButtonSection;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400040E")]
	[SerializeField]
	private VerticalScrollLayoutElement m_ListScrollLayoutElement;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400040F")]
	[SerializeField]
	private ToggleGroup m_ToggleGroup;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000410")]
	private List<DialogRadioOption> MHFPIGJCPHO;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000411")]
	private int KJCJDCKPCEB;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000412")]
	private string[] PCFMEFFOOPK;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000413")]
	private Action<int> DCHNDDOJBPL;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000414")]
	[SerializeField]
	private GameObject m_OptionTemplate;

	[Token(Token = "0x1700013F")]
	public DialogTitleSection FINCCEEBPLO
	{
		[Token(Token = "0x60012FD")]
		[Address(RVA = "0xAB0858", Offset = "0xAB0858", VA = "0xAB0858")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60012E9")]
		[Address(RVA = "0xAAFA16", Offset = "0xAAFA16", VA = "0xAAFA16")]
		set
		{
		}
	}

	[Token(Token = "0x17000140")]
	public DialogButtonSection GOELHPOBBBH
	{
		[Token(Token = "0x6001315")]
		[Address(RVA = "0xAB13FB", Offset = "0xAB13FB", VA = "0xAB13FB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600134C")]
		[Address(RVA = "0xAB3E21", Offset = "0xAB3E21", VA = "0xAB3E21")]
		set
		{
		}
	}

	[Token(Token = "0x17000141")]
	public VerticalScrollLayoutElement AIFGBHONCGK
	{
		[Token(Token = "0x60012DE")]
		[Address(RVA = "0xAAE92A", Offset = "0xAAE92A", VA = "0xAAE92A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600134D")]
		[Address(RVA = "0xAB3E2D", Offset = "0xAB3E2D", VA = "0xAB3E2D")]
		set
		{
		}
	}

	[Token(Token = "0x17000142")]
	public ToggleGroup KHACMEJIBJO
	{
		[Token(Token = "0x6001314")]
		[Address(RVA = "0xAB13F3", Offset = "0xAB13F3", VA = "0xAB13F3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60012E8")]
		[Address(RVA = "0xAAFA0A", Offset = "0xAAFA0A", VA = "0xAAFA0A")]
		set
		{
		}
	}

	[Token(Token = "0x17000143")]
	public List<DialogRadioOption> GKFJJJNDFBL
	{
		[Token(Token = "0x60012DB")]
		[Address(RVA = "0xAAE8AC", Offset = "0xAAE8AC", VA = "0xAAE8AC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000144")]
	public int NNCHDHGDNHM
	{
		[Token(Token = "0x6001356")]
		[Address(RVA = "0xAB461D", Offset = "0xAB461D", VA = "0xAB461D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000145")]
	public string[] AJBGHMCBAEN
	{
		[Token(Token = "0x600131C")]
		[Address(RVA = "0xAB1F57", Offset = "0xAB1F57", VA = "0xAB1F57")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600132C")]
		[Address(RVA = "0xAB2E67", Offset = "0xAB2E67", VA = "0xAB2E67")]
		set
		{
		}
	}

	[Token(Token = "0x17000146")]
	public Action<int> DHIBNJGHGPP
	{
		[Token(Token = "0x600131A")]
		[Address(RVA = "0xAB1F47", Offset = "0xAB1F47", VA = "0xAB1F47")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600130C")]
		[Address(RVA = "0xAB0DD5", Offset = "0xAB0DD5", VA = "0xAB0DD5")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60012D6")]
	[Address(RVA = "0xAADE40", Offset = "0xAADE40", VA = "0xAADE40")]
	public DialogButtonSection GEKAONBMKII()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012D7")]
	[Address(RVA = "0xAADE48", Offset = "0xAADE48", VA = "0xAADE48")]
	public ToggleGroup FJLNEPBOIBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012D8")]
	[Address(RVA = "0xAADE50", Offset = "0xAADE50", VA = "0xAADE50")]
	public void PHCNGDPMNDO(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012D9")]
	[Address(RVA = "0xAAE898", Offset = "0xAAE898", VA = "0xAAE898")]
	public void JCAJMBLDHKL(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012DA")]
	[Address(RVA = "0xAAE8A4", Offset = "0xAAE8A4", VA = "0xAAE8A4")]
	public ToggleGroup HKIAABPAHJO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012DC")]
	[Address(RVA = "0xAAE8B4", Offset = "0xAAE8B4", VA = "0xAAE8B4")]
	public void JCKIHAINPMK(DialogButtonSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60012DD")]
	[Address(RVA = "0xAAE8C0", Offset = "0xAAE8C0", VA = "0xAAE8C0")]
	public void JNOFLIAHKBA()
	{
	}

	[SpecialName]
	[Token(Token = "0x60012DF")]
	[Address(RVA = "0xAAE932", Offset = "0xAAE932", VA = "0xAAE932")]
	public VerticalScrollLayoutElement FMKOINEJGID()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012E0")]
	[Address(RVA = "0xAAE93A", Offset = "0xAAE93A", VA = "0xAAE93A")]
	public void AAJNMNDEIIA(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012E1")]
	[Address(RVA = "0xAAEDE9", Offset = "0xAAEDE9", VA = "0xAAEDE9")]
	public VerticalScrollLayoutElement MBHHBEOOMDF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012E2")]
	[Address(RVA = "0xAAEDF1", Offset = "0xAAEDF1", VA = "0xAAEDF1")]
	public void AffirmativeButtonClicked()
	{
	}

	[Token(Token = "0x60012E3")]
	[Address(RVA = "0xAAEE5B", Offset = "0xAAEE5B", VA = "0xAAEE5B")]
	public void FKEEOCBCHML(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012E4")]
	[Address(RVA = "0xAAEF63", Offset = "0xAAEF63", VA = "0xAAEF63")]
	public ToggleGroup FIEFOILOCDI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012E5")]
	[Address(RVA = "0xAAEF6B", Offset = "0xAAEF6B", VA = "0xAAEF6B")]
	public string[] INHBNJPKPPC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012E6")]
	[Address(RVA = "0xAAEF73", Offset = "0xAAEF73", VA = "0xAAEF73")]
	private DialogRadioOption JJBKHMBPPHF(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012E7")]
	[Address(RVA = "0xAAF900", Offset = "0xAAF900", VA = "0xAAF900")]
	public void BIIMEHBNIIM(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012EA")]
	[Address(RVA = "0xAAFA22", Offset = "0xAAFA22", VA = "0xAAFA22")]
	public void AINALAFHLLA(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012EB")]
	[Address(RVA = "0xAB0463", Offset = "0xAB0463", VA = "0xAB0463")]
	public VerticalScrollLayoutElement MIOHONHPHFG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012EC")]
	[Address(RVA = "0xAB046B", Offset = "0xAB046B", VA = "0xAB046B")]
	public Action<int> CICNPPCAAHB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012ED")]
	[Address(RVA = "0xAB0473", Offset = "0xAB0473", VA = "0xAB0473")]
	public DialogTitleSection CJIDENKMGLE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012EE")]
	[Address(RVA = "0xAB047B", Offset = "0xAB047B", VA = "0xAB047B")]
	public List<DialogRadioOption> MAEBDGMKGII()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012EF")]
	[Address(RVA = "0xAB0483", Offset = "0xAB0483", VA = "0xAB0483")]
	public void FKNPKDNGMPJ(DialogButtonSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012F0")]
	[Address(RVA = "0xAB048F", Offset = "0xAB048F", VA = "0xAB048F")]
	public void PIHGBEAHALP(ToggleGroup PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012F1")]
	[Address(RVA = "0xAB049B", Offset = "0xAB049B", VA = "0xAB049B")]
	public ToggleGroup EBFGAGALJKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012F2")]
	[Address(RVA = "0xAB04A3", Offset = "0xAB04A3", VA = "0xAB04A3")]
	public Action<int> MLAPKAIILPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012F3")]
	[Address(RVA = "0xAB04AB", Offset = "0xAB04AB", VA = "0xAB04AB")]
	public void MOPLICKBMDH(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012F4")]
	[Address(RVA = "0xAB05B5", Offset = "0xAB05B5", VA = "0xAB05B5")]
	public void HCBEHGJCIJL(Action<int> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60012F5")]
	[Address(RVA = "0xAB05C1", Offset = "0xAB05C1", VA = "0xAB05C1")]
	public void DismissiveButtonClicked()
	{
	}

	[SpecialName]
	[Token(Token = "0x60012F6")]
	[Address(RVA = "0xAB0616", Offset = "0xAB0616", VA = "0xAB0616")]
	public void GKKGGPEFFII(ToggleGroup PIABGLFGICC)
	{
	}

	[Token(Token = "0x60012F7")]
	[Address(RVA = "0xAB0622", Offset = "0xAB0622", VA = "0xAB0622")]
	public void DBFJPIPOILI(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012F8")]
	[Address(RVA = "0xAB072A", Offset = "0xAB072A", VA = "0xAB072A")]
	public DialogTitleSection CBCOMBOFANE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012F9")]
	[Address(RVA = "0xAB0732", Offset = "0xAB0732", VA = "0xAB0732")]
	public void EOIKJOGJPGD(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x60012FA")]
	[Address(RVA = "0xAB073E", Offset = "0xAB073E", VA = "0xAB073E")]
	public void OnItemClick(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012FB")]
	[Address(RVA = "0xAB0840", Offset = "0xAB0840", VA = "0xAB0840")]
	public void DOBLAHACCAJ(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012FC")]
	[Address(RVA = "0xAB084C", Offset = "0xAB084C", VA = "0xAB084C")]
	public void NGFGKLDPAHK(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012FE")]
	[Address(RVA = "0xAB0860", Offset = "0xAB0860", VA = "0xAB0860")]
	public void ONIDPKPBJAP(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60012FF")]
	[Address(RVA = "0xAB086C", Offset = "0xAB086C", VA = "0xAB086C")]
	public void BBFDCGPHMAF()
	{
	}

	[Token(Token = "0x6001300")]
	[Address(RVA = "0xAAE2FF", Offset = "0xAAE2FF", VA = "0xAAE2FF")]
	private DialogRadioOption AMHJFELNLEO(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001301")]
	[Address(RVA = "0xAB0B69", Offset = "0xAB0B69", VA = "0xAB0B69")]
	public ToggleGroup HHMKCHLMOBA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001302")]
	[Address(RVA = "0xAB0B71", Offset = "0xAB0B71", VA = "0xAB0B71")]
	private void OnEnable()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001303")]
	[Address(RVA = "0xAB0BE3", Offset = "0xAB0BE3", VA = "0xAB0BE3")]
	private void LJBFNACEDAI()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001304")]
	[Address(RVA = "0xAB0D27", Offset = "0xAB0D27", VA = "0xAB0D27")]
	public void FOLIIHPJGOC(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001305")]
	[Address(RVA = "0xAB0D33", Offset = "0xAB0D33", VA = "0xAB0D33")]
	public void FCGLIILHPBH(ToggleGroup PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001306")]
	[Address(RVA = "0xAB0CD2", Offset = "0xAB0CD2", VA = "0xAB0CD2")]
	public void CKABLPLOJKD()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001307")]
	[Address(RVA = "0xAB0D3F", Offset = "0xAB0D3F", VA = "0xAB0D3F")]
	public string[] DGMADCKECID()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001308")]
	[Address(RVA = "0xAB0D47", Offset = "0xAB0D47", VA = "0xAB0D47")]
	public void HAGJPILHKAJ(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001309")]
	[Address(RVA = "0xAB0D53", Offset = "0xAB0D53", VA = "0xAB0D53")]
	private void JEONGLPIAEK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600130A")]
	[Address(RVA = "0xAB0DC5", Offset = "0xAB0DC5", VA = "0xAB0DC5")]
	public DialogButtonSection NGFLNFJFNAM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600130B")]
	[Address(RVA = "0xAB0DCD", Offset = "0xAB0DCD", VA = "0xAB0DCD")]
	public VerticalScrollLayoutElement BCMEFOPNEOC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600130D")]
	[Address(RVA = "0xAB0DE1", Offset = "0xAB0DE1", VA = "0xAB0DE1")]
	public string[] KLHDAMIIBIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600130E")]
	[Address(RVA = "0xAB0DE9", Offset = "0xAB0DE9", VA = "0xAB0DE9")]
	public ToggleGroup GGBMJLEGAFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600130F")]
	[Address(RVA = "0xAB0DF1", Offset = "0xAB0DF1", VA = "0xAB0DF1")]
	private void JCGDCINBEAG()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001310")]
	[Address(RVA = "0xAB0F35", Offset = "0xAB0F35", VA = "0xAB0F35")]
	public int GDBKDCPIMDH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001311")]
	[Address(RVA = "0xAB0F3D", Offset = "0xAB0F3D", VA = "0xAB0F3D")]
	public void FKPPMEBMHBP(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001312")]
	[Address(RVA = "0xAB0F49", Offset = "0xAB0F49", VA = "0xAB0F49")]
	public void NHFDPPKKOOK(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001313")]
	[Address(RVA = "0xAB13EB", Offset = "0xAB13EB", VA = "0xAB13EB")]
	public List<DialogRadioOption> HBPGMCENJOH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001316")]
	[Address(RVA = "0xAB1403", Offset = "0xAB1403", VA = "0xAB1403")]
	public DialogTitleSection OFHOFJCONFI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001317")]
	[Address(RVA = "0xAB140B", Offset = "0xAB140B", VA = "0xAB140B")]
	public void PILBFJBMINF(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001318")]
	[Address(RVA = "0xAB1E4C", Offset = "0xAB1E4C", VA = "0xAB1E4C")]
	private void CCFDABALNAJ()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001319")]
	[Address(RVA = "0xAB1F3B", Offset = "0xAB1F3B", VA = "0xAB1F3B")]
	public void EAJACHFDOKJ(ToggleGroup PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600131B")]
	[Address(RVA = "0xAB1F4F", Offset = "0xAB1F4F", VA = "0xAB1F4F")]
	public Action<int> LCDEILIBBPM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600131D")]
	[Address(RVA = "0xAB1F5F", Offset = "0xAB1F5F", VA = "0xAB1F5F")]
	public void MPCJCGKBHMB()
	{
	}

	[SpecialName]
	[Token(Token = "0x600131E")]
	[Address(RVA = "0xAB1FC9", Offset = "0xAB1FC9", VA = "0xAB1FC9")]
	public void ILEFIBCKBLP(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600131F")]
	[Address(RVA = "0xAB1FD5", Offset = "0xAB1FD5", VA = "0xAB1FD5")]
	public void JEBDHJKFJHH(DialogButtonSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001320")]
	[Address(RVA = "0xAB1FE1", Offset = "0xAB1FE1", VA = "0xAB1FE1")]
	public string[] NENICIONFLH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001321")]
	[Address(RVA = "0xAB1FE9", Offset = "0xAB1FE9", VA = "0xAB1FE9")]
	public void ACANKEMCBAN()
	{
	}

	[Token(Token = "0x6001322")]
	[Address(RVA = "0xAB203E", Offset = "0xAB203E", VA = "0xAB203E")]
	public void MHABIEEGEJO(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001323")]
	[Address(RVA = "0xAB2146", Offset = "0xAB2146", VA = "0xAB2146")]
	private DialogRadioOption NEAKMHIODDB(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001324")]
	[Address(RVA = "0xAB2839", Offset = "0xAB2839", VA = "0xAB2839")]
	public void DOFIPMOPNCP(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001325")]
	[Address(RVA = "0xAB2CE6", Offset = "0xAB2CE6", VA = "0xAB2CE6")]
	public DialogButtonSection FKNMLINIOCP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001326")]
	[Address(RVA = "0xAB2CEE", Offset = "0xAB2CEE", VA = "0xAB2CEE")]
	public ToggleGroup BGNLDOKECJJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001327")]
	[Address(RVA = "0xAB2CF6", Offset = "0xAB2CF6", VA = "0xAB2CF6")]
	public void CPHDNCAIBML()
	{
	}

	[Token(Token = "0x6001328")]
	[Address(RVA = "0xAB2D4B", Offset = "0xAB2D4B", VA = "0xAB2D4B")]
	public void NAALMMCPGEH(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001329")]
	[Address(RVA = "0xAB2E4B", Offset = "0xAB2E4B", VA = "0xAB2E4B")]
	public ToggleGroup LLCBFGKDBIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600132A")]
	[Address(RVA = "0xAB2E53", Offset = "0xAB2E53", VA = "0xAB2E53")]
	public void CGJOAMLAFOH(ToggleGroup PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600132B")]
	[Address(RVA = "0xAB2E5F", Offset = "0xAB2E5F", VA = "0xAB2E5F")]
	public VerticalScrollLayoutElement BDPCKAKHFPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600132D")]
	[Address(RVA = "0xAB2E73", Offset = "0xAB2E73", VA = "0xAB2E73")]
	public List<DialogRadioOption> IAAMOFMMLPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600132E")]
	[Address(RVA = "0xAB0EE0", Offset = "0xAB0EE0", VA = "0xAB0EE0")]
	public void KCOLLCFFGHI()
	{
	}

	[SpecialName]
	[Token(Token = "0x600132F")]
	[Address(RVA = "0xAB2E7B", Offset = "0xAB2E7B", VA = "0xAB2E7B")]
	public int EBKABLHFNMJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001330")]
	[Address(RVA = "0xAB2E83", Offset = "0xAB2E83", VA = "0xAB2E83")]
	public DialogButtonSection MENPOCECLOA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001331")]
	[Address(RVA = "0xAB2E8B", Offset = "0xAB2E8B", VA = "0xAB2E8B")]
	public void JDFOBGKLJHP(string[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001332")]
	[Address(RVA = "0xAB2E97", Offset = "0xAB2E97", VA = "0xAB2E97")]
	public void PCIEMCKPGNM(ToggleGroup PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001333")]
	[Address(RVA = "0xAB2EA3", Offset = "0xAB2EA3", VA = "0xAB2EA3")]
	public void BBBHOOBJNED(Action<int> PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001334")]
	[Address(RVA = "0xAB2EAF", Offset = "0xAB2EAF", VA = "0xAB2EAF")]
	public void AOIGPALOBMO(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001335")]
	[Address(RVA = "0xAB335A", Offset = "0xAB335A", VA = "0xAB335A")]
	public void PCGGJEPDDKD()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001336")]
	[Address(RVA = "0xAB33C4", Offset = "0xAB33C4", VA = "0xAB33C4")]
	public string[] EFEJBEGLFCN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001337")]
	[Address(RVA = "0xAB33CC", Offset = "0xAB33CC", VA = "0xAB33CC")]
	public int HKLLENJEBFP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001338")]
	[Address(RVA = "0xAB33D4", Offset = "0xAB33D4", VA = "0xAB33D4")]
	public void AHHCFEILAOJ(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001339")]
	[Address(RVA = "0xAB34D6", Offset = "0xAB34D6", VA = "0xAB34D6")]
	public VerticalScrollLayoutElement HIGDDHCCKEI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600133A")]
	[Address(RVA = "0xAB34DE", Offset = "0xAB34DE", VA = "0xAB34DE")]
	public void FAAIPHLPGMC(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600133B")]
	[Address(RVA = "0xAB34EA", Offset = "0xAB34EA", VA = "0xAB34EA")]
	public List<DialogRadioOption> DBLIPFMPACM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600133C")]
	[Address(RVA = "0xAB34F2", Offset = "0xAB34F2", VA = "0xAB34F2")]
	public void LMDGJICKHGF(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600133D")]
	[Address(RVA = "0xAB35F4", Offset = "0xAB35F4", VA = "0xAB35F4")]
	public void CDIMJMBBGDN(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600133E")]
	[Address(RVA = "0xAB3600", Offset = "0xAB3600", VA = "0xAB3600")]
	public void AIIMLILJOFN(Action<int> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600133F")]
	[Address(RVA = "0xAB360C", Offset = "0xAB360C", VA = "0xAB360C")]
	public DialogTitleSection EGLEDHGDCEG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001340")]
	[Address(RVA = "0xAAFEC4", Offset = "0xAAFEC4", VA = "0xAAFEC4")]
	private DialogRadioOption CLHMHHOFHLM(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001341")]
	[Address(RVA = "0xAB38BC", Offset = "0xAB38BC", VA = "0xAB38BC")]
	public VerticalScrollLayoutElement AHIIDEBMFPM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001342")]
	[Address(RVA = "0xAB38C4", Offset = "0xAB38C4", VA = "0xAB38C4")]
	public void JLHPIMOMJJE()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001343")]
	[Address(RVA = "0xAB392E", Offset = "0xAB392E", VA = "0xAB392E")]
	public void BOAGOGMHDGL(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001344")]
	[Address(RVA = "0xAB393A", Offset = "0xAB393A", VA = "0xAB393A")]
	public void AMOMKFNOKIF(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001345")]
	[Address(RVA = "0xAB3946", Offset = "0xAB3946", VA = "0xAB3946")]
	public List<DialogRadioOption> FEOJDBIBGJC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001346")]
	[Address(RVA = "0xAB394E", Offset = "0xAB394E", VA = "0xAB394E")]
	private void HHMLBNDKNHK()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001347")]
	[Address(RVA = "0xAB3A3D", Offset = "0xAB3A3D", VA = "0xAB3A3D")]
	public void DFLIPBDIHBC(DialogButtonSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001348")]
	[Address(RVA = "0xAB3A49", Offset = "0xAB3A49", VA = "0xAB3A49")]
	public void PJAGDGCICPE(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001349")]
	[Address(RVA = "0xAB18B3", Offset = "0xAB18B3", VA = "0xAB18B3")]
	private DialogRadioOption JFBPDDLOBNF(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600134A")]
	[Address(RVA = "0xAB3DA3", Offset = "0xAB3DA3", VA = "0xAB3DA3")]
	public void FODAMFANCBM(ToggleGroup PIABGLFGICC)
	{
	}

	[Token(Token = "0x600134B")]
	[Address(RVA = "0xAB3DAF", Offset = "0xAB3DAF", VA = "0xAB3DAF")]
	private void MBPFDJKGNMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600134E")]
	[Address(RVA = "0xAB3E39", Offset = "0xAB3E39", VA = "0xAB3E39")]
	public void MPOLABKFALI(DialogButtonSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600134F")]
	[Address(RVA = "0xAB3E45", Offset = "0xAB3E45", VA = "0xAB3E45")]
	public Action<int> LHNMNMJBFDJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001350")]
	[Address(RVA = "0xAB3E4D", Offset = "0xAB3E4D", VA = "0xAB3E4D")]
	public ToggleGroup IDJLHNKBDDF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001351")]
	[Address(RVA = "0xAB3E55", Offset = "0xAB3E55", VA = "0xAB3E55")]
	private void LCPAFGKNDHG()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[Token(Token = "0x6001352")]
	[Address(RVA = "0xAB3F44", Offset = "0xAB3F44", VA = "0xAB3F44")]
	private void DPONKCMDGLB()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[Token(Token = "0x6001353")]
	[Address(RVA = "0xAA38B2", Offset = "0xAA38B2", VA = "0xAA38B2")]
	public void Initialize(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001354")]
	[Address(RVA = "0xAB45C0", Offset = "0xAB45C0", VA = "0xAB45C0")]
	public void MPMKJMBHKEK()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001355")]
	[Address(RVA = "0xAB4615", Offset = "0xAB4615", VA = "0xAB4615")]
	public ToggleGroup GOMHIJPPEAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001357")]
	[Address(RVA = "0xAB4625", Offset = "0xAB4625", VA = "0xAB4625")]
	private void OFPOGKHELLJ()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[Token(Token = "0x6001358")]
	[Address(RVA = "0xAB4714", Offset = "0xAB4714", VA = "0xAB4714")]
	private void Update()
	{
		while (true)
		{
			int num = 0;
			if (!Input.GetKeyDown(KeyCode.None))
			{
				int num2 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					break;
				}
				int num3 = 0;
				if (Input.GetKeyDown(KeyCode.None))
				{
					/*Error: End of method reached without returning.*/;
				}
				continue;
			}
			break;
		}
	}

	[Token(Token = "0x6001359")]
	[Address(RVA = "0xAB4803", Offset = "0xAB4803", VA = "0xAB4803")]
	public DialogRadioList()
	{
	}

	[SpecialName]
	[Token(Token = "0x600135A")]
	[Address(RVA = "0xAB4829", Offset = "0xAB4829", VA = "0xAB4829")]
	public ToggleGroup NAKIACDOPOO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600135B")]
	[Address(RVA = "0xAB4033", Offset = "0xAB4033", VA = "0xAB4033")]
	private DialogRadioOption AJCOGEOACGC(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600135C")]
	[Address(RVA = "0xAB4839", Offset = "0xAB4839", VA = "0xAB4839")]
	public void NHHKGDNBKPD(string[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600135D")]
	[Address(RVA = "0xAB4845", Offset = "0xAB4845", VA = "0xAB4845")]
	public void BBGDMAPGCCH(ToggleGroup PIABGLFGICC)
	{
	}
}
