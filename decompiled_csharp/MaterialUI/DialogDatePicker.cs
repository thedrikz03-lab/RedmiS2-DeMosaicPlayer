using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000B7")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogDatePicker : MaterialDialog
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000432")]
	[SerializeField]
	private Text m_TextDate;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000433")]
	[SerializeField]
	private Text m_TextMonth;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000434")]
	[SerializeField]
	private Text m_TextYear;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000435")]
	[SerializeField]
	private CanvasGroup m_CalendarCanvasGroup;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000436")]
	[SerializeField]
	private CanvasGroup m_YearCanvasGroup;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000437")]
	[SerializeField]
	private DialogDatePickerYearList m_DatePickerYearList;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000438")]
	[SerializeField]
	private Text[] m_DatePickerDayTexts;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000439")]
	[SerializeField]
	private DialogDatePickerDayItem[] m_DatePickerDayItems;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400043A")]
	[SerializeField]
	private Image m_Header;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400043B")]
	private DateTime GEJPDBIPAOK;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400043C")]
	private DayOfWeek HINAEKHHNDP;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400043D")]
	private CultureInfo ACFHFOBNPGE;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400043E")]
	private string DKFEEPHOMGL;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400043F")]
	private Action<DateTime> HCHDDJANKDO;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000440")]
	private Action NAJBCGHFMGG;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000441")]
	private Vector2 GABHGFGAGPD;

	[Token(Token = "0x17000162")]
	public Text FJJLDADMNFD
	{
		[Token(Token = "0x600159F")]
		[Address(RVA = "0xA9C128", Offset = "0xA9C128", VA = "0xA9C128")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000163")]
	public Text FCAFJEDHDGF
	{
		[Token(Token = "0x6001584")]
		[Address(RVA = "0xA9A00A", Offset = "0xA9A00A", VA = "0xA9A00A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000164")]
	public Text IIMIFMLMFMI
	{
		[Token(Token = "0x6001579")]
		[Address(RVA = "0xA99526", Offset = "0xA99526", VA = "0xA99526")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000165")]
	public Image FHNBLFADONO
	{
		[Token(Token = "0x6001578")]
		[Address(RVA = "0xA9951E", Offset = "0xA9951E", VA = "0xA9951E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001591")]
		[Address(RVA = "0xA9B615", Offset = "0xA9B615", VA = "0xA9B615")]
		set
		{
		}
	}

	[Token(Token = "0x17000166")]
	public DateTime AFAFFNHBGBG
	{
		[Token(Token = "0x6001587")]
		[Address(RVA = "0xA9A70A", Offset = "0xA9A70A", VA = "0xA9A70A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001580")]
		[Address(RVA = "0xA99F12", Offset = "0xA99F12", VA = "0xA99F12")]
		set
		{
		}
	}

	[Token(Token = "0x17000167")]
	public DayOfWeek NKPAELMBDFG
	{
		[Token(Token = "0x600159C")]
		[Address(RVA = "0xA9BAD7", Offset = "0xA9BAD7", VA = "0xA9BAD7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000168")]
	public CultureInfo MHAJINPPJAG
	{
		[Token(Token = "0x6001585")]
		[Address(RVA = "0xA9A012", Offset = "0xA9A012", VA = "0xA9A012")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000169")]
	public string ONOCOJFCGHC
	{
		[Token(Token = "0x6001596")]
		[Address(RVA = "0xA9B8AD", Offset = "0xA9B8AD", VA = "0xA9B8AD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6001575")]
	[Address(RVA = "0xA98CC9", Offset = "0xA98CC9", VA = "0xA98CC9")]
	public void ABIEKMDGHFF(int GCDBBHNKDGK, int HBEHNMIIAJA, int MNALAACLDGJ, Action<DateTime> GENFDIFLBDJ, Action CDIFGNANELJ, Color LGPKKGAABHN)
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001576")]
	[Address(RVA = "0xA99494", Offset = "0xA99494", VA = "0xA99494")]
	private void Awake()
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001577")]
	[Address(RVA = "0xA994F0", Offset = "0xA994F0", VA = "0xA994F0")]
	private string AKJKKCAKJPJ(DateTime OMICHBGGODA)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600157A")]
	[Address(RVA = "0xA9952E", Offset = "0xA9952E", VA = "0xA9952E")]
	public void SetDateFormatPattern(string ONOCOJFCGHC)
	{
	}

	[Token(Token = "0x600157B")]
	[Address(RVA = "0xA99693", Offset = "0xA99693", VA = "0xA99693")]
	public void OnYearClicked()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
		int num2 = default;
		if (num2 == 0)
		{
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num6 = 0;
		if (num2 != 0)
		{
		}
	}

	[Token(Token = "0x600157C")]
	[Address(RVA = "0xA99DA0", Offset = "0xA99DA0", VA = "0xA99DA0")]
	private void GIEOFJDJDEO(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x600157D")]
	[Address(RVA = "0xA99DF0", Offset = "0xA99DF0", VA = "0xA99DF0")]
	[CompilerGenerated]
	private void AFHBBPHFBNA()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x600157E")]
	[Address(RVA = "0xA99E52", Offset = "0xA99E52", VA = "0xA99E52")]
	private string OICBKCECEHE(DateTime OMICHBGGODA)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600157F")]
	[Address(RVA = "0xA99E80", Offset = "0xA99E80", VA = "0xA99E80")]
	public void OnButtonOkClicked()
	{
	}

	[Token(Token = "0x6001581")]
	[Address(RVA = "0xA99F47", Offset = "0xA99F47", VA = "0xA99F47")]
	private void HIHHEEFPFHF(DialogDatePickerDayItem AONFAEDKOBB, bool IDPIJFCCHLM)
	{
	}

	[Token(Token = "0x6001582")]
	[Address(RVA = "0xA99FB2", Offset = "0xA99FB2", VA = "0xA99FB2")]
	private void MLNFBIIDNHC(float IKMFIFIMNBJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001583")]
	[Address(RVA = "0xA9A002", Offset = "0xA9A002", VA = "0xA9A002")]
	public DayOfWeek IAEKDEGHFOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001586")]
	[Address(RVA = "0xA9A01A", Offset = "0xA9A01A", VA = "0xA9A01A")]
	private void DEKHJBNMKDH(List<DateTime> MNGOLJPAFNK)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x6001588")]
	[Address(RVA = "0xA99556", Offset = "0xA99556", VA = "0xA99556")]
	private void FHAKNFIELCB()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001589")]
	[Address(RVA = "0xA98DCD", Offset = "0xA98DCD", VA = "0xA98DCD")]
	public void SetDate(DateTime OMICHBGGODA)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x600158A")]
	[Address(RVA = "0xA9ADD3", Offset = "0xA9ADD3", VA = "0xA9ADD3")]
	private List<DateTime> AKLONPNOCLO(int GCDBBHNKDGK, int HBEHNMIIAJA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = DateTime.DaysInMonth(num3, num3);
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600158B")]
	[Address(RVA = "0xA9B010", Offset = "0xA9B010", VA = "0xA9B010")]
	private void NGHILBNGEBK(DialogDatePickerDayItem AONFAEDKOBB, bool IDPIJFCCHLM)
	{
	}

	[Token(Token = "0x600158C")]
	[Address(RVA = "0xA9AB32", Offset = "0xA9AB32", VA = "0xA9AB32")]
	private void JBAPDBEDABB(List<DateTime> MNGOLJPAFNK)
	{
		int num = 0;
		int num2 = 0;
		num2++;
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
	}

	[Token(Token = "0x600158D")]
	[Address(RVA = "0xA9B518", Offset = "0xA9B518", VA = "0xA9B518")]
	[CompilerGenerated]
	private void OFHAPBJPEJP(float IKMFIFIMNBJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x600158E")]
	[Address(RVA = "0xA9B568", Offset = "0xA9B568", VA = "0xA9B568")]
	public DateTime GOIGMAPPFII()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600158F")]
	[Address(RVA = "0xA9B582", Offset = "0xA9B582", VA = "0xA9B582")]
	[CompilerGenerated]
	private void FMAMFHLBGKA(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x6001590")]
	[Address(RVA = "0xA9B5D2", Offset = "0xA9B5D2", VA = "0xA9B5D2")]
	public void OnButtonCancelClicked()
	{
	}

	[Token(Token = "0x6001592")]
	[Address(RVA = "0xA9B621", Offset = "0xA9B621", VA = "0xA9B621")]
	public void OnNextMonthClicked()
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6001593")]
	[Address(RVA = "0xA9A724", Offset = "0xA9A724", VA = "0xA9A724")]
	private void CAGNGBBENCH()
	{
		int num = 0;
		int num2 = 0;
		ulong num3 = default;
		if (num3 == 0)
		{
		}
		string text = default;
		if (text == null)
		{
		}
		int num4 = 0;
		string text2 = default;
		if (text2 == null)
		{
		}
		if (num4 != 0)
		{
		}
	}

	[Token(Token = "0x6001594")]
	[Address(RVA = "0xA9B6E5", Offset = "0xA9B6E5", VA = "0xA9B6E5")]
	public void SetDayOfWeek(DayOfWeek NKPAELMBDFG, CultureInfo MHAJINPPJAG)
	{
	}

	[Token(Token = "0x6001595")]
	[Address(RVA = "0xA9B770", Offset = "0xA9B770", VA = "0xA9B770")]
	private void PBFEPMEEPAJ()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001597")]
	[Address(RVA = "0xA9B8B5", Offset = "0xA9B8B5", VA = "0xA9B8B5")]
	[CompilerGenerated]
	private void DMNAPHKGCLL(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x6001598")]
	[Address(RVA = "0xA9B905", Offset = "0xA9B905", VA = "0xA9B905")]
	public DialogDatePicker()
	{
	}

	[Token(Token = "0x6001599")]
	[Address(RVA = "0xA98E4B", Offset = "0xA98E4B", VA = "0xA98E4B")]
	public void EHHBHALFGHA()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[Token(Token = "0x600159A")]
	[Address(RVA = "0xA9B95C", Offset = "0xA9B95C", VA = "0xA9B95C")]
	public void OnPreviousMonthClicked()
	{
		int num = 0;
	}

	[Token(Token = "0x600159B")]
	[Address(RVA = "0xA9BA1A", Offset = "0xA9BA1A", VA = "0xA9BA1A")]
	public void EIOOOHKEACK()
	{
		int num = 0;
	}

	[Token(Token = "0x600159D")]
	[Address(RVA = "0xA9BADF", Offset = "0xA9BADF", VA = "0xA9BADF")]
	public void SetYear(int GCDBBHNKDGK)
	{
		bool flag = DateTime.IsLeapYear(0);
		if (!flag && flag && flag)
		{
			int num = 0;
		}
		int num2 = 0;
	}

	[Token(Token = "0x600159E")]
	[Address(RVA = "0xA9C0D8", Offset = "0xA9C0D8", VA = "0xA9C0D8")]
	[CompilerGenerated]
	private void IMOBJADLNJI(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x60015A0")]
	[Address(RVA = "0xA9930B", Offset = "0xA9930B", VA = "0xA9930B")]
	public void SetColor(Color LGPKKGAABHN)
	{
		int num = 0;
		num++;
		int num2 = 0;
	}

	[Token(Token = "0x60015A1")]
	[Address(RVA = "0xA9A8F4", Offset = "0xA9A8F4", VA = "0xA9A8F4")]
	private List<DateTime> ALALMIDEKNM(int GCDBBHNKDGK, int HBEHNMIIAJA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = DateTime.DaysInMonth(num3, num3);
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x60015A2")]
	[Address(RVA = "0xA9C25C", Offset = "0xA9C25C", VA = "0xA9C25C")]
	public void PHEMFDLEECG(Image PIABGLFGICC)
	{
	}

	[Token(Token = "0x60015A3")]
	[Address(RVA = "0xA9C268", Offset = "0xA9C268", VA = "0xA9C268")]
	public void Initialize(int GCDBBHNKDGK, int HBEHNMIIAJA, int MNALAACLDGJ, Action<DateTime> GENFDIFLBDJ, Action CDIFGNANELJ, Color LGPKKGAABHN)
	{
		int num = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x60015A4")]
	[Address(RVA = "0xA9C36C", Offset = "0xA9C36C", VA = "0xA9C36C")]
	private void DJIBNJFBOAJ(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x60015A5")]
	[Address(RVA = "0xA9BC20", Offset = "0xA9BC20", VA = "0xA9BC20")]
	public void OnDateClicked()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[Token(Token = "0x60015A6")]
	[Address(RVA = "0xA9C3BC", Offset = "0xA9C3BC", VA = "0xA9C3BC")]
	private void IOJICNABDLA()
	{
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num = 0;
	}
}
