using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000BB")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DialogTimePicker : MaterialDialog
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400044F")]
	[SerializeField]
	private Image m_ClockNeedle;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000450")]
	[SerializeField]
	private Text[] m_ClockTextArray;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000451")]
	[SerializeField]
	private Text m_TextAM;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000452")]
	[SerializeField]
	private Text m_TextPM;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000453")]
	[SerializeField]
	private Text m_TextHours;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000454")]
	[SerializeField]
	private Text m_TextMinutes;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000455")]
	private int BDMFPALABKJ;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000456")]
	private int CDKEHFNHHOG;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000457")]
	private bool LGPOGKBLLHG;

	[FieldOffset(Offset = "0x45")]
	[Token(Token = "0x4000458")]
	private bool LBDENAGHJGO;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000459")]
	private Action<DateTime> HCHDDJANKDO;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400045A")]
	[SerializeField]
	private MaterialButton m_AffirmativeButton;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400045B")]
	[SerializeField]
	private MaterialButton m_DismissiveButton;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400045C")]
	[SerializeField]
	private Image m_Header;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400045D")]
	[SerializeField]
	private VectorImage m_NeedleCenter;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400045E")]
	[SerializeField]
	private VectorImage m_NeedleEnd;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400045F")]
	[SerializeField]
	private DialogTimePickerClock m_timePickerClock;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000460")]
	private float EEIGMGFKPAJ;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000461")]
	private Text PGNLPBMADHO;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000462")]
	[SerializeField]
	private Text m_MaskedText;

	[Token(Token = "0x17000172")]
	public Image EMLGONIAEEP
	{
		[Token(Token = "0x60016D0")]
		[Address(RVA = "0xEDCA5A", Offset = "0xEDCA5A", VA = "0xEDCA5A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000173")]
	public Text[] DDACHODCOIM
	{
		[Token(Token = "0x6001656")]
		[Address(RVA = "0xED5F36", Offset = "0xED5F36", VA = "0xED5F36")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000174")]
	public Text FBFDJMEAKLO
	{
		[Token(Token = "0x600166F")]
		[Address(RVA = "0xED7B46", Offset = "0xED7B46", VA = "0xED7B46")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000175")]
	public Text FAEBDKMHOPD
	{
		[Token(Token = "0x60016F8")]
		[Address(RVA = "0xED756E", Offset = "0xED756E", VA = "0xED756E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000176")]
	public Text AFDGLJNFPCE
	{
		[Token(Token = "0x60016EF")]
		[Address(RVA = "0xED4AA2", Offset = "0xED4AA2", VA = "0xED4AA2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000177")]
	public Text NAHKOAJGCLP
	{
		[Token(Token = "0x600165C")]
		[Address(RVA = "0xED6A64", Offset = "0xED6A64", VA = "0xED6A64")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000178")]
	public int CLMCFBJHKMC
	{
		[Token(Token = "0x6001660")]
		[Address(RVA = "0xED72D8", Offset = "0xED72D8", VA = "0xED72D8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600166E")]
		[Address(RVA = "0xED7B1C", Offset = "0xED7B1C", VA = "0xED7B1C")]
		set
		{
		}
	}

	[Token(Token = "0x17000179")]
	public int FIAFPGIPOIF
	{
		[Token(Token = "0x60016B7")]
		[Address(RVA = "0xEDBA2D", Offset = "0xEDBA2D", VA = "0xEDBA2D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60016EC")]
		[Address(RVA = "0xEDA178", Offset = "0xEDA178", VA = "0xEDA178")]
		set
		{
		}
	}

	[Token(Token = "0x1700017A")]
	public bool BEPCHOELHEE
	{
		[Token(Token = "0x6001677")]
		[Address(RVA = "0xED8232", Offset = "0xED8232", VA = "0xED8232")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600165D")]
		[Address(RVA = "0xED6A6C", Offset = "0xED6A6C", VA = "0xED6A6C")]
		set
		{
		}
	}

	[Token(Token = "0x1700017B")]
	public bool DNMMHLOMIBI
	{
		[Token(Token = "0x600168C")]
		[Address(RVA = "0xED9CFE", Offset = "0xED9CFE", VA = "0xED9CFE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60016C9")]
		[Address(RVA = "0xEDC6C4", Offset = "0xEDC6C4", VA = "0xEDC6C4")]
		set
		{
		}
	}

	[Token(Token = "0x1700017C")]
	public Action<DateTime> GENFDIFLBDJ
	{
		[Token(Token = "0x60016DE")]
		[Address(RVA = "0xEDCEF4", Offset = "0xEDCEF4", VA = "0xEDCEF4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600168E")]
		[Address(RVA = "0xED9D21", Offset = "0xED9D21", VA = "0xED9D21")]
		set
		{
		}
	}

	[Token(Token = "0x1700017D")]
	public MaterialButton EINBAKOKPEP
	{
		[Token(Token = "0x6001676")]
		[Address(RVA = "0xED822A", Offset = "0xED822A", VA = "0xED822A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60016BA")]
		[Address(RVA = "0xEDBA82", Offset = "0xEDBA82", VA = "0xEDBA82")]
		set
		{
		}
	}

	[Token(Token = "0x1700017E")]
	public MaterialButton HEPFHHLIOGG
	{
		[Token(Token = "0x60016F0")]
		[Address(RVA = "0xEDD09F", Offset = "0xEDD09F", VA = "0xEDD09F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60016CA")]
		[Address(RVA = "0xEDC6F7", Offset = "0xEDC6F7", VA = "0xEDC6F7")]
		set
		{
		}
	}

	[Token(Token = "0x1700017F")]
	public Image FHNBLFADONO
	{
		[Token(Token = "0x60016C5")]
		[Address(RVA = "0xEDC3E1", Offset = "0xEDC3E1", VA = "0xEDC3E1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600166A")]
		[Address(RVA = "0xED7A87", Offset = "0xED7A87", VA = "0xED7A87")]
		set
		{
		}
	}

	[Token(Token = "0x17000180")]
	public VectorImage LCJNGFNLILK
	{
		[Token(Token = "0x6001674")]
		[Address(RVA = "0xED7F57", Offset = "0xED7F57", VA = "0xED7F57")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001702")]
		[Address(RVA = "0xEDD71C", Offset = "0xEDD71C", VA = "0xEDD71C")]
		set
		{
		}
	}

	[Token(Token = "0x17000181")]
	public VectorImage GEECJLBAEKP
	{
		[Token(Token = "0x6001647")]
		[Address(RVA = "0xED4CBA", Offset = "0xED4CBA", VA = "0xED4CBA")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60016F6")]
		[Address(RVA = "0xEDD6D7", Offset = "0xEDD6D7", VA = "0xEDD6D7")]
		set
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001640")]
	[Address(RVA = "0xED44C6", Offset = "0xED44C6", VA = "0xED44C6")]
	public Image CMIIEINFGIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001641")]
	[Address(RVA = "0xED44CE", Offset = "0xED44CE", VA = "0xED44CE")]
	private float GEFHGPJCEIF(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001642")]
	[Address(RVA = "0xED44E8", Offset = "0xED44E8", VA = "0xED44E8")]
	private int CLGIOBMBAGB(float LIEGCKKOACB)
	{
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[Token(Token = "0x6001643")]
	[Address(RVA = "0xED458F", Offset = "0xED458F", VA = "0xED458F")]
	public void BPOBIIIIJMD(int ONNIHCIKCBL, int HOEKOOJBIEB)
	{
	}

	[Token(Token = "0x6001644")]
	[Address(RVA = "0xED47B6", Offset = "0xED47B6", VA = "0xED47B6")]
	private void DJNNBKCDELG()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001645")]
	[Address(RVA = "0xED4CA2", Offset = "0xED4CA2", VA = "0xED4CA2")]
	public Text JKIDMPFIIHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001646")]
	[Address(RVA = "0xED4CAA", Offset = "0xED4CAA", VA = "0xED4CAA")]
	private void PLDKAEIABAB(float LIEGCKKOACB)
	{
	}

	[Token(Token = "0x6001648")]
	[Address(RVA = "0xED4CC2", Offset = "0xED4CC2", VA = "0xED4CC2")]
	private void OIFPCNJAKPN()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001649")]
	[Address(RVA = "0xED4DCE", Offset = "0xED4DCE", VA = "0xED4DCE")]
	public Action<DateTime> IKNHBFEEEEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600164A")]
	[Address(RVA = "0xED4DD6", Offset = "0xED4DD6", VA = "0xED4DD6")]
	public void MPJLMPNFIND(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		//IL_000c: Expected I8, but got I4
		int num = 0;
		uint num2 = num2 + num2;
		long num3 = (int)(num2 * 50);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if ((object)NONFPINJOEI != null)
		{
		}
	}

	[Token(Token = "0x600164B")]
	[Address(RVA = "0xED526D", Offset = "0xED526D", VA = "0xED526D")]
	private float KGFLENCNIKN(int HOEKOOJBIEB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600164C")]
	[Address(RVA = "0xED52A9", Offset = "0xED52A9", VA = "0xED52A9")]
	public void EELDKILFDOE(VectorImage PIABGLFGICC)
	{
	}

	[Token(Token = "0x600164D")]
	[Address(RVA = "0xED52B5", Offset = "0xED52B5", VA = "0xED52B5")]
	private void PPEOMGMPIFE()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x600164E")]
	[Address(RVA = "0xED5591", Offset = "0xED5591", VA = "0xED5591")]
	public void MJGPIODDOGJ(VectorImage PIABGLFGICC)
	{
	}

	[Token(Token = "0x600164F")]
	[Address(RVA = "0xED559D", Offset = "0xED559D", VA = "0xED559D", Slot = "8")]
	public virtual void FLANGDKPIKB()
	{
		//IL_000b: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		Action b = default;
		if (Delegate.Combine((Delegate)0, b) != null)
		{
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001650")]
	[Address(RVA = "0xED56C3", Offset = "0xED56C3", VA = "0xED56C3")]
	public void CBIPFECCIPC(VectorImage PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001651")]
	[Address(RVA = "0xED56CF", Offset = "0xED56CF", VA = "0xED56CF")]
	public Image PKHKOHFGLIJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001652")]
	[Address(RVA = "0xED56D7", Offset = "0xED56D7", VA = "0xED56D7")]
	public void FICNPAHFHHO(Image PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001653")]
	[Address(RVA = "0xED56E3", Offset = "0xED56E3", VA = "0xED56E3")]
	private void MCGNBOCBIJO()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001654")]
	[Address(RVA = "0xED59B7", Offset = "0xED59B7", VA = "0xED59B7")]
	public void GACGKLHMOGK()
	{
	}

	[Token(Token = "0x6001655")]
	[Address(RVA = "0xED5CAC", Offset = "0xED5CAC", VA = "0xED5CAC")]
	public void SetColor(Color LGPKKGAABHN)
	{
		MaterialRipple materialRipple = default;
		if ((object)materialRipple == null)
		{
		}
		RippleData rippleData = default;
		if (rippleData == null)
		{
		}
		if (rippleData == null)
		{
		}
		MaterialRipple materialRipple2 = default;
		if ((object)materialRipple2 == null)
		{
		}
		RippleData rippleData2 = default;
		if (rippleData2 != null)
		{
		}
	}

	[Token(Token = "0x6001657")]
	[Address(RVA = "0xED5F3E", Offset = "0xED5F3E", VA = "0xED5F3E")]
	private void Update()
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num = 0;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Euler(euler);
		float deltaTime = Time.deltaTime;
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		if ((object)transform2 == null)
		{
		}
		Transform transform3 = default;
		if ((object)transform3 == null)
		{
		}
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		int num3 = default;
		if (num3 == 0)
		{
		}
		if ((object)transform == null)
		{
		}
		Transform transform4 = base.transform;
		if ((object)transform4 == null)
		{
		}
		int num4 = 0;
		Transform transform5 = default;
		if ((object)transform5 == null)
		{
		}
		if ((object)transform5 == null)
		{
		}
		if ((object)transform4 == null)
		{
		}
		Transform transform6 = default;
		if ((object)transform6 == null)
		{
		}
		int num5 = 0;
		Transform transform7 = default;
		if ((object)transform7 == null)
		{
		}
		if ((object)transform7 == null)
		{
		}
		if ((object)transform6 != null)
		{
		}
	}

	[Token(Token = "0x6001658")]
	[Address(RVA = "0xED6415", Offset = "0xED6415", VA = "0xED6415")]
	private void GKEFJKBLMHE()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001659")]
	[Address(RVA = "0xED66E9", Offset = "0xED66E9", VA = "0xED66E9")]
	private int PKMPCHJNDFF(float LIEGCKKOACB)
	{
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[Token(Token = "0x600165A")]
	[Address(RVA = "0xED6788", Offset = "0xED6788", VA = "0xED6788")]
	private void KHOKPEMJOHE()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x600165B")]
	[Address(RVA = "0xED6A5C", Offset = "0xED6A5C", VA = "0xED6A5C")]
	public Text OMGLCALMLDM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600165E")]
	[Address(RVA = "0xED7035", Offset = "0xED7035", VA = "0xED7035")]
	private void HHOMBFIJICH()
	{
	}

	[Token(Token = "0x600165F")]
	[Address(RVA = "0xED70E5", Offset = "0xED70E5", VA = "0xED70E5")]
	public void OnButtonOkClicked()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x6001661")]
	[Address(RVA = "0xED72E0", Offset = "0xED72E0", VA = "0xED72E0")]
	private float HPHNLNFNEEP(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001662")]
	[Address(RVA = "0xED72FF", Offset = "0xED72FF", VA = "0xED72FF")]
	public Image PBHFCKBOHHP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001663")]
	[Address(RVA = "0xED7307", Offset = "0xED7307", VA = "0xED7307")]
	public void GEEODCNJIEM()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001664")]
	[Address(RVA = "0xED4A8A", Offset = "0xED4A8A", VA = "0xED4A8A")]
	public Text NOMFNPKIBLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001665")]
	[Address(RVA = "0xED74FA", Offset = "0xED74FA", VA = "0xED74FA")]
	private void BCCHDAPIKGG()
	{
	}

	[Token(Token = "0x6001666")]
	[Address(RVA = "0xED6A9F", Offset = "0xED6A9F", VA = "0xED6A9F")]
	public void OnAMClicked()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001667")]
	[Address(RVA = "0xED7576", Offset = "0xED7576", VA = "0xED7576")]
	public void BJNEKDGPOJP(VectorImage PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001668")]
	[Address(RVA = "0xED7582", Offset = "0xED7582", VA = "0xED7582")]
	private void CDLFBFEOOJN()
	{
		if (false)
		{
			int num = 0;
			int num2 = 0;
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[Token(Token = "0x6001669")]
	[Address(RVA = "0xED7792", Offset = "0xED7792", VA = "0xED7792")]
	public void OOGOOEIHECI()
	{
	}

	[SpecialName]
	[Token(Token = "0x600166B")]
	[Address(RVA = "0xED7A93", Offset = "0xED7A93", VA = "0xED7A93")]
	public VectorImage CHOIOFKEBKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600166C")]
	[Address(RVA = "0xED7A9B", Offset = "0xED7A9B", VA = "0xED7A9B")]
	public void PAGAODOPCOG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600166D")]
	[Address(RVA = "0xED7B10", Offset = "0xED7B10", VA = "0xED7B10")]
	public void NIOIPFKNLOE(Image PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001670")]
	[Address(RVA = "0xED7B4E", Offset = "0xED7B4E", VA = "0xED7B4E")]
	public int ODPNBKNLKIG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001671")]
	[Address(RVA = "0xED7B56", Offset = "0xED7B56", VA = "0xED7B56")]
	public MaterialButton DOFDCNJHBHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001672")]
	[Address(RVA = "0xED7B5E", Offset = "0xED7B5E", VA = "0xED7B5E")]
	public void HGAFNFKAHNA()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001673")]
	[Address(RVA = "0xED7E31", Offset = "0xED7E31", VA = "0xED7E31", Slot = "5")]
	public override void Show()
	{
		//IL_000b: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		Action b = default;
		if (Delegate.Combine((Delegate)0, b) != null)
		{
			int num3 = 0;
		}
	}

	[Token(Token = "0x6001675")]
	[Address(RVA = "0xED7F5F", Offset = "0xED7F5F", VA = "0xED7F5F")]
	public void BFECKFADOII()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001678")]
	[Address(RVA = "0xED823B", Offset = "0xED823B", VA = "0xED823B")]
	public void DKGDHOPDBBM(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		//IL_000c: Expected I8, but got I4
		int num = 0;
		uint num2 = num2 + num2;
		long num3 = (int)(num2 * 21);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if ((object)NONFPINJOEI != null)
		{
		}
	}

	[Token(Token = "0x6001679")]
	[Address(RVA = "0xED86AC", Offset = "0xED86AC", VA = "0xED86AC")]
	private void GIGDKOJJBPG()
	{
		if (false)
		{
			int num = 0;
			int num2 = 0;
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[SpecialName]
	[Token(Token = "0x600167A")]
	[Address(RVA = "0xED8872", Offset = "0xED8872", VA = "0xED8872")]
	public bool OAIKLFPDIBJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600167B")]
	[Address(RVA = "0xED887B", Offset = "0xED887B", VA = "0xED887B")]
	private void NCHOEGGCMIM()
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num = 0;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Euler(euler);
		float deltaTime = Time.deltaTime;
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		if ((object)transform2 == null)
		{
		}
		Transform transform3 = default;
		if ((object)transform3 == null)
		{
		}
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		int num3 = default;
		if (num3 == 0)
		{
		}
		if ((object)transform == null)
		{
		}
		Transform transform4 = base.transform;
		if ((object)transform4 == null)
		{
		}
		int num4 = 0;
		Transform transform5 = default;
		if ((object)transform5 == null)
		{
		}
		if ((object)transform5 == null)
		{
		}
		if ((object)transform4 == null)
		{
		}
		Transform transform6 = default;
		if ((object)transform6 == null)
		{
		}
		int num5 = 0;
		Transform transform7 = default;
		if ((object)transform7 == null)
		{
		}
		if ((object)transform7 == null)
		{
		}
		if ((object)transform6 != null)
		{
		}
	}

	[Token(Token = "0x600167C")]
	[Address(RVA = "0xED8CBB", Offset = "0xED8CBB", VA = "0xED8CBB")]
	private void IHKGDHAPOFA()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x600167D")]
	[Address(RVA = "0xED9155", Offset = "0xED9155", VA = "0xED9155")]
	private void KFBDLJDDNKA()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x600167E")]
	[Address(RVA = "0xED9429", Offset = "0xED9429", VA = "0xED9429")]
	private float ABIFBFPIGGI(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600167F")]
	[Address(RVA = "0xED9443", Offset = "0xED9443", VA = "0xED9443", Slot = "9")]
	public virtual void DIPJPNCMPIL()
	{
		//IL_000b: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		Action b = default;
		if (Delegate.Combine((Delegate)0, b) != null)
		{
			int num3 = 0;
		}
	}

	[Token(Token = "0x6001680")]
	[Address(RVA = "0xED9569", Offset = "0xED9569", VA = "0xED9569")]
	public void OPGAIJAOECG(int ONNIHCIKCBL, int HOEKOOJBIEB)
	{
	}

	[Token(Token = "0x6001681")]
	[Address(RVA = "0xED95A5", Offset = "0xED95A5", VA = "0xED95A5")]
	public void LFOMJHPDHFO(Color LGPKKGAABHN)
	{
		MaterialRipple materialRipple = default;
		if ((object)materialRipple == null)
		{
		}
		RippleData rippleData = default;
		if (rippleData == null)
		{
		}
		if (rippleData == null)
		{
		}
		MaterialRipple materialRipple2 = default;
		if ((object)materialRipple2 == null)
		{
		}
		RippleData rippleData2 = default;
		if (rippleData2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001682")]
	[Address(RVA = "0xED982F", Offset = "0xED982F", VA = "0xED982F")]
	public void HPKIBJNOJAD(Action<DateTime> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001683")]
	[Address(RVA = "0xED983B", Offset = "0xED983B", VA = "0xED983B")]
	public int NCDCMLMFGJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001684")]
	[Address(RVA = "0xED9843", Offset = "0xED9843", VA = "0xED9843")]
	public MaterialButton KDDPNAKKLFA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001685")]
	[Address(RVA = "0xED8F8F", Offset = "0xED8F8F", VA = "0xED8F8F")]
	private void NLDONMIIFPM()
	{
		if (false)
		{
			int num = 0;
			int num2 = 0;
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001686")]
	[Address(RVA = "0xED984B", Offset = "0xED984B", VA = "0xED984B")]
	public void NAOOCAGAACN(VectorImage PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001687")]
	[Address(RVA = "0xED9857", Offset = "0xED9857", VA = "0xED9857")]
	public VectorImage KCMKJFAKMLK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001688")]
	[Address(RVA = "0xED985F", Offset = "0xED985F", VA = "0xED985F")]
	public void NENHGBJCGAF(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001689")]
	[Address(RVA = "0xED998C", Offset = "0xED998C", VA = "0xED998C")]
	private int HFFIHJGANEK(float LIEGCKKOACB)
	{
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[Token(Token = "0x600168A")]
	[Address(RVA = "0xED7ACE", Offset = "0xED7ACE", VA = "0xED7ACE")]
	public void ANDKPAAJAOM()
	{
	}

	[Token(Token = "0x600168B")]
	[Address(RVA = "0xED9A33", Offset = "0xED9A33", VA = "0xED9A33")]
	public void KONJONBHNGB()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x600168D")]
	[Address(RVA = "0xED7748", Offset = "0xED7748", VA = "0xED7748")]
	private void LHBOINKIKBG()
	{
	}

	[Token(Token = "0x600168F")]
	[Address(RVA = "0xED4AAA", Offset = "0xED4AAA", VA = "0xED4AAA")]
	private void JJFJAPMJKKK()
	{
		//IL_0013: Expected I8, but got I4
		int num = 0;
		int num2 = 0;
		uint num3 = num3 + num3;
		long num4 = (int)(num3 * 60);
		int num5 = 0;
	}

	[Token(Token = "0x6001690")]
	[Address(RVA = "0xED9D2D", Offset = "0xED9D2D", VA = "0xED9D2D")]
	private float NOGPBCKCHGA(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001691")]
	[Address(RVA = "0xED4A92", Offset = "0xED4A92", VA = "0xED4A92")]
	public Text JHJPFNPKEKE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001692")]
	[Address(RVA = "0xED9D4D", Offset = "0xED9D4D", VA = "0xED9D4D")]
	public void IGHHLNFEIAG(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001693")]
	[Address(RVA = "0xED9E79", Offset = "0xED9E79", VA = "0xED9E79")]
	public void LKHAOPADBEC(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		//IL_000c: Expected I8, but got I4
		int num = 0;
		uint num2 = num2 + num2;
		long num3 = (int)(num2 * 95);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if ((object)NONFPINJOEI != null)
		{
		}
	}

	[Token(Token = "0x6001694")]
	[Address(RVA = "0xED9FF5", Offset = "0xED9FF5", VA = "0xED9FF5")]
	public void Initialize(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		int num = 0;
		uint num2 = num2 + num2;
		num -= (int)num2;
		int num3 = 0;
		num3++;
		int num4 = 0;
		int num5 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num6 = 0;
		int num7 = 0;
		if ((object)NONFPINJOEI != null)
		{
		}
	}

	[Token(Token = "0x6001695")]
	[Address(RVA = "0xED7099", Offset = "0xED7099", VA = "0xED7099")]
	private float HJDAHIDNNDG(int HOEKOOJBIEB)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001696")]
	[Address(RVA = "0xEDA1A2", Offset = "0xEDA1A2", VA = "0xEDA1A2")]
	public bool KJLNIMJOHAN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001697")]
	[Address(RVA = "0xEDA1AB", Offset = "0xEDA1AB", VA = "0xEDA1AB")]
	public void OnHoursClicked()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001698")]
	[Address(RVA = "0xED83B9", Offset = "0xED83B9", VA = "0xED83B9")]
	public void MLMBDFKHCNK(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001699")]
	[Address(RVA = "0xEDA1CC", Offset = "0xEDA1CC", VA = "0xEDA1CC")]
	[CompilerGenerated]
	private void IFCJLCKDDKN()
	{
	}

	[Token(Token = "0x600169A")]
	[Address(RVA = "0xEDA2D8", Offset = "0xEDA2D8", VA = "0xEDA2D8")]
	public void OMJDOPADCKP()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x600169B")]
	[Address(RVA = "0xEDA5A3", Offset = "0xEDA5A3", VA = "0xEDA5A3")]
	private int BENFGDAGFOB(float LIEGCKKOACB)
	{
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[Token(Token = "0x600169C")]
	[Address(RVA = "0xEDA644", Offset = "0xEDA644", VA = "0xEDA644")]
	private void GKOPIOLMAOB()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x600169D")]
	[Address(RVA = "0xEDA918", Offset = "0xEDA918", VA = "0xEDA918")]
	public bool HNBMNILNDDH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600169E")]
	[Address(RVA = "0xEDA921", Offset = "0xEDA921", VA = "0xEDA921")]
	public void HNNKPFKBMOI(float LIEGCKKOACB)
	{
	}

	[Token(Token = "0x600169F")]
	[Address(RVA = "0xEDAB31", Offset = "0xEDAB31", VA = "0xEDAB31")]
	private void NKGBFGLIAPD()
	{
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num = 0;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Euler(euler);
		float deltaTime = Time.deltaTime;
		Transform transform2 = default;
		if ((object)transform2 == null)
		{
		}
		if ((object)transform2 == null)
		{
		}
		Transform transform3 = default;
		if ((object)transform3 == null)
		{
		}
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		int num3 = default;
		if (num3 == 0)
		{
		}
		if ((object)transform == null)
		{
		}
		Transform transform4 = base.transform;
		if ((object)transform4 == null)
		{
		}
		int num4 = 0;
		Transform transform5 = default;
		if ((object)transform5 == null)
		{
		}
		if ((object)transform5 == null)
		{
		}
		if ((object)transform4 == null)
		{
		}
		Transform transform6 = default;
		if ((object)transform6 == null)
		{
		}
		int num5 = 0;
		Transform transform7 = default;
		if ((object)transform7 == null)
		{
		}
		if ((object)transform7 == null)
		{
		}
		if ((object)transform6 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60016A0")]
	[Address(RVA = "0xED4F50", Offset = "0xED4F50", VA = "0xED4F50")]
	public void PEGKIFHEOPE(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016A1")]
	[Address(RVA = "0xEDAF6F", Offset = "0xEDAF6F", VA = "0xEDAF6F")]
	public Text OHKLDKFIOFO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016A2")]
	[Address(RVA = "0xEDA988", Offset = "0xEDA988", VA = "0xEDA988")]
	private int MBNPHJFFNMO(float LIEGCKKOACB)
	{
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[SpecialName]
	[Token(Token = "0x60016A3")]
	[Address(RVA = "0xEDAF77", Offset = "0xEDAF77", VA = "0xEDAF77")]
	public MaterialButton EAMFEHMIGMG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016A4")]
	[Address(RVA = "0xED4FE3", Offset = "0xED4FE3", VA = "0xED4FE3")]
	public void HPDKOBPGFCM(Color LGPKKGAABHN)
	{
		MaterialRipple materialRipple = default;
		if ((object)materialRipple == null)
		{
		}
		RippleData rippleData = default;
		if (rippleData == null)
		{
		}
		if (rippleData == null)
		{
		}
		MaterialRipple materialRipple2 = default;
		if ((object)materialRipple2 == null)
		{
		}
		RippleData rippleData2 = default;
		if (rippleData2 != null)
		{
		}
	}

	[Token(Token = "0x60016A5")]
	[Address(RVA = "0xEDAF7F", Offset = "0xEDAF7F", VA = "0xEDAF7F")]
	private void MPCKFMNCNKI()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016A6")]
	[Address(RVA = "0xED7E29", Offset = "0xED7E29", VA = "0xED7E29")]
	public Text GMPDICNOGGD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016A7")]
	[Address(RVA = "0xEDB253", Offset = "0xEDB253", VA = "0xEDB253")]
	public void JBNIDCNGMCB()
	{
	}

	[Token(Token = "0x60016A8")]
	[Address(RVA = "0xEDB274", Offset = "0xEDB274", VA = "0xEDB274")]
	private void EGPBIAEKLEC()
	{
		if (false)
		{
			int num = 0;
			int num2 = 0;
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
	}

	[Token(Token = "0x60016A9")]
	[Address(RVA = "0xED707F", Offset = "0xED707F", VA = "0xED707F")]
	private float INLLBAKFPGP(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016AA")]
	[Address(RVA = "0xEDB43A", Offset = "0xEDB43A", VA = "0xEDB43A")]
	public Image AINJOGPOJKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016AB")]
	[Address(RVA = "0xED9889", Offset = "0xED9889", VA = "0xED9889")]
	private void NFEEILKGJOK(int HOEKOOJBIEB, bool DFAAMHFFFKJ = true)
	{
		int num = 0;
		num++;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x60016AC")]
	[Address(RVA = "0xEDB48C", Offset = "0xEDB48C", VA = "0xEDB48C")]
	private void ACFOMDBLHCF()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016AD")]
	[Address(RVA = "0xEDB760", Offset = "0xEDB760", VA = "0xEDB760")]
	public VectorImage BHJMALNJGKK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016AE")]
	[Address(RVA = "0xEDB768", Offset = "0xEDB768", VA = "0xEDB768")]
	public void FDFNBKADKID(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60016AF")]
	[Address(RVA = "0xEDB7BC", Offset = "0xEDB7BC", VA = "0xEDB7BC")]
	public void SetAngle(float LIEGCKKOACB)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016B0")]
	[Address(RVA = "0xEDB823", Offset = "0xEDB823", VA = "0xEDB823")]
	public void EFFJOABKFIG(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60016B1")]
	[Address(RVA = "0xEDB856", Offset = "0xEDB856", VA = "0xEDB856")]
	public void MCNKGMANHPI(float LIEGCKKOACB)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016B2")]
	[Address(RVA = "0xED4F7A", Offset = "0xED4F7A", VA = "0xED4F7A")]
	public void NDEAGIIIIPL(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x60016B3")]
	[Address(RVA = "0xED6D6A", Offset = "0xED6D6A", VA = "0xED6D6A")]
	public void OnPMClicked()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016B4")]
	[Address(RVA = "0xEDB8BD", Offset = "0xEDB8BD", VA = "0xEDB8BD")]
	public bool ELHMONPNDNN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016B5")]
	[Address(RVA = "0xED59D8", Offset = "0xED59D8", VA = "0xED59D8")]
	private void CIHPNKEFICM()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x60016B6")]
	[Address(RVA = "0xEDB8C6", Offset = "0xEDB8C6", VA = "0xEDB8C6")]
	public void OJGIEDCCDGG(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		//IL_000c: Expected I8, but got I4
		int num = 0;
		uint num2 = num2 + num2;
		long num3 = (int)(num2 * 106);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num4 = 0;
		int num5 = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 != null)
		{
		}
	}

	[Token(Token = "0x60016B8")]
	[Address(RVA = "0xEDBA35", Offset = "0xEDBA35", VA = "0xEDBA35")]
	public void SetTime(int ONNIHCIKCBL, int HOEKOOJBIEB)
	{
		int num = 0;
		num++;
	}

	[SpecialName]
	[Token(Token = "0x60016B9")]
	[Address(RVA = "0xEDBA7A", Offset = "0xEDBA7A", VA = "0xEDBA7A")]
	public Action<DateTime> EMKANHPFBCM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016BB")]
	[Address(RVA = "0xEDBA8E", Offset = "0xEDBA8E", VA = "0xEDBA8E")]
	public void AAMANOPKEPM(DateTime EJLBENMGNOG, Action<DateTime> GENFDIFLBDJ, Color LGPKKGAABHN)
	{
		//IL_000c: Expected I8, but got I4
		int num = 0;
		uint num2 = num2 + num2;
		long num3 = (int)(num2 * 50);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num4 = 0;
		int num5 = 0;
		if ((object)NONFPINJOEI != null)
		{
		}
	}

	[Token(Token = "0x60016BC")]
	[Address(RVA = "0xEDBE92", Offset = "0xEDBE92", VA = "0xEDBE92")]
	public void ABGIBFKNIFP()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016BD")]
	[Address(RVA = "0xEDC085", Offset = "0xEDC085", VA = "0xEDC085")]
	public void NIEKJBNNKJK(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016BE")]
	[Address(RVA = "0xEDC0D9", Offset = "0xEDC0D9", VA = "0xEDC0D9")]
	public void LHNKEKCOFBB(Action<DateTime> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60016BF")]
	[Address(RVA = "0xEDC0E5", Offset = "0xEDC0E5", VA = "0xEDC0E5")]
	private void BLDDMFJHGCM()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016C0")]
	[Address(RVA = "0xED5589", Offset = "0xED5589", VA = "0xED5589")]
	public Text PCOOMICKFEF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016C1")]
	[Address(RVA = "0xEDC3B9", Offset = "0xEDC3B9", VA = "0xEDC3B9")]
	public int JPJNPEPCMFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016C2")]
	[Address(RVA = "0xEDC3C1", Offset = "0xEDC3C1", VA = "0xEDC3C1")]
	public void CFMAGNJFLEG(VectorImage PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016C3")]
	[Address(RVA = "0xEDC3CD", Offset = "0xEDC3CD", VA = "0xEDC3CD")]
	public void KNDACKGMGDJ(MaterialButton PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016C4")]
	[Address(RVA = "0xEDC3D9", Offset = "0xEDC3D9", VA = "0xEDC3D9")]
	public MaterialButton NJJGEGKGAKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016C6")]
	[Address(RVA = "0xEDC3E9", Offset = "0xEDC3E9", VA = "0xEDC3E9")]
	public void PLACHBAHELN()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016C7")]
	[Address(RVA = "0xEDC6B4", Offset = "0xEDC6B4", VA = "0xEDC6B4")]
	public Text NPIFIPHOMHG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016C8")]
	[Address(RVA = "0xEDC6BC", Offset = "0xEDC6BC", VA = "0xEDC6BC")]
	public VectorImage OIDFNFJMMLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016CB")]
	[Address(RVA = "0xEDC703", Offset = "0xEDC703", VA = "0xEDC703")]
	public void ODGPDKDHGCJ(int ONNIHCIKCBL, int HOEKOOJBIEB)
	{
	}

	[Token(Token = "0x60016CC")]
	[Address(RVA = "0xED9D77", Offset = "0xED9D77", VA = "0xED9D77")]
	private void DOMJMLIMJDM(int HOEKOOJBIEB, bool DFAAMHFFFKJ = true)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60016CD")]
	[Address(RVA = "0xEDCA13", Offset = "0xEDCA13", VA = "0xEDCA13")]
	public DialogTimePicker()
	{
	}

	[Token(Token = "0x60016CE")]
	[Address(RVA = "0xEDCA39", Offset = "0xEDCA39", VA = "0xEDCA39")]
	public void PAJKELOHBFB()
	{
	}

	[Token(Token = "0x60016CF")]
	[Address(RVA = "0xEDC73F", Offset = "0xEDC73F", VA = "0xEDC73F")]
	private void BPPNNIAFPOJ()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x60016D1")]
	[Address(RVA = "0xEDCA62", Offset = "0xEDCA62", VA = "0xEDCA62")]
	private void BHMDMDDJLJD(int HOEKOOJBIEB, bool DFAAMHFFFKJ = true)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60016D2")]
	[Address(RVA = "0xEDCB64", Offset = "0xEDCB64", VA = "0xEDCB64")]
	private int BKLFEGMILJB(float LIEGCKKOACB)
	{
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[SpecialName]
	[Token(Token = "0x60016D3")]
	[Address(RVA = "0xEDCC05", Offset = "0xEDCC05", VA = "0xEDCC05")]
	public Action<DateTime> KOEKGPCBIFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016D4")]
	[Address(RVA = "0xED70D5", Offset = "0xED70D5", VA = "0xED70D5")]
	private void EKNPIPLLHHB(float LIEGCKKOACB)
	{
	}

	[Token(Token = "0x60016D5")]
	[Address(RVA = "0xEDC0B8", Offset = "0xEDC0B8", VA = "0xEDC0B8")]
	public void CKCDNLNCCMI()
	{
	}

	[Token(Token = "0x60016D6")]
	[Address(RVA = "0xED45CB", Offset = "0xED45CB", VA = "0xED45CB")]
	private void NMAHKHKNLNP(int ONNIHCIKCBL, bool DFAAMHFFFKJ = true)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x60016D7")]
	[Address(RVA = "0xED9D07", Offset = "0xED9D07", VA = "0xED9D07")]
	private float EBLMFANGODK(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016D8")]
	[Address(RVA = "0xEDCC0D", Offset = "0xEDCC0D", VA = "0xEDCC0D")]
	public Text[] AIHBGKMLEIN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016D9")]
	[Address(RVA = "0xED46C1", Offset = "0xED46C1", VA = "0xED46C1")]
	private void BGCIHDOJJFG(int HOEKOOJBIEB, bool DFAAMHFFFKJ = true)
	{
		int num = 0;
		int num2 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016DA")]
	[Address(RVA = "0xEDCC15", Offset = "0xEDCC15", VA = "0xEDCC15")]
	public void DCAKGCAGJOM(Action<DateTime> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60016DB")]
	[Address(RVA = "0xEDCC21", Offset = "0xEDCC21", VA = "0xEDCC21")]
	public void DILPHAPKAKB()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x60016DC")]
	[Address(RVA = "0xED77B3", Offset = "0xED77B3", VA = "0xED77B3")]
	private void KNADMNICFPA()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x60016DD")]
	[Address(RVA = "0xEDCEEC", Offset = "0xEDCEEC", VA = "0xEDCEEC")]
	public int FCFBODNMGEN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016DF")]
	[Address(RVA = "0xEDCEFC", Offset = "0xEDCEFC", VA = "0xEDCEFC")]
	public Image EILCKNGGKGC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016E0")]
	[Address(RVA = "0xED8416", Offset = "0xED8416", VA = "0xED8416")]
	public void EBAGFAEKLMK(Action<DateTime> PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016E1")]
	[Address(RVA = "0xEDCF04", Offset = "0xEDCF04", VA = "0xEDCF04")]
	public Text[] LBMEJDKLOGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016E2")]
	[Address(RVA = "0xEDCF0C", Offset = "0xEDCF0C", VA = "0xEDCF0C")]
	public void IHBEOPNIOIF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016E3")]
	[Address(RVA = "0xEDCF3F", Offset = "0xEDCF3F", VA = "0xEDCF3F")]
	public Image JJDMNMPJMJM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016E4")]
	[Address(RVA = "0xEDCF47", Offset = "0xEDCF47", VA = "0xEDCF47")]
	public void GJAGMMDAPOP()
	{
	}

	[Token(Token = "0x60016E5")]
	[Address(RVA = "0xED7AEF", Offset = "0xED7AEF", VA = "0xED7AEF")]
	public void NDPMEFKLAAE()
	{
	}

	[Token(Token = "0x60016E6")]
	[Address(RVA = "0xEDCF68", Offset = "0xEDCF68", VA = "0xEDCF68")]
	private void GHJLEFBNLMC()
	{
	}

	[SpecialName]
	[Token(Token = "0x60016E7")]
	[Address(RVA = "0xEDD074", Offset = "0xEDD074", VA = "0xEDD074")]
	public Image IIKJDPBFFNG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016E8")]
	[Address(RVA = "0xEDB79B", Offset = "0xEDB79B", VA = "0xEDB79B")]
	public void OnMinutesClicked()
	{
	}

	[SpecialName]
	[Token(Token = "0x60016E9")]
	[Address(RVA = "0xEDD07C", Offset = "0xEDD07C", VA = "0xEDD07C")]
	public bool FCEECADKFKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60016EA")]
	[Address(RVA = "0xED755E", Offset = "0xED755E", VA = "0xED755E")]
	private void GMDKBKIJEOE(float LIEGCKKOACB)
	{
	}

	[Token(Token = "0x60016EB")]
	[Address(RVA = "0xEDB442", Offset = "0xEDB442", VA = "0xEDB442")]
	private void BIHAAIFGPAC()
	{
	}

	[Token(Token = "0x60016ED")]
	[Address(RVA = "0xED7544", Offset = "0xED7544", VA = "0xED7544")]
	private float IHDMHKBCFDM(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016EE")]
	[Address(RVA = "0xED4FA4", Offset = "0xED4FA4", VA = "0xED4FA4")]
	public void LCLCIEBPKBK(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60016F1")]
	[Address(RVA = "0xEDD0A7", Offset = "0xEDD0A7", VA = "0xEDD0A7")]
	public void PKLPKMNDLHO()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x60016F2")]
	[Address(RVA = "0xEDD372", Offset = "0xEDD372", VA = "0xEDD372")]
	public void LABLMAOEHIN()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x60016F3")]
	[Address(RVA = "0xEDD63D", Offset = "0xEDD63D", VA = "0xEDD63D")]
	public void FFIFLBHOLCF(float LIEGCKKOACB)
	{
	}

	[Token(Token = "0x60016F4")]
	[Address(RVA = "0xED6376", Offset = "0xED6376", VA = "0xED6376")]
	private int HDHJPDGAMHO(float LIEGCKKOACB)
	{
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[SpecialName]
	[Token(Token = "0x60016F5")]
	[Address(RVA = "0xEDD6A4", Offset = "0xEDD6A4", VA = "0xEDD6A4")]
	public void KDIOOGCJBEG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60016F7")]
	[Address(RVA = "0xED4A9A", Offset = "0xED4A9A", VA = "0xED4A9A")]
	public Text FHJILKGDAHJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016F9")]
	[Address(RVA = "0xEDD6E3", Offset = "0xEDD6E3", VA = "0xEDD6E3")]
	public Text DPDOPAOLLEG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016FA")]
	[Address(RVA = "0xEDD6EB", Offset = "0xEDD6EB", VA = "0xEDD6EB")]
	public MaterialButton CENKJBBEOGG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60016FB")]
	[Address(RVA = "0xED4FD7", Offset = "0xED4FD7", VA = "0xED4FD7")]
	public void KIPJKHEFEME(Action<DateTime> PIABGLFGICC)
	{
	}

	[Token(Token = "0x60016FC")]
	[Address(RVA = "0xEDD6F3", Offset = "0xEDD6F3", VA = "0xEDD6F3")]
	public void DJGFDLNEANH()
	{
	}

	[Token(Token = "0x60016FD")]
	[Address(RVA = "0xED8422", Offset = "0xED8422", VA = "0xED8422")]
	public void APFOLGHLAAC(Color LGPKKGAABHN)
	{
		MaterialRipple materialRipple = default;
		if ((object)materialRipple == null)
		{
		}
		RippleData rippleData = default;
		if (rippleData == null)
		{
		}
		if (rippleData == null)
		{
		}
		MaterialRipple materialRipple2 = default;
		if ((object)materialRipple2 == null)
		{
		}
		RippleData rippleData2 = default;
		if (rippleData2 != null)
		{
		}
	}

	[Token(Token = "0x60016FE")]
	[Address(RVA = "0xEDBC08", Offset = "0xEDBC08", VA = "0xEDBC08")]
	public void KMIKJJJLDFD(Color LGPKKGAABHN)
	{
		MaterialRipple materialRipple = default;
		if ((object)materialRipple == null)
		{
		}
		RippleData rippleData = default;
		if (rippleData == null)
		{
		}
		if (rippleData == null)
		{
		}
		MaterialRipple materialRipple2 = default;
		if ((object)materialRipple2 == null)
		{
		}
		RippleData rippleData2 = default;
		if (rippleData2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60016FF")]
	[Address(RVA = "0xEDD714", Offset = "0xEDD714", VA = "0xEDD714")]
	public int NLFBJIGFFPK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001700")]
	[Address(RVA = "0xEDD085", Offset = "0xEDD085", VA = "0xEDD085")]
	private float KHKLKDCAMGP(int ONNIHCIKCBL)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001701")]
	[Address(RVA = "0xED83E3", Offset = "0xED83E3", VA = "0xED83E3")]
	public void EMHFODNGEKM(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001703")]
	[Address(RVA = "0xEDAA2F", Offset = "0xEDAA2F", VA = "0xEDAA2F")]
	private void BHJNOMEFNDN(int HOEKOOJBIEB, bool DFAAMHFFFKJ = true)
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6001704")]
	[Address(RVA = "0xEDD728", Offset = "0xEDD728", VA = "0xEDD728")]
	private void IAMNBELOKHG()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}
}
