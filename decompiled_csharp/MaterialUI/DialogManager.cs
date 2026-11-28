using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x20000FE")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogManager : MonoBehaviour
{
	[Token(Token = "0x4000A7C")]
	private static DialogManager BBJJCEINFBN;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000A7D")]
	[SerializeField]
	private Canvas m_ParentCanvas;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A7E")]
	private RectTransform LCCJFBKCPBN;

	[Token(Token = "0x170002EE")]
	private static DialogManager CKCJMDCMBGB
	{
		[Token(Token = "0x6002791")]
		[Address(RVA = "0xAA2CF9", Offset = "0xAA2CF9", VA = "0xAA2CF9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002EF")]
	public static RectTransform NONFPINJOEI
	{
		[Token(Token = "0x6002796")]
		[Address(RVA = "0xA9534A", Offset = "0xA9534A", VA = "0xA9534A")]
		get
		{
			DialogManager dialogManager = CKCJMDCMBGB;
			if ((object)dialogManager == null)
			{
			}
			RectTransform lCCJFBKCPBN = dialogManager.LCCJFBKCPBN;
			int num = 0;
			bool flag = default;
			if (flag)
			{
				DialogManager dialogManager2 = CKCJMDCMBGB;
				if ((object)CKCJMDCMBGB == null)
				{
				}
				int num2 = 0;
				if ((object)dialogManager2 == null)
				{
				}
				Transform transform = default;
				if ((object)transform != null)
				{
				}
				dialogManager2.LCCJFBKCPBN = (RectTransform)transform;
			}
			DialogManager dialogManager3 = CKCJMDCMBGB;
			if ((object)dialogManager3 == null)
			{
			}
			return dialogManager3.LCCJFBKCPBN;
		}
	}

	[Token(Token = "0x6002745")]
	[Address(RVA = "0xAA1971", Offset = "0xAA1971", VA = "0xAA1971")]
	public static DialogSimpleList DEBKCCFHNAC(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		DialogSimpleList dialogSimpleList = CreateSimpleList();
		if ((object)dialogSimpleList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogSimpleList;
	}

	[Token(Token = "0x6002746")]
	[Address(RVA = "0xAA204A", Offset = "0xAA204A", VA = "0xAA204A")]
	public static DialogAlert MBELNCCIEPH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002747")]
	[Address(RVA = "0xAA2234", Offset = "0xAA2234", VA = "0xAA2234")]
	public static DialogRadioList OBKKILNKEFC(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, int ODFPDPEEPNE)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002748")]
	[Address(RVA = "0xAA2342", Offset = "0xAA2342", VA = "0xAA2342")]
	public static DialogSimpleList NPJFFAINFEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002749")]
	[Address(RVA = "0xAA242F", Offset = "0xAA242F", VA = "0xAA242F")]
	public static DialogProgress ShowProgressLinear(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = false)
	{
		DialogProgress dialogProgress = CreateProgressLinear();
		if ((object)dialogProgress != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogProgress;
	}

	[Token(Token = "0x600274A")]
	[Address(RVA = "0xAA2793", Offset = "0xAA2793", VA = "0xAA2793")]
	private void AIGNDIPHIAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600274B")]
	[Address(RVA = "0xAA2BE6", Offset = "0xAA2BE6", VA = "0xAA2BE6")]
	public static DialogProgress CreateProgressCircular()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600274C")]
	[Address(RVA = "0xAA2F94", Offset = "0xAA2F94", VA = "0xAA2F94")]
	public static DialogDatePicker EHGLBHCBLDI(int GCDBBHNKDGK, int HBEHNMIIAJA, int MNALAACLDGJ, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600274D")]
	[Address(RVA = "0xAA312E", Offset = "0xAA312E", VA = "0xAA312E")]
	public static DialogSimpleList ShowSimpleList(string[] LADHFJLPELE, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		num++;
		int num2 = 0;
		int num3 = 0;
		List<OptionData> list = default;
		while (list != null)
		{
		}
		DialogSimpleList result = default;
		return result;
	}

	[Token(Token = "0x600274E")]
	[Address(RVA = "0xAA3321", Offset = "0xAA3321", VA = "0xAA3321")]
	public static DialogPrompt ShowPrompt(string OFPNCOOKNKH, Action<string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		DialogPrompt dialogPrompt = CreatePrompt();
		if ((object)dialogPrompt != null)
		{
		}
		int num = 0;
		return dialogPrompt;
	}

	[Token(Token = "0x600274F")]
	[Address(RVA = "0xAA3539", Offset = "0xAA3539", VA = "0xAA3539")]
	public static DialogDatePicker CreateDatePicker()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002750")]
	[Address(RVA = "0xAA3626", Offset = "0xAA3626", VA = "0xAA3626")]
	public static DialogDatePicker AEHPNKPNLCE(int GCDBBHNKDGK, int HBEHNMIIAJA, int MNALAACLDGJ, Action<DateTime> GENFDIFLBDJ, Action CDIFGNANELJ, Color LGPKKGAABHN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002751")]
	[Address(RVA = "0xAA228E", Offset = "0xAA228E", VA = "0xAA228E")]
	public static DialogRadioList ShowRadioList(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG, int ODFPDPEEPNE = 0)
	{
		DialogRadioList dialogRadioList = CreateRadioList();
		if ((object)dialogRadioList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogRadioList;
	}

	[Token(Token = "0x6002752")]
	[Address(RVA = "0xAA3D5E", Offset = "0xAA3D5E", VA = "0xAA3D5E")]
	public static DialogAlert ShowAlert(string CDMOCJCOLGK, Action DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		DialogAlert dialogAlert = CreateAlert();
		if ((object)dialogAlert != null)
		{
		}
		int num = 0;
		return dialogAlert;
	}

	[Token(Token = "0x6002753")]
	[Address(RVA = "0xAA3EF8", Offset = "0xAA3EF8", VA = "0xAA3EF8")]
	public static DialogDatePicker ShowDatePicker(int GCDBBHNKDGK, int HBEHNMIIAJA, int MNALAACLDGJ, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002754")]
	[Address(RVA = "0xAA4092", Offset = "0xAA4092", VA = "0xAA4092")]
	private void APDIEEGNOEH()
	{
	}

	[Token(Token = "0x6002755")]
	[Address(RVA = "0xAA24C9", Offset = "0xAA24C9", VA = "0xAA24C9")]
	public static DialogProgress CreateProgressLinear()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002756")]
	[Address(RVA = "0xAA40D9", Offset = "0xAA40D9", VA = "0xAA40D9")]
	public static DialogRadioList ShowRadioList(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, int ODFPDPEEPNE)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002757")]
	[Address(RVA = "0xAA4181", Offset = "0xAA4181", VA = "0xAA4181")]
	public static DialogSimpleList MDLKHADEBLK(string[] LADHFJLPELE, Action<int> HCLPKHMMIEH)
	{
		int num = 0;
		DialogSimpleList result = default;
		return result;
	}

	[Token(Token = "0x6002758")]
	[Address(RVA = "0xAA42EC", Offset = "0xAA42EC", VA = "0xAA42EC")]
	public static DialogCheckboxList HPKHKFLJNDK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002759")]
	[Address(RVA = "0xAA43D9", Offset = "0xAA43D9", VA = "0xAA43D9")]
	public static DialogRadioList ACGEMDDAIEJ(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN = "OK")
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x600275A")]
	[Address(RVA = "0xAA4475", Offset = "0xAA4475", VA = "0xAA4475")]
	public static DialogRadioList IANMIFMGLLE(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, int ODFPDPEEPNE)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x600275B")]
	[Address(RVA = "0xAA451D", Offset = "0xAA451D", VA = "0xAA451D")]
	public static DialogCheckboxList ShowCheckboxList(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		DialogCheckboxList result = default;
		return result;
	}

	[Token(Token = "0x600275C")]
	[Address(RVA = "0xAA461E", Offset = "0xAA461E", VA = "0xAA461E")]
	public static DialogCheckboxList CMBKPJFLAPF(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		DialogCheckboxList dialogCheckboxList = CreateCheckboxList();
		if ((object)dialogCheckboxList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogCheckboxList;
	}

	[Token(Token = "0x600275D")]
	[Address(RVA = "0xAA47BA", Offset = "0xAA47BA", VA = "0xAA47BA")]
	public static DialogProgress JCOBPPONPPL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600275E")]
	[Address(RVA = "0xAA4A6B", Offset = "0xAA4A6B", VA = "0xAA4A6B")]
	public static DialogDatePicker ShowDatePicker(int GCDBBHNKDGK, int HBEHNMIIAJA, int MNALAACLDGJ, Action<DateTime> GENFDIFLBDJ)
	{
		int num = 0;
		Color color = CMAFGEEMMGP.GLMEJIPANCO;
		DialogDatePicker result = default;
		return result;
	}

	[Token(Token = "0x600275F")]
	[Address(RVA = "0xAA4B1C", Offset = "0xAA4B1C", VA = "0xAA4B1C")]
	public static DialogProgress GFIMNJBKMEO(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = false)
	{
		DialogProgress dialogProgress = NHGIBDKENPO();
		if ((object)dialogProgress != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogProgress;
	}

	[Token(Token = "0x6002760")]
	[Address(RVA = "0xAA328D", Offset = "0xAA328D", VA = "0xAA328D")]
	public static DialogSimpleList ShowSimpleList(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		DialogSimpleList dialogSimpleList = CreateSimpleList();
		if ((object)dialogSimpleList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogSimpleList;
	}

	[Token(Token = "0x6002761")]
	[Address(RVA = "0xAA4E7F", Offset = "0xAA4E7F", VA = "0xAA4E7F")]
	public static DialogRadioList JALMOJDPNJC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002762")]
	[Address(RVA = "0xAA4F6C", Offset = "0xAA4F6C", VA = "0xAA4F6C")]
	public static DialogCheckboxList FJKHBBGHFHB(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN = "OK")
	{
		int num = 0;
		DialogCheckboxList result = default;
		return result;
	}

	[Token(Token = "0x6002763")]
	[Address(RVA = "0xAA4FB2", Offset = "0xAA4FB2", VA = "0xAA4FB2")]
	public static DialogDatePicker ShowDatePicker(int GCDBBHNKDGK, int HBEHNMIIAJA, int MNALAACLDGJ, Action<DateTime> GENFDIFLBDJ, Action CDIFGNANELJ, Color LGPKKGAABHN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002764")]
	[Address(RVA = "0xAA5151", Offset = "0xAA5151", VA = "0xAA5151")]
	public static DialogPrompt ShowPrompt(string OFPNCOOKNKH, string JMMNDFLOGPP, Action<string, string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		DialogPrompt dialogPrompt = CreatePrompt();
		if ((object)dialogPrompt != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogPrompt;
	}

	[Token(Token = "0x6002765")]
	[Address(RVA = "0xAA5282", Offset = "0xAA5282", VA = "0xAA5282")]
	public static DialogTimePicker ShowTimePicker(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002766")]
	[Address(RVA = "0xAA542E", Offset = "0xAA542E", VA = "0xAA542E")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6002767")]
	[Address(RVA = "0xAA5475", Offset = "0xAA5475", VA = "0xAA5475")]
	private void Awake()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		GameObject gameObject = default;
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6002768")]
	[Address(RVA = "0xAA59E2", Offset = "0xAA59E2", VA = "0xAA59E2")]
	public DialogManager()
	{
	}

	[Token(Token = "0x6002769")]
	[Address(RVA = "0xAA5A08", Offset = "0xAA5A08", VA = "0xAA5A08")]
	public static DialogProgress ShowProgressCircular(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = false)
	{
		DialogProgress dialogProgress = CreateProgressCircular();
		if ((object)dialogProgress != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogProgress;
	}

	[Token(Token = "0x600276A")]
	[Address(RVA = "0xAA5AA2", Offset = "0xAA5AA2", VA = "0xAA5AA2")]
	public static DialogPrompt MOMGBHNFDIN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600276B")]
	[Address(RVA = "0xAA5B8F", Offset = "0xAA5B8F", VA = "0xAA5B8F")]
	private void PJDHCCLHFDK()
	{
	}

	[Token(Token = "0x600276C")]
	[Address(RVA = "0xAA5BD6", Offset = "0xAA5BD6", VA = "0xAA5BD6")]
	public static DialogPrompt LHALMCILIAF(string OFPNCOOKNKH, string JMMNDFLOGPP, Action<string, string> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		DialogPrompt dialogPrompt = CreatePrompt();
		if ((object)dialogPrompt != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogPrompt;
	}

	[Token(Token = "0x600276D")]
	[Address(RVA = "0xAA5D07", Offset = "0xAA5D07", VA = "0xAA5D07")]
	public static DialogProgress ShowProgressCircular(string CDMOCJCOLGK)
	{
		int num = 0;
		DialogProgress result = default;
		return result;
	}

	[Token(Token = "0x600276E")]
	[Address(RVA = "0xAA37C5", Offset = "0xAA37C5", VA = "0xAA37C5")]
	public static DialogRadioList CreateRadioList()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600276F")]
	[Address(RVA = "0xAA5D37", Offset = "0xAA5D37", VA = "0xAA5D37")]
	private void BNFJDHLOMNK()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		GameObject gameObject = default;
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x6002770")]
	[Address(RVA = "0xAA62AB", Offset = "0xAA62AB", VA = "0xAA62AB")]
	public static DialogRadioList CGBJFCBELGE(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN = "OK")
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002771")]
	[Address(RVA = "0xAA62F9", Offset = "0xAA62F9", VA = "0xAA62F9")]
	public static DialogRadioList BCMAGLFOPBE(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN = "OK")
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002772")]
	[Address(RVA = "0xAA4BB6", Offset = "0xAA4BB6", VA = "0xAA4BB6")]
	public static DialogProgress NHGIBDKENPO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002773")]
	[Address(RVA = "0xAA3E0B", Offset = "0xAA3E0B", VA = "0xAA3E0B")]
	public static DialogAlert CreateAlert()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002774")]
	[Address(RVA = "0xAA64E1", Offset = "0xAA64E1", VA = "0xAA64E1")]
	public static DialogSimpleList ShowSimpleList(string[] LADHFJLPELE, Action<int> HCLPKHMMIEH)
	{
		int num = 0;
		DialogSimpleList result = default;
		return result;
	}

	[Token(Token = "0x6002775")]
	[Address(RVA = "0xAA6515", Offset = "0xAA6515", VA = "0xAA6515")]
	public static DialogRadioList ShowRadioList(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002776")]
	[Address(RVA = "0xAA656B", Offset = "0xAA656B", VA = "0xAA656B")]
	public static DialogSimpleList CJPIOKJIEEI(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH)
	{
		int num = 0;
		DialogSimpleList result = default;
		return result;
	}

	[Token(Token = "0x6002777")]
	[Address(RVA = "0xAA4427", Offset = "0xAA4427", VA = "0xAA4427")]
	public static DialogRadioList CHNNGIBPKAM(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, int ODFPDPEEPNE)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002778")]
	[Address(RVA = "0xAA33FB", Offset = "0xAA33FB", VA = "0xAA33FB")]
	public static DialogPrompt CreatePrompt()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002779")]
	[Address(RVA = "0xAA659F", Offset = "0xAA659F", VA = "0xAA659F")]
	private void HGOFHFFMCDF()
	{
	}

	[Token(Token = "0x600277A")]
	[Address(RVA = "0xAA65E6", Offset = "0xAA65E6", VA = "0xAA65E6")]
	public static DialogSimpleList IFFIPOPPFKN(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		DialogSimpleList dialogSimpleList = MLGEBFDHPCB();
		if ((object)dialogSimpleList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogSimpleList;
	}

	[Token(Token = "0x600277B")]
	[Address(RVA = "0xAA6767", Offset = "0xAA6767", VA = "0xAA6767")]
	public static DialogSimpleList FDJCAABFLON(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		DialogSimpleList dialogSimpleList = CreateSimpleList();
		if ((object)dialogSimpleList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogSimpleList;
	}

	[Token(Token = "0x600277C")]
	[Address(RVA = "0xAA6D59", Offset = "0xAA6D59", VA = "0xAA6D59")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600277D")]
	[Address(RVA = "0xAA6DA0", Offset = "0xAA6DA0", VA = "0xAA6DA0")]
	public static DialogProgress ShowProgressLinear(string CDMOCJCOLGK)
	{
		int num = 0;
		DialogProgress result = default;
		return result;
	}

	[Token(Token = "0x600277E")]
	[Address(RVA = "0xAA6DD0", Offset = "0xAA6DD0", VA = "0xAA6DD0")]
	public static DialogSimpleList EALCACGHKBC(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		DialogSimpleList dialogSimpleList = CreateSimpleList();
		if ((object)dialogSimpleList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogSimpleList;
	}

	[Token(Token = "0x600277F")]
	[Address(RVA = "0xAA6E64", Offset = "0xAA6E64", VA = "0xAA6E64")]
	public static DialogTimePicker ShowTimePicker(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ)
	{
		int num = 0;
		Color color = CMAFGEEMMGP.GLMEJIPANCO;
		DialogTimePicker result = default;
		return result;
	}

	[Token(Token = "0x6002780")]
	[Address(RVA = "0xAA6F24", Offset = "0xAA6F24", VA = "0xAA6F24")]
	public static DialogAlert ShowAlert(string CDMOCJCOLGK, Action DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		DialogAlert result = default;
		return result;
	}

	[Token(Token = "0x6002781")]
	[Address(RVA = "0x1FE381", Offset = "0x1FE381", VA = "0x1FE381")]
	public static T CreateCustomDialog<T>(string PJBNHBKGFGH) where T : MaterialDialog
	{
		GameObject gameObject = default;
		while (true)
		{
			int num = 0;
			if ((object)CKCJMDCMBGB == null)
			{
			}
			int num2 = 0;
			if ((object)gameObject == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6002782")]
	[Address(RVA = "0xA948C5", Offset = "0xA948C5", VA = "0xA948C5")]
	public static RectTransform OFLGAJMOICD()
	{
		DialogManager dialogManager = HAEOINDPBCB();
		if ((object)dialogManager == null)
		{
		}
		RectTransform lCCJFBKCPBN = dialogManager.LCCJFBKCPBN;
		int num = 0;
		bool flag = default;
		if (flag)
		{
			DialogManager dialogManager2 = CKCJMDCMBGB;
			if ((object)CKCJMDCMBGB == null)
			{
			}
			int num2 = 0;
			if ((object)dialogManager2 == null)
			{
			}
			Transform transform = default;
			if ((object)transform != null)
			{
			}
			dialogManager2.LCCJFBKCPBN = (RectTransform)transform;
		}
		DialogManager dialogManager3 = HAEOINDPBCB();
		if ((object)dialogManager3 == null)
		{
		}
		return dialogManager3.LCCJFBKCPBN;
	}

	[SpecialName]
	[Token(Token = "0x6002783")]
	[Address(RVA = "0xAA2137", Offset = "0xAA2137", VA = "0xAA2137")]
	private static DialogManager HAEOINDPBCB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002784")]
	[Address(RVA = "0xAA73C1", Offset = "0xAA73C1", VA = "0xAA73C1")]
	public static DialogSimpleList NNHIHIAMGPC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002785")]
	[Address(RVA = "0xAA456F", Offset = "0xAA456F", VA = "0xAA456F")]
	public static DialogCheckboxList ShowCheckboxList(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, Action KCCGKCBKJPF, string GGKJDCGKCFG)
	{
		DialogCheckboxList dialogCheckboxList = CreateCheckboxList();
		if ((object)dialogCheckboxList != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogCheckboxList;
	}

	[Token(Token = "0x6002786")]
	[Address(RVA = "0xAA5596", Offset = "0xAA5596", VA = "0xAA5596")]
	private void IOOHHMELJBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002787")]
	[Address(RVA = "0xAA74AE", Offset = "0xAA74AE", VA = "0xAA74AE")]
	public static DialogProgress CHMLMEBPBMN(string CDMOCJCOLGK)
	{
		int num = 0;
		DialogProgress result = default;
		return result;
	}

	[Token(Token = "0x6002788")]
	[Address(RVA = "0xAA74E2", Offset = "0xAA74E2", VA = "0xAA74E2")]
	public static DialogCheckboxList BEOEIEHPJHC(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		DialogCheckboxList result = default;
		return result;
	}

	[Token(Token = "0x6002789")]
	[Address(RVA = "0xAA41B5", Offset = "0xAA41B5", VA = "0xAA41B5")]
	public static DialogSimpleList LKDLICNIIFE(string[] LADHFJLPELE, Action<int> HCLPKHMMIEH, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		List<OptionData> list = default;
		while (list != null)
		{
		}
		DialogSimpleList result = default;
		return result;
	}

	[Token(Token = "0x600278A")]
	[Address(RVA = "0xAA6F76", Offset = "0xAA6F76", VA = "0xAA6F76")]
	private void IABFJONOFEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600278B")]
	[Address(RVA = "0xAA667A", Offset = "0xAA667A", VA = "0xAA667A")]
	public static DialogSimpleList MLGEBFDHPCB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600278C")]
	[Address(RVA = "0xAA7534", Offset = "0xAA7534", VA = "0xAA7534")]
	public static DialogCheckboxList ENKKIIODLJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600278D")]
	[Address(RVA = "0xAA5E58", Offset = "0xAA5E58", VA = "0xAA5E58")]
	private void CEHJEODIPCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600278E")]
	[Address(RVA = "0xAA7621", Offset = "0xAA7621", VA = "0xAA7621")]
	public static DialogSimpleList ShowSimpleList(OptionDataList JPNEIFBOMHB, Action<int> HCLPKHMMIEH)
	{
		int num = 0;
		DialogSimpleList result = default;
		return result;
	}

	[Token(Token = "0x600278F")]
	[Address(RVA = "0xAA7655", Offset = "0xAA7655", VA = "0xAA7655")]
	public static DialogSimpleList HNFJKBBIKOP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002790")]
	[Address(RVA = "0xAA4127", Offset = "0xAA4127", VA = "0xAA4127")]
	public static DialogRadioList ShowRadioList(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, int ODFPDPEEPNE)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002792")]
	[Address(RVA = "0xAA7742", Offset = "0xAA7742", VA = "0xAA7742")]
	public static DialogProgress FHLEGJJKGLM(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, bool LOHJCDGIGJA = false)
	{
		DialogProgress dialogProgress = NHGIBDKENPO();
		if ((object)dialogProgress != null)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		return dialogProgress;
	}

	[Token(Token = "0x6002793")]
	[Address(RVA = "0xAA7992", Offset = "0xAA7992", VA = "0xAA7992")]
	public static DialogRadioList EPMMFFKNNFK(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN = "OK")
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002794")]
	[Address(RVA = "0xAA44C3", Offset = "0xAA44C3", VA = "0xAA44C3")]
	public static DialogRadioList ECKOCAHOEFP(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, int ODFPDPEEPNE)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x6002795")]
	[Address(RVA = "0xAA1A05", Offset = "0xAA1A05", VA = "0xAA1A05")]
	public static DialogSimpleList CreateSimpleList()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002797")]
	[Address(RVA = "0xAA79E0", Offset = "0xAA79E0", VA = "0xAA79E0")]
	public static DialogTimePicker OFBCIFLCHNJ(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ)
	{
		int num = 0;
		Color color = CMAFGEEMMGP.GLMEJIPANCO;
		DialogTimePicker result = default;
		return result;
	}

	[Token(Token = "0x6002798")]
	[Address(RVA = "0xAA7C4C", Offset = "0xAA7C4C", VA = "0xAA7C4C")]
	public static DialogAlert ABCBLJFLGPI(string CDMOCJCOLGK, Action DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		DialogAlert result = default;
		return result;
	}

	[Token(Token = "0x6002799")]
	[Address(RVA = "0xAA7C9E", Offset = "0xAA7C9E", VA = "0xAA7C9E")]
	public static DialogRadioList ShowRadioList(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN = "OK")
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x600279A")]
	[Address(RVA = "0xAA7CE8", Offset = "0xAA7CE8", VA = "0xAA7CE8")]
	public static DialogRadioList MEOGMINFKGP(string[] LADHFJLPELE, Action<int> DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ, int ODFPDPEEPNE)
	{
		int num = 0;
		DialogRadioList result = default;
		return result;
	}

	[Token(Token = "0x600279B")]
	[Address(RVA = "0xAA7AA0", Offset = "0xAA7AA0", VA = "0xAA7AA0")]
	public static DialogTimePicker DKDKAAMHDMJ(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600279C")]
	[Address(RVA = "0xAA7D42", Offset = "0xAA7D42", VA = "0xAA7D42")]
	public static DialogAlert CAILOAPPCKL(string CDMOCJCOLGK, Action DHIBNJGHGPP, string JNLAEEBNDIN, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		DialogAlert result = default;
		return result;
	}

	[Token(Token = "0x600279D")]
	[Address(RVA = "0xAA46CD", Offset = "0xAA46CD", VA = "0xAA46CD")]
	public static DialogCheckboxList CreateCheckboxList()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600279E")]
	[Address(RVA = "0xAA7D94", Offset = "0xAA7D94", VA = "0xAA7D94")]
	public static DialogCheckboxList ShowCheckboxList(string[] LADHFJLPELE, Action<bool[]> DHIBNJGHGPP, string JNLAEEBNDIN = "OK")
	{
		int num = 0;
		DialogCheckboxList result = default;
		return result;
	}

	[Token(Token = "0x600279F")]
	[Address(RVA = "0xAA7DDA", Offset = "0xAA7DDA", VA = "0xAA7DDA")]
	public static DialogAlert ShowAlert(string CDMOCJCOLGK, string EAGEOILLDBD, ImageData PIKBDGLEEEJ)
	{
		int num = 0;
		DialogAlert result = default;
		return result;
	}
}
