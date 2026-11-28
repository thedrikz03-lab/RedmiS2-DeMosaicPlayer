using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x20000AA")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogCheckboxList : MaterialDialog
{
	[Token(Token = "0x20000AB")]
	public delegate void IOIBLPCJHKE(int KCIHEMIHHGN);

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40003F2")]
	[SerializeField]
	private DialogTitleSection m_TitleSection;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003F3")]
	[SerializeField]
	private DialogButtonSection m_ButtonSection;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40003F4")]
	[SerializeField]
	private VerticalScrollLayoutElement m_ListScrollLayoutElement;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003F5")]
	private List<DialogCheckboxOption> MHFPIGJCPHO;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40003F6")]
	private bool[] KMBNLGOCFDC;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003F7")]
	private string[] PCFMEFFOOPK;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40003F8")]
	private Action<bool[]> DCHNDDOJBPL;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40003F9")]
	[SerializeField]
	private GameObject m_OptionTemplate;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40003FA")]
	public IOIBLPCJHKE onOptionSelected;

	[Token(Token = "0x17000129")]
	public DialogTitleSection FINCCEEBPLO
	{
		[Token(Token = "0x60010CF")]
		[Address(RVA = "0xA93D0A", Offset = "0xA93D0A", VA = "0xA93D0A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60010C2")]
		[Address(RVA = "0xA933AF", Offset = "0xA933AF", VA = "0xA933AF")]
		set
		{
		}
	}

	[Token(Token = "0x1700012A")]
	public DialogButtonSection GOELHPOBBBH
	{
		[Token(Token = "0x60010B9")]
		[Address(RVA = "0xA92534", Offset = "0xA92534", VA = "0xA92534")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60010AE")]
		[Address(RVA = "0xA91C28", Offset = "0xA91C28", VA = "0xA91C28")]
		set
		{
		}
	}

	[Token(Token = "0x1700012B")]
	public VerticalScrollLayoutElement AIFGBHONCGK
	{
		[Token(Token = "0x60010CE")]
		[Address(RVA = "0xA93D02", Offset = "0xA93D02", VA = "0xA93D02")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60010B7")]
		[Address(RVA = "0xA9251C", Offset = "0xA9251C", VA = "0xA9251C")]
		set
		{
		}
	}

	[Token(Token = "0x1700012C")]
	public List<DialogCheckboxOption> GKFJJJNDFBL
	{
		[Token(Token = "0x60010EF")]
		[Address(RVA = "0xA95CAF", Offset = "0xA95CAF", VA = "0xA95CAF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700012D")]
	public bool[] DFJDFLHBOFE
	{
		[Token(Token = "0x60010C7")]
		[Address(RVA = "0xA93543", Offset = "0xA93543", VA = "0xA93543")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60010F7")]
		[Address(RVA = "0xA95EEF", Offset = "0xA95EEF", VA = "0xA95EEF")]
		set
		{
		}
	}

	[Token(Token = "0x1700012E")]
	public string[] AJBGHMCBAEN
	{
		[Token(Token = "0x60010C5")]
		[Address(RVA = "0xA93533", Offset = "0xA93533", VA = "0xA93533")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60010D3")]
		[Address(RVA = "0xA93DFA", Offset = "0xA93DFA", VA = "0xA93DFA")]
		set
		{
		}
	}

	[Token(Token = "0x1700012F")]
	public Action<bool[]> DHIBNJGHGPP
	{
		[Token(Token = "0x60010B1")]
		[Address(RVA = "0xA91C4C", Offset = "0xA91C4C", VA = "0xA91C4C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60010A5")]
		[Address(RVA = "0xA90E44", Offset = "0xA90E44", VA = "0xA90E44")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60010A3")]
	[Address(RVA = "0xA9055A", Offset = "0xA9055A", VA = "0xA9055A")]
	public void LHEFFIPIJFA(bool[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010A4")]
	[Address(RVA = "0xA90566", Offset = "0xA90566", VA = "0xA90566")]
	private DialogCheckboxOption CGOEFAACNJG(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010A6")]
	[Address(RVA = "0xA90E50", Offset = "0xA90E50", VA = "0xA90E50")]
	private void OnEnable()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010A7")]
	[Address(RVA = "0xA90EC2", Offset = "0xA90EC2", VA = "0xA90EC2")]
	public bool[] KJIHMPANOLI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010A8")]
	[Address(RVA = "0xA90ECA", Offset = "0xA90ECA", VA = "0xA90ECA")]
	public Action<bool[]> LHNMNMJBFDJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010A9")]
	[Address(RVA = "0xA90ED2", Offset = "0xA90ED2", VA = "0xA90ED2")]
	public string[] FNIAICMOPLN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010AA")]
	[Address(RVA = "0xA90EDA", Offset = "0xA90EDA", VA = "0xA90EDA")]
	private DialogCheckboxOption NOBCCLAIAKH(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010AB")]
	[Address(RVA = "0xA915C6", Offset = "0xA915C6", VA = "0xA915C6")]
	public void ADKOPGFOEAI(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010AC")]
	[Address(RVA = "0xA9172A", Offset = "0xA9172A", VA = "0xA9172A")]
	private DialogCheckboxOption AJCOGEOACGC(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010AD")]
	[Address(RVA = "0xA91C20", Offset = "0xA91C20", VA = "0xA91C20")]
	public bool[] MLCNDCBACPC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010AF")]
	[Address(RVA = "0xA91C34", Offset = "0xA91C34", VA = "0xA91C34")]
	public void JGLEEINIPAF(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010B0")]
	[Address(RVA = "0xA91C40", Offset = "0xA91C40", VA = "0xA91C40")]
	public void MCHHBCABDEN(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010B2")]
	[Address(RVA = "0xA91C54", Offset = "0xA91C54", VA = "0xA91C54")]
	private DialogCheckboxOption HLKPLKJBEBK(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010B3")]
	[Address(RVA = "0xA92340", Offset = "0xA92340", VA = "0xA92340")]
	private void JCLOPCECGGD()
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

	[Token(Token = "0x60010B4")]
	[Address(RVA = "0xA924EE", Offset = "0xA924EE", VA = "0xA924EE")]
	public DialogCheckboxList()
	{
	}

	[Token(Token = "0x60010B5")]
	[Address(RVA = "0xA92499", Offset = "0xA92499", VA = "0xA92499")]
	public void NDFPJJKILNG()
	{
	}

	[SpecialName]
	[Token(Token = "0x60010B6")]
	[Address(RVA = "0xA92514", Offset = "0xA92514", VA = "0xA92514")]
	public VerticalScrollLayoutElement KJDHMEKBNJI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010B8")]
	[Address(RVA = "0xA92528", Offset = "0xA92528", VA = "0xA92528")]
	public void AHMAMPIMHJJ(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010BA")]
	[Address(RVA = "0xA9253C", Offset = "0xA9253C", VA = "0xA9253C")]
	private void IMPDPOMKCGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010BB")]
	[Address(RVA = "0xA925AE", Offset = "0xA925AE", VA = "0xA925AE")]
	private DialogCheckboxOption PDNDCHMHLFO(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010BC")]
	[Address(RVA = "0xA92B4E", Offset = "0xA92B4E", VA = "0xA92B4E")]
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

	[Token(Token = "0x60010BD")]
	[Address(RVA = "0xA92CFC", Offset = "0xA92CFC", VA = "0xA92CFC")]
	public void CEAKEHBAAMD(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010BE")]
	[Address(RVA = "0xA92E60", Offset = "0xA92E60", VA = "0xA92E60")]
	public bool[] JECMDJGALIF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010BF")]
	[Address(RVA = "0xA92E68", Offset = "0xA92E68", VA = "0xA92E68")]
	public void JKDBCAKBPCK()
	{
	}

	[Token(Token = "0x60010C0")]
	[Address(RVA = "0xA92EBD", Offset = "0xA92EBD", VA = "0xA92EBD")]
	private DialogCheckboxOption PFLCBJLLONO(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010C1")]
	[Address(RVA = "0xA933A3", Offset = "0xA933A3", VA = "0xA933A3")]
	public void IOFEMBONNNC(string[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010C3")]
	[Address(RVA = "0xA933BB", Offset = "0xA933BB", VA = "0xA933BB")]
	public void EKLKMCIBMLF(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010C4")]
	[Address(RVA = "0xA933C7", Offset = "0xA933C7", VA = "0xA933C7")]
	public void JGCKBKLJAFH(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010C6")]
	[Address(RVA = "0xA9353B", Offset = "0xA9353B", VA = "0xA9353B")]
	public string[] CNBCGLOGNPD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010C8")]
	[Address(RVA = "0xA9354B", Offset = "0xA9354B", VA = "0xA9354B")]
	public DialogTitleSection CHMNPFOKCMP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010C9")]
	[Address(RVA = "0xA93553", Offset = "0xA93553", VA = "0xA93553")]
	public List<DialogCheckboxOption> OHGPJJABGBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010CA")]
	[Address(RVA = "0xA92C3D", Offset = "0xA92C3D", VA = "0xA92C3D")]
	public void AffirmativeButtonClicked()
	{
	}

	[Token(Token = "0x60010CB")]
	[Address(RVA = "0xA9355B", Offset = "0xA9355B", VA = "0xA9355B")]
	private void AOBHGKGDFLO()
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
	[Token(Token = "0x60010CC")]
	[Address(RVA = "0xA936B4", Offset = "0xA936B4", VA = "0xA936B4")]
	public DialogButtonSection EGPKPKBHEHJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010CD")]
	[Address(RVA = "0xA936BC", Offset = "0xA936BC", VA = "0xA936BC")]
	private DialogCheckboxOption FDGBOINHFDF(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010D0")]
	[Address(RVA = "0xA93D12", Offset = "0xA93D12", VA = "0xA93D12")]
	private void PJGAJPEBOCB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010D1")]
	[Address(RVA = "0xA93D84", Offset = "0xA93D84", VA = "0xA93D84")]
	public void DJJFJKKLOAO(Action<bool[]> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010D2")]
	[Address(RVA = "0xA93D90", Offset = "0xA93D90", VA = "0xA93D90")]
	public void PAEJDLLAFHO()
	{
	}

	[SpecialName]
	[Token(Token = "0x60010D4")]
	[Address(RVA = "0xA93E06", Offset = "0xA93E06", VA = "0xA93E06")]
	public VerticalScrollLayoutElement PFLPDLFEHBG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010D5")]
	[Address(RVA = "0xA93E0E", Offset = "0xA93E0E", VA = "0xA93E0E")]
	public string[] MGNHMGAEAJC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010D6")]
	[Address(RVA = "0xA93E16", Offset = "0xA93E16", VA = "0xA93E16")]
	public Action<bool[]> OBGPLLCMPIJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010D7")]
	[Address(RVA = "0xA93E1E", Offset = "0xA93E1E", VA = "0xA93E1E")]
	public void JLKBOPMKPJO(DialogButtonSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010D8")]
	[Address(RVA = "0xA93E2A", Offset = "0xA93E2A", VA = "0xA93E2A")]
	public void GOBDLLCGEKE(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010D9")]
	[Address(RVA = "0xA93E36", Offset = "0xA93E36", VA = "0xA93E36")]
	public List<DialogCheckboxOption> FBJMFIGLGOG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010DA")]
	[Address(RVA = "0xA93E3E", Offset = "0xA93E3E", VA = "0xA93E3E")]
	public void CFNLJGKENBC(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010DB")]
	[Address(RVA = "0xA93E4A", Offset = "0xA93E4A", VA = "0xA93E4A")]
	public void JFOEPDLFABN()
	{
	}

	[SpecialName]
	[Token(Token = "0x60010DC")]
	[Address(RVA = "0xA93E9F", Offset = "0xA93E9F", VA = "0xA93E9F")]
	public List<DialogCheckboxOption> DPHDFIPFLNO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010DD")]
	[Address(RVA = "0xA93EA7", Offset = "0xA93EA7", VA = "0xA93EA7")]
	public void OnItemClick(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010DE")]
	[Address(RVA = "0xA9400B", Offset = "0xA9400B", VA = "0xA9400B")]
	public void DEDEGOFOPMK(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010DF")]
	[Address(RVA = "0xA949C2", Offset = "0xA949C2", VA = "0xA949C2")]
	public void PAMHMEOJMKN(bool[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010E0")]
	[Address(RVA = "0xA949CE", Offset = "0xA949CE", VA = "0xA949CE")]
	private DialogCheckboxOption IIAFMJCGMPE(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010E1")]
	[Address(RVA = "0xA94F62", Offset = "0xA94F62", VA = "0xA94F62")]
	public void Initialize(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010E2")]
	[Address(RVA = "0xA943F3", Offset = "0xA943F3", VA = "0xA943F3")]
	private DialogCheckboxOption AMGGIPFMBLO(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010E3")]
	[Address(RVA = "0xA9550D", Offset = "0xA9550D", VA = "0xA9550D")]
	public void OOFHONPBHHB(Action<bool[]> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010E4")]
	[Address(RVA = "0xA95519", Offset = "0xA95519", VA = "0xA95519")]
	public void JKHLLHFHKMG(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010E5")]
	[Address(RVA = "0xA9567D", Offset = "0xA9567D", VA = "0xA9567D")]
	public void GBGBKCFCOPC(bool[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010E6")]
	[Address(RVA = "0xA95689", Offset = "0xA95689", VA = "0xA95689")]
	public VerticalScrollLayoutElement PICCHLECDID()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010E7")]
	[Address(RVA = "0xA95691", Offset = "0xA95691", VA = "0xA95691")]
	public void JDJMDNNCNLD(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010E8")]
	[Address(RVA = "0xA957ED", Offset = "0xA957ED", VA = "0xA957ED")]
	public void LKEINGHGLGM()
	{
	}

	[Token(Token = "0x60010E9")]
	[Address(RVA = "0xA95857", Offset = "0xA95857", VA = "0xA95857")]
	public void OLJDACHMCFA(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010EA")]
	[Address(RVA = "0xA959CB", Offset = "0xA959CB", VA = "0xA959CB")]
	public void MENLEIOIDCK(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010EB")]
	[Address(RVA = "0xA95B2F", Offset = "0xA95B2F", VA = "0xA95B2F")]
	public DialogTitleSection MAOLJIEHHDG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010EC")]
	[Address(RVA = "0xA95B37", Offset = "0xA95B37", VA = "0xA95B37")]
	public void ICAONOECAIA(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010ED")]
	[Address(RVA = "0xA95C9B", Offset = "0xA95C9B", VA = "0xA95C9B")]
	public DialogTitleSection NMIPMNMNLIO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010EE")]
	[Address(RVA = "0xA95CA3", Offset = "0xA95CA3", VA = "0xA95CA3")]
	public void DAIENPLDBGH(string[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010F0")]
	[Address(RVA = "0xA95CB7", Offset = "0xA95CB7", VA = "0xA95CB7")]
	public void GAPJFHHDINA(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010F1")]
	[Address(RVA = "0xA95CC3", Offset = "0xA95CC3", VA = "0xA95CC3")]
	public DialogTitleSection NLCNEJBIHEP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010F2")]
	[Address(RVA = "0xA95CCB", Offset = "0xA95CCB", VA = "0xA95CCB")]
	public void DCFLNPALIFF()
	{
	}

	[Token(Token = "0x60010F3")]
	[Address(RVA = "0xA95D20", Offset = "0xA95D20", VA = "0xA95D20")]
	private void BGCJLFODJDG()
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
	[Token(Token = "0x60010F4")]
	[Address(RVA = "0xA95E0F", Offset = "0xA95E0F", VA = "0xA95E0F")]
	public void DENGJFOCODH(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010F5")]
	[Address(RVA = "0xA95E1B", Offset = "0xA95E1B", VA = "0xA95E1B")]
	public void DKDJCFOPPPH()
	{
	}

	[Token(Token = "0x60010F6")]
	[Address(RVA = "0xA95E85", Offset = "0xA95E85", VA = "0xA95E85")]
	public void MPIICAOLKOJ()
	{
	}

	[Token(Token = "0x60010F8")]
	[Address(RVA = "0xA95EFB", Offset = "0xA95EFB", VA = "0xA95EFB")]
	private void PNPCHCLKOMK()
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

	[Token(Token = "0x60010F9")]
	[Address(RVA = "0xA95FEA", Offset = "0xA95FEA", VA = "0xA95FEA")]
	public void EEMNMAPOPBC(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60010FA")]
	[Address(RVA = "0xA9614E", Offset = "0xA9614E", VA = "0xA9614E")]
	public void PGFECNCNDLL(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010FB")]
	[Address(RVA = "0xA962AA", Offset = "0xA962AA", VA = "0xA962AA")]
	public void FGBEIEEBCNK(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60010FC")]
	[Address(RVA = "0xA962B6", Offset = "0xA962B6", VA = "0xA962B6")]
	public DialogButtonSection GHLGABKJFIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60010FD")]
	[Address(RVA = "0xA962BE", Offset = "0xA962BE", VA = "0xA962BE")]
	public void JGODNEPDPHC(VerticalScrollLayoutElement PIABGLFGICC)
	{
	}

	[Token(Token = "0x60010FE")]
	[Address(RVA = "0xA962CA", Offset = "0xA962CA", VA = "0xA962CA")]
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

	[Token(Token = "0x60010FF")]
	[Address(RVA = "0xA963B9", Offset = "0xA963B9", VA = "0xA963B9")]
	private void PBOGAKLMFEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001100")]
	[Address(RVA = "0xA9642B", Offset = "0xA9642B", VA = "0xA9642B")]
	public void OKDPIBEOGKJ(int AFEDEFGICOJ)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001101")]
	[Address(RVA = "0xA9658F", Offset = "0xA9658F", VA = "0xA9658F")]
	private void AJFDMEODBFA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001102")]
	[Address(RVA = "0xA96601", Offset = "0xA96601", VA = "0xA96601")]
	public void KOGNIEDHFDA(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001103")]
	[Address(RVA = "0xA92CA7", Offset = "0xA92CA7", VA = "0xA92CA7")]
	public void DismissiveButtonClicked()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001104")]
	[Address(RVA = "0xA9660D", Offset = "0xA9660D", VA = "0xA9660D")]
	public void BCKHGPJLAPI(bool[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001105")]
	[Address(RVA = "0xA96619", Offset = "0xA96619", VA = "0xA96619")]
	private DialogCheckboxOption DNNNFMOBKJF(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001106")]
	[Address(RVA = "0xA9364A", Offset = "0xA9364A", VA = "0xA9364A")]
	public void HENPBIAJBIL()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001107")]
	[Address(RVA = "0xA96B0B", Offset = "0xA96B0B", VA = "0xA96B0B")]
	public DialogButtonSection NNJBBFDPOBH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001108")]
	[Address(RVA = "0xA96B13", Offset = "0xA96B13", VA = "0xA96B13")]
	public void GJMJKKHMFHD(Action<bool[]> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001109")]
	[Address(RVA = "0xA96B1F", Offset = "0xA96B1F", VA = "0xA96B1F")]
	public void BNGLDKEPHLK(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x600110A")]
	[Address(RVA = "0xA96B2B", Offset = "0xA96B2B", VA = "0xA96B2B")]
	public void NEPBPHMOPNE()
	{
	}

	[Token(Token = "0x600110B")]
	[Address(RVA = "0xA96B80", Offset = "0xA96B80", VA = "0xA96B80")]
	private void IMHCACKPKDA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600110C")]
	[Address(RVA = "0xA96BF2", Offset = "0xA96BF2", VA = "0xA96BF2")]
	public bool[] JHIFJPHCKBE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600110D")]
	[Address(RVA = "0xA96BFA", Offset = "0xA96BFA", VA = "0xA96BFA")]
	private DialogCheckboxOption ADNEJCGEFHO(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600110E")]
	[Address(RVA = "0xA970E4", Offset = "0xA970E4", VA = "0xA970E4")]
	public void ELNNMFKDMIB(Action<bool[]> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600110F")]
	[Address(RVA = "0xA970F0", Offset = "0xA970F0", VA = "0xA970F0")]
	public void ELNPODHHAJN(string[] PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001110")]
	[Address(RVA = "0xA970FC", Offset = "0xA970FC", VA = "0xA970FC")]
	private DialogCheckboxOption MNOHOOHIANA(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001111")]
	[Address(RVA = "0xA9767C", Offset = "0xA9767C", VA = "0xA9767C")]
	public Action<bool[]> IFHPOGELBEB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001112")]
	[Address(RVA = "0xA97684", Offset = "0xA97684", VA = "0xA97684")]
	public DialogButtonSection NNBNNMPLKNE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001113")]
	[Address(RVA = "0xA9768C", Offset = "0xA9768C", VA = "0xA9768C")]
	public DialogTitleSection OPMIKEPHDEJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001114")]
	[Address(RVA = "0xA97694", Offset = "0xA97694", VA = "0xA97694")]
	public void PAGLFEODGIG(DialogButtonSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001115")]
	[Address(RVA = "0xA976A0", Offset = "0xA976A0", VA = "0xA976A0")]
	private void DPIOLGIKGNC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001116")]
	[Address(RVA = "0xA97712", Offset = "0xA97712", VA = "0xA97712")]
	public void JDOPGKECNGK()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001117")]
	[Address(RVA = "0xA97767", Offset = "0xA97767", VA = "0xA97767")]
	public DialogButtonSection PAMEECFIKLC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001118")]
	[Address(RVA = "0xA9776F", Offset = "0xA9776F", VA = "0xA9776F")]
	public Action<bool[]> NCFFDNAHDEI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001119")]
	[Address(RVA = "0xA9242F", Offset = "0xA9242F", VA = "0xA9242F")]
	public void NHFBBMEPHJE()
	{
	}

	[Token(Token = "0x600111A")]
	[Address(RVA = "0xA97777", Offset = "0xA97777", VA = "0xA97777")]
	private void KOIEKHPMDBG()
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
	[Token(Token = "0x600111B")]
	[Address(RVA = "0xA97866", Offset = "0xA97866", VA = "0xA97866")]
	public void EMKNKOEHIDG(bool[] PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600111C")]
	[Address(RVA = "0xA97872", Offset = "0xA97872", VA = "0xA97872")]
	public DialogButtonSection HAICOMMNHNO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600111D")]
	[Address(RVA = "0xA9787A", Offset = "0xA9787A", VA = "0xA9787A")]
	public void KGLKNOFMCJK(DialogTitleSection PIABGLFGICC)
	{
	}
}
