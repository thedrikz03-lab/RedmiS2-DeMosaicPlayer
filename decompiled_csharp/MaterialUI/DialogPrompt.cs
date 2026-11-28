using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000AF")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogPrompt : MaterialDialog
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000406")]
	[SerializeField]
	private DialogTitleSection m_TitleSection;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000407")]
	[SerializeField]
	private DialogButtonSection m_ButtonSection;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000408")]
	[SerializeField]
	private MaterialInputField m_FirstInputField;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000409")]
	[SerializeField]
	private MaterialInputField m_SecondInputField;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400040A")]
	private Action<string> INHDGEMPGEF;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400040B")]
	private Action<string, string> NGHCOJBNEBM;

	[Token(Token = "0x17000139")]
	public DialogTitleSection FINCCEEBPLO
	{
		[Token(Token = "0x600129B")]
		[Address(RVA = "0xAAC9A4", Offset = "0xAAC9A4", VA = "0xAAC9A4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60012AE")]
		[Address(RVA = "0xAAD489", Offset = "0xAAD489", VA = "0xAAD489")]
		set
		{
		}
	}

	[Token(Token = "0x1700013A")]
	public DialogButtonSection GOELHPOBBBH
	{
		[Token(Token = "0x60012A0")]
		[Address(RVA = "0xAACCBF", Offset = "0xAACCBF", VA = "0xAACCBF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001297")]
		[Address(RVA = "0xAAC41C", Offset = "0xAAC41C", VA = "0xAAC41C")]
		set
		{
		}
	}

	[Token(Token = "0x1700013B")]
	public MaterialInputField EJOKDAILOKG
	{
		[Token(Token = "0x60012B5")]
		[Address(RVA = "0xAABEDF", Offset = "0xAABEDF", VA = "0xAABEDF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700013C")]
	public MaterialInputField MMOFDIPGDMC
	{
		[Token(Token = "0x6001289")]
		[Address(RVA = "0xAABB8A", Offset = "0xAABB8A", VA = "0xAABB8A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700013D")]
	public Action<string> JIGBFMCAMON
	{
		[Token(Token = "0x60012B8")]
		[Address(RVA = "0xAAD783", Offset = "0xAAD783", VA = "0xAAD783")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60012BB")]
		[Address(RVA = "0xAAD79B", Offset = "0xAAD79B", VA = "0xAAD79B")]
		set
		{
		}
	}

	[Token(Token = "0x1700013E")]
	public Action<string, string> GEGBPPKINGJ
	{
		[Token(Token = "0x600129D")]
		[Address(RVA = "0xAAC9B4", Offset = "0xAAC9B4", VA = "0xAAC9B4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600128A")]
		[Address(RVA = "0xAABB92", Offset = "0xAABB92", VA = "0xAABB92")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600128B")]
	[Address(RVA = "0xAABB9E", Offset = "0xAABB9E", VA = "0xAABB9E")]
	public DialogTitleSection MAMADPNMCON()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600128C")]
	[Address(RVA = "0xAABBA6", Offset = "0xAABBA6", VA = "0xAABBA6")]
	public DialogButtonSection PAMEECFIKLC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600128D")]
	[Address(RVA = "0xAABBAE", Offset = "0xAABBAE", VA = "0xAABBAE")]
	public void HIGGJAHNGPD()
	{
	}

	[Token(Token = "0x600128E")]
	[Address(RVA = "0xAABC03", Offset = "0xAABC03", VA = "0xAABC03")]
	public void AffirmativeButtonClicked()
	{
		InputField inputField = default;
		if ((object)inputField == null)
		{
		}
		InputField inputField2 = default;
		if ((object)inputField2 == null)
		{
		}
		InputField inputField3 = default;
		if ((object)inputField3 != null)
		{
		}
	}

	[Token(Token = "0x600128F")]
	[Address(RVA = "0xAABD7D", Offset = "0xAABD7D", VA = "0xAABD7D")]
	public DialogPrompt()
	{
		int num = 0;
	}

	[Token(Token = "0x6001290")]
	[Address(RVA = "0xAABE0D", Offset = "0xAABE0D", VA = "0xAABE0D")]
	public void PEJEHJDJCPK()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001291")]
	[Address(RVA = "0xAABE62", Offset = "0xAABE62", VA = "0xAABE62")]
	public DialogButtonSection LOKPJOHDOOG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001292")]
	[Address(RVA = "0xAABE6A", Offset = "0xAABE6A", VA = "0xAABE6A", Slot = "8")]
	public virtual void ABAAPNDIIID()
	{
		InputField inputField = default;
		if ((object)inputField != null)
		{
		}
	}

	[Token(Token = "0x6001293")]
	[Address(RVA = "0xAA34E8", Offset = "0xAA34E8", VA = "0xAA34E8")]
	public void Initialize(string OFPNCOOKNKH, Action<string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x6001294")]
	[Address(RVA = "0xAAC171", Offset = "0xAAC171", VA = "0xAAC171")]
	public void ABACLPKDLDH()
	{
		AACIDDJKKFL aACIDDJKKFL = default;
		int num = default;
		if (aACIDDJKKFL != null)
		{
			AACIDDJKKFL aACIDDJKKFL2 = default;
			if (aACIDDJKKFL2 == null)
			{
			}
			num = 0;
			num++;
		}
		if (num == 0)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		bool flag = default;
		int num2 = default;
		if (flag)
		{
			if ((object)gameObject == null)
			{
			}
			AACIDDJKKFL aACIDDJKKFL3 = default;
			if (aACIDDJKKFL3 != null)
			{
				if ((object)gameObject == null)
				{
				}
				AACIDDJKKFL aACIDDJKKFL4 = default;
				if (aACIDDJKKFL4 == null)
				{
				}
				num2 = 0;
				num2++;
			}
		}
		if (num2 == 0)
		{
		}
		MaterialButton materialButton = default;
		if ((object)materialButton != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001295")]
	[Address(RVA = "0xAAC408", Offset = "0xAAC408", VA = "0xAAC408")]
	public DialogButtonSection GEKAONBMKII()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001296")]
	[Address(RVA = "0xAAC410", Offset = "0xAAC410", VA = "0xAAC410")]
	public void INEKMGMLKEP(DialogButtonSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001298")]
	[Address(RVA = "0xAAC428", Offset = "0xAAC428", VA = "0xAAC428")]
	public void KGBNNJNIHIJ()
	{
		AACIDDJKKFL aACIDDJKKFL = default;
		int num = default;
		if (aACIDDJKKFL != null)
		{
			AACIDDJKKFL aACIDDJKKFL2 = default;
			if (aACIDDJKKFL2 == null)
			{
			}
			num = 0;
			num++;
		}
		if (num == 0)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		bool flag = default;
		int num2 = default;
		if (flag)
		{
			if ((object)gameObject == null)
			{
			}
			AACIDDJKKFL aACIDDJKKFL3 = default;
			if (aACIDDJKKFL3 != null)
			{
				if ((object)gameObject == null)
				{
				}
				AACIDDJKKFL aACIDDJKKFL4 = default;
				if (aACIDDJKKFL4 == null)
				{
				}
				num2 = 0;
				num2++;
			}
		}
		if (num2 == 0)
		{
		}
		MaterialButton materialButton = default;
		if ((object)materialButton != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001299")]
	[Address(RVA = "0xAAC6BF", Offset = "0xAAC6BF", VA = "0xAAC6BF")]
	public Action<string> OKNJLCJEGEJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600129A")]
	[Address(RVA = "0xAAC6C7", Offset = "0xAAC6C7", VA = "0xAAC6C7")]
	public void CANMADAKDMG(string OFPNCOOKNKH, Action<string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x600129C")]
	[Address(RVA = "0xAAC9AC", Offset = "0xAAC9AC", VA = "0xAAC9AC")]
	public DialogTitleSection FLMAJGBOIPJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600129E")]
	[Address(RVA = "0xAAC9BC", Offset = "0xAAC9BC", VA = "0xAAC9BC")]
	private void BDAHAOBGCNI(string OFPNCOOKNKH, string JMMNDFLOGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		if (num == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if (num == 0)
		{
		}
		int num6 = 0;
		bool flag = default;
		if (flag)
		{
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			int num7 = 0;
		}
	}

	[Token(Token = "0x600129F")]
	[Address(RVA = "0xAACC42", Offset = "0xAACC42", VA = "0xAACC42", Slot = "9")]
	public virtual void NOACFEBEKNP()
	{
		InputField inputField = default;
		if ((object)inputField != null)
		{
		}
	}

	[Token(Token = "0x60012A1")]
	[Address(RVA = "0xAA522F", Offset = "0xAA522F", VA = "0xAA522F")]
	public void Initialize(string OFPNCOOKNKH, string JMMNDFLOGPP, Action<string, string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012A2")]
	[Address(RVA = "0xAACCC7", Offset = "0xAACCC7", VA = "0xAACCC7")]
	public Action<string> ABBOLJGHJND()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012A3")]
	[Address(RVA = "0xAACCCF", Offset = "0xAACCCF", VA = "0xAACCCF")]
	public void LBDOLFILOCI()
	{
		InputField inputField = default;
		if ((object)inputField == null)
		{
		}
		InputField inputField2 = default;
		if ((object)inputField2 == null)
		{
		}
		InputField inputField3 = default;
		if ((object)inputField3 != null)
		{
		}
	}

	[Token(Token = "0x60012A4")]
	[Address(RVA = "0xAACE49", Offset = "0xAACE49", VA = "0xAACE49")]
	public void BGGKNDDPLAF()
	{
	}

	[SpecialName]
	[Token(Token = "0x60012A5")]
	[Address(RVA = "0xAACE9E", Offset = "0xAACE9E", VA = "0xAACE9E")]
	public DialogButtonSection IOJJPIBEOEP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012A6")]
	[Address(RVA = "0xAACEA6", Offset = "0xAACEA6", VA = "0xAACEA6")]
	private void HKGIMBNOOIE(string OFPNCOOKNKH, string JMMNDFLOGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		if (num == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if (num == 0)
		{
		}
		int num6 = 0;
		bool flag = default;
		GameObject gameObject = default;
		if (flag && (object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x60012A7")]
	[Address(RVA = "0xAAD3BB", Offset = "0xAAD3BB", VA = "0xAAD3BB")]
	public void IKCLAGIMPCB(string OFPNCOOKNKH, Action<string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012A8")]
	[Address(RVA = "0xAAD40C", Offset = "0xAAD40C", VA = "0xAAD40C")]
	public void CBHMKJABHBA(DialogButtonSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012A9")]
	[Address(RVA = "0xAAD418", Offset = "0xAAD418", VA = "0xAAD418")]
	public DialogTitleSection HMBIDNAIMPL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012AA")]
	[Address(RVA = "0xAAD420", Offset = "0xAAD420", VA = "0xAAD420")]
	public Action<string> DPFAEOOFFFN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012AB")]
	[Address(RVA = "0xAAD428", Offset = "0xAAD428", VA = "0xAAD428")]
	public void DCPPEIFDOIF(string OFPNCOOKNKH, Action<string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012AC")]
	[Address(RVA = "0xAAD479", Offset = "0xAAD479", VA = "0xAAD479")]
	public MaterialInputField JPEAHCEMGAH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012AD")]
	[Address(RVA = "0xAAD481", Offset = "0xAAD481", VA = "0xAAD481")]
	public DialogButtonSection EAFEJKLCFBO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012AF")]
	[Address(RVA = "0xAAD495", Offset = "0xAAD495", VA = "0xAAD495")]
	public Action<string, string> DGIEFBNHKBM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012B0")]
	[Address(RVA = "0xAAD49D", Offset = "0xAAD49D", VA = "0xAAD49D")]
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

	[Token(Token = "0x60012B1")]
	[Address(RVA = "0xAAD132", Offset = "0xAAD132", VA = "0xAAD132")]
	public void HOALGHEGGEI()
	{
		AACIDDJKKFL aACIDDJKKFL = default;
		int num = default;
		if (aACIDDJKKFL != null)
		{
			AACIDDJKKFL aACIDDJKKFL2 = default;
			if (aACIDDJKKFL2 == null)
			{
			}
			num = 0;
			num++;
		}
		if (num == 0)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		bool flag = default;
		int num2 = default;
		if (flag)
		{
			if ((object)gameObject == null)
			{
			}
			AACIDDJKKFL aACIDDJKKFL3 = default;
			if (aACIDDJKKFL3 != null)
			{
				if ((object)gameObject == null)
				{
				}
				AACIDDJKKFL aACIDDJKKFL4 = default;
				if (aACIDDJKKFL4 == null)
				{
				}
				num2 = 0;
				num2++;
			}
		}
		if (num2 == 0)
		{
		}
		MaterialButton materialButton = default;
		if ((object)materialButton != null)
		{
		}
	}

	[Token(Token = "0x60012B2")]
	[Address(RVA = "0xAAD5E1", Offset = "0xAAD5E1", VA = "0xAAD5E1")]
	public void PCGGJEPDDKD()
	{
		InputField inputField = default;
		if ((object)inputField == null)
		{
		}
		InputField inputField2 = default;
		if ((object)inputField2 == null)
		{
		}
		InputField inputField3 = default;
		if ((object)inputField3 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60012B3")]
	[Address(RVA = "0xAAD75B", Offset = "0xAAD75B", VA = "0xAAD75B")]
	public DialogTitleSection JGNJMNADMBJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012B4")]
	[Address(RVA = "0xAAD763", Offset = "0xAAD763", VA = "0xAAD763")]
	public void IGAPNDIBIFF(Action<string, string> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012B6")]
	[Address(RVA = "0xAAD76F", Offset = "0xAAD76F", VA = "0xAAD76F")]
	public Action<string, string> GDJBAGANPEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012B7")]
	[Address(RVA = "0xAAD777", Offset = "0xAAD777", VA = "0xAAD777")]
	public void CPDPJGDJJPI(Action<string, string> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012B9")]
	[Address(RVA = "0xAAD78B", Offset = "0xAAD78B", VA = "0xAAD78B")]
	public MaterialInputField MAEHAOCHLMO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012BA")]
	[Address(RVA = "0xAAD793", Offset = "0xAAD793", VA = "0xAAD793")]
	public MaterialInputField IFOBMLIGCCE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012BC")]
	[Address(RVA = "0xAAD7A7", Offset = "0xAAD7A7", VA = "0xAAD7A7")]
	private void GENEFEKMNEF()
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

	[Token(Token = "0x60012BD")]
	[Address(RVA = "0xAABEE7", Offset = "0xAABEE7", VA = "0xAABEE7")]
	private void FCENJNKABPM(string OFPNCOOKNKH, string JMMNDFLOGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		if (num == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if (num == 0)
		{
		}
		int num6 = 0;
		bool flag = default;
		if (flag)
		{
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			int num7 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x60012BE")]
	[Address(RVA = "0xAADB1F", Offset = "0xAADB1F", VA = "0xAADB1F")]
	public void DDHLFPHBIBP(DialogButtonSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60012BF")]
	[Address(RVA = "0xAADB2B", Offset = "0xAADB2B", VA = "0xAADB2B", Slot = "10")]
	public virtual void ELFEFEKJDEN()
	{
		InputField inputField = default;
		if ((object)inputField != null)
		{
		}
	}

	[Token(Token = "0x60012C0")]
	[Address(RVA = "0xAADBA0", Offset = "0xAADBA0", VA = "0xAADBA0")]
	public void ODCEJHALPHL(string OFPNCOOKNKH, string JMMNDFLOGPP, Action<string, string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012C1")]
	[Address(RVA = "0xAACCB7", Offset = "0xAACCB7", VA = "0xAACCB7")]
	public MaterialInputField BCBHEPBJLAM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012C2")]
	[Address(RVA = "0xAADBF3", Offset = "0xAADBF3", VA = "0xAADBF3")]
	public Action<string> BFDMCHLJPLB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012C3")]
	[Address(RVA = "0xAADBFB", Offset = "0xAADBFB", VA = "0xAADBFB", Slot = "5")]
	public override void Show()
	{
		InputField inputField = default;
		if ((object)inputField != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60012C4")]
	[Address(RVA = "0xAADC70", Offset = "0xAADC70", VA = "0xAADC70")]
	public Action<string, string> FALLIDGLBGG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012C5")]
	[Address(RVA = "0xAADC78", Offset = "0xAADC78", VA = "0xAADC78")]
	public void DEDEGOFOPMK(string OFPNCOOKNKH, string JMMNDFLOGPP, Action<string, string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[Token(Token = "0x60012C6")]
	[Address(RVA = "0xAAD58C", Offset = "0xAAD58C", VA = "0xAAD58C")]
	public void DismissiveButtonClicked()
	{
	}

	[SpecialName]
	[Token(Token = "0x60012C7")]
	[Address(RVA = "0xAADCCB", Offset = "0xAADCCB", VA = "0xAADCCB")]
	public void JAAAMPHHCPN(Action<string, string> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012C8")]
	[Address(RVA = "0xAADCD7", Offset = "0xAADCD7", VA = "0xAADCD7")]
	public void NDLOOPHINBH(Action<string, string> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012C9")]
	[Address(RVA = "0xAADCE3", Offset = "0xAADCE3", VA = "0xAADCE3")]
	public Action<string> CIAFABDPNIM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60012CA")]
	[Address(RVA = "0xAADCEB", Offset = "0xAADCEB", VA = "0xAADCEB")]
	public void KNMANBLKCHC(DialogTitleSection PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012CB")]
	[Address(RVA = "0xAADCF7", Offset = "0xAADCF7", VA = "0xAADCF7")]
	public DialogTitleSection MBJNIJPDKAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012CC")]
	[Address(RVA = "0xAA5CB4", Offset = "0xAA5CB4", VA = "0xAA5CB4")]
	public void FFBCBNOPBGJ(string OFPNCOOKNKH, string JMMNDFLOGPP, Action<string, string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012CD")]
	[Address(RVA = "0xAADCFF", Offset = "0xAADCFF", VA = "0xAADCFF")]
	public void FDEGCAJJLDI(DialogTitleSection PIABGLFGICC)
	{
	}

	[Token(Token = "0x60012CE")]
	[Address(RVA = "0xAAC718", Offset = "0xAAC718", VA = "0xAAC718")]
	private void BJNJFNNDALA(string OFPNCOOKNKH, string JMMNDFLOGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		if (num == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if (num == 0)
		{
		}
		int num6 = 0;
		bool flag = default;
		GameObject gameObject = default;
		if (flag && (object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60012CF")]
	[Address(RVA = "0xAADD0B", Offset = "0xAADD0B", VA = "0xAADD0B")]
	public void JCEAAKKPLDE(Action<string> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012D0")]
	[Address(RVA = "0xAADD17", Offset = "0xAADD17", VA = "0xAADD17")]
	public MaterialInputField FMDFJIIIKJM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012D1")]
	[Address(RVA = "0xAAD896", Offset = "0xAAD896", VA = "0xAAD896")]
	public void UpdateAffirmativeButtonState()
	{
		AACIDDJKKFL aACIDDJKKFL = default;
		int num = default;
		if (aACIDDJKKFL != null)
		{
			AACIDDJKKFL aACIDDJKKFL2 = default;
			if (aACIDDJKKFL2 == null)
			{
			}
			num = 0;
			num++;
		}
		if (num == 0)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		bool flag = default;
		int num2 = default;
		if (flag)
		{
			if ((object)gameObject == null)
			{
			}
			AACIDDJKKFL aACIDDJKKFL3 = default;
			if (aACIDDJKKFL3 != null)
			{
				if ((object)gameObject == null)
				{
				}
				AACIDDJKKFL aACIDDJKKFL4 = default;
				if (aACIDDJKKFL4 == null)
				{
				}
				num2 = 0;
				num2++;
			}
		}
		if (num2 == 0)
		{
		}
		MaterialButton materialButton = default;
		if ((object)materialButton != null)
		{
		}
	}

	[Token(Token = "0x60012D2")]
	[Address(RVA = "0xAADD1F", Offset = "0xAADD1F", VA = "0xAADD1F")]
	public void AOIGPALOBMO(string OFPNCOOKNKH, Action<string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}

	[SpecialName]
	[Token(Token = "0x60012D3")]
	[Address(RVA = "0xAADD70", Offset = "0xAADD70", VA = "0xAADD70")]
	public Action<string, string> MNAPFMEKMCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60012D4")]
	[Address(RVA = "0xAADD78", Offset = "0xAADD78", VA = "0xAADD78", Slot = "11")]
	public virtual void CFBFBPKDJJC()
	{
		InputField inputField = default;
		if ((object)inputField != null)
		{
		}
	}

	[Token(Token = "0x60012D5")]
	[Address(RVA = "0xAADDED", Offset = "0xAADDED", VA = "0xAADDED")]
	public void HCPJFPOELAI(string OFPNCOOKNKH, string JMMNDFLOGPP, Action<string, string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
	}
}
