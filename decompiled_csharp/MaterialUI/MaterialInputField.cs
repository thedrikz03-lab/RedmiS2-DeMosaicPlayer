using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000CA")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
public class MaterialInputField : WidgetController, ILayoutGroup, ILayoutElement, ISelectHandler, IDeselectHandler, ILayoutController, IEventSystemHandler
{
	[Token(Token = "0x20000CB")]
	public enum AANCIACBLDB
	{
		[Token(Token = "0x4000504")]
		EnabledSelected,
		[Token(Token = "0x4000505")]
		EnabledDeselected,
		[Token(Token = "0x4000506")]
		DisabledSelected,
		[Token(Token = "0x4000507")]
		DisabledDeselected
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004B5")]
	[SerializeField]
	private string m_HintText;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40004B6")]
	[SerializeField]
	private bool m_FloatingHint;

	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x40004B7")]
	[SerializeField]
	private bool m_HasValidation;

	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x40004B8")]
	[SerializeField]
	private bool m_ValidateOnStart;

	[FieldOffset(Offset = "0x17")]
	[Token(Token = "0x40004B9")]
	[SerializeField]
	private bool m_HasCharacterCounter;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004BA")]
	[SerializeField]
	private bool m_MatchInputFieldCharacterLimit;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004BB")]
	[SerializeField]
	private int m_CharacterLimit;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004BC")]
	[SerializeField]
	private int m_FloatingHintFontSize;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40004BD")]
	[SerializeField]
	private bool m_FitHeightToContent;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004BE")]
	[SerializeField]
	private Vector2 m_LeftContentOffset;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004BF")]
	[SerializeField]
	private Vector2 m_RightContentOffset;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40004C0")]
	[SerializeField]
	private bool m_ManualPreferredWidth;

	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x40004C1")]
	[SerializeField]
	private bool m_ManualPreferredHeight;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40004C2")]
	[SerializeField]
	private Vector2 m_ManualSize;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40004C3")]
	[SerializeField]
	private GameObject m_TextValidator;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40004C4")]
	[SerializeField]
	private RectTransform m_RectTransform;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40004C5")]
	[SerializeField]
	private InputField m_InputField;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40004C6")]
	[SerializeField]
	private RectTransform m_InputTextTransform;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40004C7")]
	[SerializeField]
	private RectTransform m_HintTextTransform;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40004C8")]
	[SerializeField]
	private RectTransform m_CounterTextTransform;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40004C9")]
	[SerializeField]
	private RectTransform m_ValidationTextTransform;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40004CA")]
	[SerializeField]
	private RectTransform m_LineTransform;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40004CB")]
	[SerializeField]
	private RectTransform m_ActiveLineTransform;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40004CC")]
	[SerializeField]
	private RectTransform m_LeftContentTransform;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40004CD")]
	[SerializeField]
	private RectTransform m_RightContentTransform;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40004CE")]
	[SerializeField]
	private Text m_InputText;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40004CF")]
	[SerializeField]
	private Text m_HintTextObject;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40004D0")]
	[SerializeField]
	private Text m_CounterText;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40004D1")]
	[SerializeField]
	private Text m_ValidationText;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40004D2")]
	[SerializeField]
	private Image m_LineImage;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40004D3")]
	[SerializeField]
	private CanvasGroup m_ActiveLineCanvasGroup;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40004D4")]
	[SerializeField]
	private CanvasGroup m_HintTextCanvasGroup;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40004D5")]
	[SerializeField]
	private CanvasGroup m_ValidationCanvasGroup;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40004D6")]
	private RectTransform FDPBFPIPEAI;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40004D7")]
	[SerializeField]
	private Color m_LeftContentActiveColor;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40004D8")]
	[SerializeField]
	private Color m_LeftContentInactiveColor;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40004D9")]
	[SerializeField]
	private Color m_RightContentActiveColor;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40004DA")]
	[SerializeField]
	private Color m_RightContentInactiveColor;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40004DB")]
	[SerializeField]
	private Color m_HintTextActiveColor;

	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x40004DC")]
	[SerializeField]
	private Color m_HintTextInactiveColor;

	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x40004DD")]
	[SerializeField]
	private Color m_LineActiveColor;

	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40004DE")]
	[SerializeField]
	private Color m_LineInactiveColor;

	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x40004DF")]
	[SerializeField]
	private Color m_ValidationActiveColor;

	[FieldOffset(Offset = "0x124")]
	[Token(Token = "0x40004E0")]
	[SerializeField]
	private Color m_ValidationInactiveColor;

	[FieldOffset(Offset = "0x134")]
	[Token(Token = "0x40004E1")]
	[SerializeField]
	private Color m_CounterActiveColor;

	[FieldOffset(Offset = "0x144")]
	[Token(Token = "0x40004E2")]
	[SerializeField]
	private Color m_CounterInactiveColor;

	[FieldOffset(Offset = "0x154")]
	[Token(Token = "0x40004E3")]
	[SerializeField]
	private Graphic m_LeftContentGraphic;

	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x40004E4")]
	[SerializeField]
	private Graphic m_RightContentGraphic;

	[FieldOffset(Offset = "0x15C")]
	[Token(Token = "0x40004E5")]
	[SerializeField]
	private float m_HintTextFloatingValue;

	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x40004E6")]
	[SerializeField]
	private bool m_Interactable;

	[FieldOffset(Offset = "0x164")]
	[Token(Token = "0x40004E7")]
	private CanvasGroup HNOLNLPLBHI;

	[Token(Token = "0x40004E8")]
	private static Sprite EGCINCBJGFN;

	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x40004E9")]
	private AACIDDJKKFL NKHJDJCELFM;

	[FieldOffset(Offset = "0x16C")]
	[Token(Token = "0x40004EA")]
	[SerializeField]
	private bool m_LastCounterState;

	[FieldOffset(Offset = "0x16D")]
	[Token(Token = "0x40004EB")]
	private bool FHBBBMEIHGE;

	[FieldOffset(Offset = "0x16E")]
	[Token(Token = "0x40004EC")]
	private bool FOAJEODHBFI;

	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x40004ED")]
	private int GGMGLKDOGCL;

	[FieldOffset(Offset = "0x174")]
	[Token(Token = "0x40004EE")]
	private int BPAENJKDPNN;

	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x40004EF")]
	private int LKCIMGAHPLJ;

	[FieldOffset(Offset = "0x17C")]
	[Token(Token = "0x40004F0")]
	private int BFOGIGCCGAN;

	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x40004F1")]
	private int CMDIFHAJCOL;

	[FieldOffset(Offset = "0x184")]
	[Token(Token = "0x40004F2")]
	private Vector2 CPMGIMNDPPB;

	[FieldOffset(Offset = "0x18C")]
	[Token(Token = "0x40004F3")]
	private bool BJODOFMPNEO;

	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x40004F4")]
	private AANCIACBLDB PIFCPFIBFLN;

	[FieldOffset(Offset = "0x194")]
	[Token(Token = "0x40004F5")]
	private AANCIACBLDB DLEKADICKFB;

	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x40004F6")]
	private float GLGMNPEJJHO;

	[FieldOffset(Offset = "0x19C")]
	[Token(Token = "0x40004F7")]
	private float PPAEDCPFLCD;

	[FieldOffset(Offset = "0x1A0")]
	[Token(Token = "0x40004F8")]
	private float ILJACJHPGHI;

	[FieldOffset(Offset = "0x1A4")]
	[Token(Token = "0x40004F9")]
	private float GFIMBMJLCCN;

	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x40004FA")]
	[SerializeField]
	private float m_AnimationDuration;

	[FieldOffset(Offset = "0x1AC")]
	[Token(Token = "0x40004FB")]
	private int JCHBMGJKLOK;

	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x40004FC")]
	private int GFPBCHIKIMF;

	[FieldOffset(Offset = "0x1B4")]
	[Token(Token = "0x40004FD")]
	private int KGCKDPIAOJF;

	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x40004FE")]
	private int DFJNDCBGKIJ;

	[FieldOffset(Offset = "0x1BC")]
	[Token(Token = "0x40004FF")]
	private int CELEANBCFHG;

	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x4000500")]
	private Vector2 EGFFEKONPHG;

	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x4000501")]
	private Vector2 LNCHFBNNLKP;

	[FieldOffset(Offset = "0x1D0")]
	[Token(Token = "0x4000502")]
	private Vector2 AFECPFGJMPJ;

	[Token(Token = "0x170001A6")]
	public string NKGPIIICNML
	{
		[Token(Token = "0x60019FF")]
		[Address(RVA = "0xAFF949", Offset = "0xAFF949", VA = "0xAFF949")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600196E")]
		[Address(RVA = "0xAF9843", Offset = "0xAF9843", VA = "0xAF9843")]
		set
		{
			Text text = default;
			if ((object)text != null)
			{
			}
		}
	}

	[Token(Token = "0x170001A7")]
	public bool DPCGGHHCFDF
	{
		[Token(Token = "0x6001984")]
		[Address(RVA = "0xAFBA66", Offset = "0xAFBA66", VA = "0xAFBA66")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019D3")]
		[Address(RVA = "0xAFDF4F", Offset = "0xAFDF4F", VA = "0xAFDF4F")]
		set
		{
		}
	}

	[Token(Token = "0x170001A8")]
	public bool GMEENDHHAGK
	{
		[Token(Token = "0x6001989")]
		[Address(RVA = "0xAFBB3B", Offset = "0xAFBB3B", VA = "0xAFBB3B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A06")]
		[Address(RVA = "0xAFFB55", Offset = "0xAFFB55", VA = "0xAFFB55")]
		set
		{
		}
	}

	[Token(Token = "0x170001A9")]
	public bool NGPLMGCPPFH
	{
		[Token(Token = "0x60019D5")]
		[Address(RVA = "0xAFE02B", Offset = "0xAFE02B", VA = "0xAFE02B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019FD")]
		[Address(RVA = "0xAFF7DF", Offset = "0xAFF7DF", VA = "0xAFF7DF")]
		set
		{
		}
	}

	[Token(Token = "0x170001AA")]
	public bool BNNJGNMHKCN
	{
		[Token(Token = "0x600195B")]
		[Address(RVA = "0xAF876F", Offset = "0xAF876F", VA = "0xAF876F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600197F")]
		[Address(RVA = "0xAFAF70", Offset = "0xAFAF70", VA = "0xAFAF70")]
		set
		{
			GameObject gameObject = default;
			if ((object)gameObject != null)
			{
			}
		}
	}

	[Token(Token = "0x170001AB")]
	public bool LNNNDMFJPLF
	{
		[Token(Token = "0x60019D8")]
		[Address(RVA = "0xAFE06B", Offset = "0xAFE06B", VA = "0xAFE06B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600192C")]
		[Address(RVA = "0xAF6385", Offset = "0xAF6385", VA = "0xAF6385")]
		set
		{
		}
	}

	[Token(Token = "0x170001AC")]
	public int KKAPHEGKGNP
	{
		[Token(Token = "0x60019D9")]
		[Address(RVA = "0xAFE074", Offset = "0xAFE074", VA = "0xAFE074")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001956")]
		[Address(RVA = "0xAF866E", Offset = "0xAF866E", VA = "0xAF866E")]
		set
		{
		}
	}

	[Token(Token = "0x170001AD")]
	public int EHEILGMPGPI
	{
		[Token(Token = "0x6001972")]
		[Address(RVA = "0xAF9907", Offset = "0xAF9907", VA = "0xAF9907")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001937")]
		[Address(RVA = "0xAF6CFD", Offset = "0xAF6CFD", VA = "0xAF6CFD")]
		set
		{
		}
	}

	[Token(Token = "0x170001AE")]
	public bool PLJOFAHLJOE
	{
		[Token(Token = "0x6001A1E")]
		[Address(RVA = "0xB005AC", Offset = "0xB005AC", VA = "0xB005AC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019BF")]
		[Address(RVA = "0xAFCE14", Offset = "0xAFCE14", VA = "0xAFCE14")]
		set
		{
		}
	}

	[Token(Token = "0x170001AF")]
	public bool PDDJEJAIAFO
	{
		[Token(Token = "0x600195A")]
		[Address(RVA = "0xAF8766", Offset = "0xAF8766", VA = "0xAF8766")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019D6")]
		[Address(RVA = "0xAFE034", Offset = "0xAFE034", VA = "0xAFE034")]
		set
		{
		}
	}

	[Token(Token = "0x170001B0")]
	public bool HEDGGPEPEEM
	{
		[Token(Token = "0x600191D")]
		[Address(RVA = "0xAF46BB", Offset = "0xAF46BB", VA = "0xAF46BB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001985")]
		[Address(RVA = "0xAFBA6F", Offset = "0xAFBA6F", VA = "0xAFBA6F")]
		set
		{
		}
	}

	[Token(Token = "0x170001B1")]
	public Vector2 DFNPIKHJNPK
	{
		[Token(Token = "0x60019EC")]
		[Address(RVA = "0xAFEF50", Offset = "0xAFEF50", VA = "0xAFEF50")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600199B")]
		[Address(RVA = "0xAFC431", Offset = "0xAFC431", VA = "0xAFC431")]
		set
		{
		}
	}

	[Token(Token = "0x170001B2")]
	public GameObject HNHEMGNHDDI
	{
		[Token(Token = "0x60019C2")]
		[Address(RVA = "0xAFCE7F", Offset = "0xAFCE7F", VA = "0xAFCE7F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019E5")]
		[Address(RVA = "0xAFED0A", Offset = "0xAFED0A", VA = "0xAFED0A")]
		set
		{
		}
	}

	[Token(Token = "0x170001B3")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x6001920")]
		[Address(RVA = "0xAF471A", Offset = "0xAF471A", VA = "0xAF471A")]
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

	[Token(Token = "0x170001B4")]
	public InputField EKBPLKLHFGO
	{
		[Token(Token = "0x6001A00")]
		[Address(RVA = "0xAF4BAC", Offset = "0xAF4BAC", VA = "0xAF4BAC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001B5")]
	public RectTransform CNIDDDDCEEC
	{
		[Token(Token = "0x600196C")]
		[Address(RVA = "0xAF5697", Offset = "0xAF5697", VA = "0xAF5697")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001B6")]
	public RectTransform NMCFAGAGOLE
	{
		[Token(Token = "0x6001A18")]
		[Address(RVA = "0xB004C6", Offset = "0xB004C6", VA = "0xB004C6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019AF")]
		[Address(RVA = "0xAFCB4B", Offset = "0xAFCB4B", VA = "0xAFCB4B")]
		set
		{
		}
	}

	[Token(Token = "0x170001B7")]
	public RectTransform PAPDCLALPCO
	{
		[Token(Token = "0x60019DF")]
		[Address(RVA = "0xAFE171", Offset = "0xAFE171", VA = "0xAFE171")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600194D")]
		[Address(RVA = "0xAF83DE", Offset = "0xAF83DE", VA = "0xAF83DE")]
		set
		{
		}
	}

	[Token(Token = "0x170001B8")]
	public RectTransform DJLPLFFIINH
	{
		[Token(Token = "0x600192A")]
		[Address(RVA = "0xAF635C", Offset = "0xAF635C", VA = "0xAF635C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019C3")]
		[Address(RVA = "0xAFCE87", Offset = "0xAFCE87", VA = "0xAFCE87")]
		set
		{
		}
	}

	[Token(Token = "0x170001B9")]
	public RectTransform CBHECFEODGP
	{
		[Token(Token = "0x600193B")]
		[Address(RVA = "0xAF6E3D", Offset = "0xAF6E3D", VA = "0xAF6E3D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019BB")]
		[Address(RVA = "0xAFCDB5", Offset = "0xAFCDB5", VA = "0xAFCDB5")]
		set
		{
		}
	}

	[Token(Token = "0x170001BA")]
	public RectTransform GDCMMIPGMII
	{
		[Token(Token = "0x60019AA")]
		[Address(RVA = "0xAF6265", Offset = "0xAF6265", VA = "0xAF6265")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019BA")]
		[Address(RVA = "0xAFCD83", Offset = "0xAFCD83", VA = "0xAFCD83")]
		set
		{
		}
	}

	[Token(Token = "0x170001BB")]
	public RectTransform IKJIDDBLBLP
	{
		[Token(Token = "0x6001954")]
		[Address(RVA = "0xAF85D7", Offset = "0xAF85D7", VA = "0xAF85D7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019C6")]
		[Address(RVA = "0xAFDBB6", Offset = "0xAFDBB6", VA = "0xAFDBB6")]
		set
		{
		}
	}

	[Token(Token = "0x170001BC")]
	public RectTransform KLEEECLKPLC
	{
		[Token(Token = "0x60019B6")]
		[Address(RVA = "0xAFCD32", Offset = "0xAFCD32", VA = "0xAFCD32")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600191E")]
		[Address(RVA = "0xAF46C4", Offset = "0xAF46C4", VA = "0xAF46C4")]
		set
		{
		}
	}

	[Token(Token = "0x170001BD")]
	public Text NOBHCFNOKAD
	{
		[Token(Token = "0x60019A9")]
		[Address(RVA = "0xAF4C3B", Offset = "0xAF4C3B", VA = "0xAF4C3B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001BE")]
	public Text MOEJLDPNFMF
	{
		[Token(Token = "0x6001941")]
		[Address(RVA = "0xAF717E", Offset = "0xAF717E", VA = "0xAF717E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001BF")]
	public Text DNMODPLEFIL
	{
		[Token(Token = "0x600193E")]
		[Address(RVA = "0xAF7259", Offset = "0xAF7259", VA = "0xAF7259")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001C0")]
	public Text BKNMIJCNMFP
	{
		[Token(Token = "0x600199C")]
		[Address(RVA = "0xAF7C43", Offset = "0xAF7C43", VA = "0xAF7C43")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001C1")]
	public Image PGMFJKLINCK
	{
		[Token(Token = "0x6001963")]
		[Address(RVA = "0xAF8970", Offset = "0xAF8970", VA = "0xAF8970")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001C2")]
	public CanvasGroup IIBNKOKIACH
	{
		[Token(Token = "0x6001976")]
		[Address(RVA = "0xAF626D", Offset = "0xAF626D", VA = "0xAF626D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001C3")]
	public CanvasGroup JCALBHIOKAF
	{
		[Token(Token = "0x60019F1")]
		[Address(RVA = "0xAF8E24", Offset = "0xAF8E24", VA = "0xAF8E24")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001C4")]
	public CanvasGroup NMGBMHGHOBO
	{
		[Token(Token = "0x600194A")]
		[Address(RVA = "0xAF3194", Offset = "0xAF3194", VA = "0xAF3194")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001C5")]
	public RectTransform KDLJFBNJMOC
	{
		[Token(Token = "0x60019CB")]
		[Address(RVA = "0xAF5DD5", Offset = "0xAF5DD5", VA = "0xAF5DD5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001C6")]
	public Color DPIFHPCDGPC
	{
		[Token(Token = "0x6001965")]
		[Address(RVA = "0xAF8A78", Offset = "0xAF8A78", VA = "0xAF8A78")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001915")]
		[Address(RVA = "0xAF2F5F", Offset = "0xAF2F5F", VA = "0xAF2F5F")]
		set
		{
		}
	}

	[Token(Token = "0x170001C7")]
	public Color IHKKIFPKPKP
	{
		[Token(Token = "0x60019BC")]
		[Address(RVA = "0xAFCDE7", Offset = "0xAFCDE7", VA = "0xAFCDE7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A05")]
		[Address(RVA = "0xAFFB34", Offset = "0xAFFB34", VA = "0xAFFB34")]
		set
		{
		}
	}

	[Token(Token = "0x170001C8")]
	public Color JNEGCMADAGC
	{
		[Token(Token = "0x600197B")]
		[Address(RVA = "0xAFAF24", Offset = "0xAFAF24", VA = "0xAFAF24")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001979")]
		[Address(RVA = "0xAFAEC0", Offset = "0xAFAEC0", VA = "0xAFAEC0")]
		set
		{
		}
	}

	[Token(Token = "0x170001C9")]
	public Color FLCBHJAIPBP
	{
		[Token(Token = "0x60019ED")]
		[Address(RVA = "0xAFEF64", Offset = "0xAFEF64", VA = "0xAFEF64")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001939")]
		[Address(RVA = "0xAF6E09", Offset = "0xAF6E09", VA = "0xAF6E09")]
		set
		{
		}
	}

	[Token(Token = "0x170001CA")]
	public Color OLMHIKELIPH
	{
		[Token(Token = "0x6001A01")]
		[Address(RVA = "0xAFF951", Offset = "0xAFF951", VA = "0xAFF951")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A0B")]
		[Address(RVA = "0xAFFBFC", Offset = "0xAFFBFC", VA = "0xAFFBFC")]
		set
		{
		}
	}

	[Token(Token = "0x170001CB")]
	public Color AFPDENBPCGJ
	{
		[Token(Token = "0x600191F")]
		[Address(RVA = "0xAF46F6", Offset = "0xAF46F6", VA = "0xAF46F6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001969")]
		[Address(RVA = "0xAF8F08", Offset = "0xAF8F08", VA = "0xAF8F08")]
		set
		{
		}
	}

	[Token(Token = "0x170001CC")]
	public Color LFDNEANEKDI
	{
		[Token(Token = "0x6001993")]
		[Address(RVA = "0xAFBCC6", Offset = "0xAFBCC6", VA = "0xAFBCC6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001959")]
		[Address(RVA = "0xAF8745", Offset = "0xAF8745", VA = "0xAF8745")]
		set
		{
		}
	}

	[Token(Token = "0x170001CD")]
	public Color BAMDFGGJING
	{
		[Token(Token = "0x6001952")]
		[Address(RVA = "0xAF84F9", Offset = "0xAF84F9", VA = "0xAF84F9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001931")]
		[Address(RVA = "0xAF662C", Offset = "0xAF662C", VA = "0xAF662C")]
		set
		{
		}
	}

	[Token(Token = "0x170001CE")]
	public Color PJEENBAIEAA
	{
		[Token(Token = "0x6001971")]
		[Address(RVA = "0xAF98E3", Offset = "0xAF98E3", VA = "0xAF98E3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019FA")]
		[Address(RVA = "0xAFF799", Offset = "0xAFF799", VA = "0xAFF799")]
		set
		{
		}
	}

	[Token(Token = "0x170001CF")]
	public Color GHBLGHEGBPL
	{
		[Token(Token = "0x6001927")]
		[Address(RVA = "0xAF60C5", Offset = "0xAF60C5", VA = "0xAF60C5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019E1")]
		[Address(RVA = "0xAFE19D", Offset = "0xAFE19D", VA = "0xAFE19D")]
		set
		{
		}
	}

	[Token(Token = "0x170001D0")]
	public Color IBPOJPJFDAO
	{
		[Token(Token = "0x6001996")]
		[Address(RVA = "0xAFBD13", Offset = "0xAFBD13", VA = "0xAFBD13")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001917")]
		[Address(RVA = "0xAF2FCC", Offset = "0xAF2FCC", VA = "0xAF2FCC")]
		set
		{
		}
	}

	[Token(Token = "0x170001D1")]
	public Color CEPNAGBFCMB
	{
		[Token(Token = "0x600195E")]
		[Address(RVA = "0xAF87CD", Offset = "0xAF87CD", VA = "0xAF87CD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001935")]
		[Address(RVA = "0xAF6C69", Offset = "0xAF6C69", VA = "0xAF6C69")]
		set
		{
		}
	}

	[Token(Token = "0x170001D2")]
	public Graphic KFJKDOJIFIL
	{
		[Token(Token = "0x600192D")]
		[Address(RVA = "0xAF65D0", Offset = "0xAF65D0", VA = "0xAF65D0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019D7")]
		[Address(RVA = "0xAFE05C", Offset = "0xAFE05C", VA = "0xAFE05C")]
		set
		{
		}
	}

	[Token(Token = "0x170001D3")]
	public Graphic DELCNHMDDNL
	{
		[Token(Token = "0x60019DC")]
		[Address(RVA = "0xAFE15D", Offset = "0xAFE15D", VA = "0xAFE15D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019F7")]
		[Address(RVA = "0xAFF67C", Offset = "0xAFF67C", VA = "0xAFF67C")]
		set
		{
		}
	}

	[Token(Token = "0x170001D4")]
	public float GOEJDGLGNPP
	{
		[Token(Token = "0x6001961")]
		[Address(RVA = "0xAF75E6", Offset = "0xAF75E6", VA = "0xAF75E6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60019CE")]
		[Address(RVA = "0xAF57F1", Offset = "0xAF57F1", VA = "0xAF57F1")]
		set
		{
		}
	}

	[Token(Token = "0x170001D5")]
	public bool EIFNGDNBCBN
	{
		[Token(Token = "0x600198B")]
		[Address(RVA = "0xAFBB68", Offset = "0xAFBB68", VA = "0xAFBB68")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A1A")]
		[Address(RVA = "0xB004D6", Offset = "0xB004D6", VA = "0xB004D6")]
		set
		{
			InputField inputField = default;
			if ((object)inputField != null)
			{
			}
		}
	}

	[Token(Token = "0x170001D6")]
	public CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x6001A03")]
		[Address(RVA = "0xAFF5BF", Offset = "0xAFF5BF", VA = "0xAFF5BF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001D7")]
	private static Sprite DJHGAHNCMGA
	{
		[Token(Token = "0x6001A1D")]
		[Address(RVA = "0xAFF168", Offset = "0xAFF168", VA = "0xAFF168")]
		get
		{
			//IL_005e: Invalid comparison between VT and I4
			bool flag = default;
			do
			{
				int num = 0;
			}
			while (!flag);
			if (!flag)
			{
			}
			int num2 = 0;
			Color white = Color.white;
			Color white2 = Color.white;
			int num3 = 0;
			int num4 = 0;
			Color clear = Color.clear;
			Color clear2 = Color.clear;
			int num5 = 0;
			int num6 = 0;
			Color white3 = Color.white;
			Color white4 = Color.white;
			int num7 = 0;
			int num8 = 0;
			Color clear3 = Color.clear;
			Color clear4 = Color.clear;
			int num9 = 0;
			int num10 = 0;
			if (clear4 != (Color)(object)0)
			{
			}
			int num11 = 0;
			Sprite sprite = default;
			if ((object)sprite == null)
			{
			}
			HideFlags hideFlags = default;
			sprite.hideFlags = hideFlags;
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x170001D8")]
	public AACIDDJKKFL FOEDDJBBLAN
	{
		[Token(Token = "0x6001A16")]
		[Address(RVA = "0xAF7D39", Offset = "0xAF7D39", VA = "0xAF7D39")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A10")]
		[Address(RVA = "0xB001C8", Offset = "0xB001C8", VA = "0xB001C8")]
		set
		{
			int num = 0;
			num++;
		}
	}

	[Token(Token = "0x170001D9")]
	public float OIBANHBLLBM
	{
		[Token(Token = "0x60019A1")]
		[Address(RVA = "0xAFC651", Offset = "0xAFC651", VA = "0xAFC651", Slot = "96")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001DA")]
	public float KBNMBCAFGDO
	{
		[Token(Token = "0x60019E7")]
		[Address(RVA = "0xAFED41", Offset = "0xAFED41", VA = "0xAFED41", Slot = "97")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001DB")]
	public float EEKLFALBKOG
	{
		[Token(Token = "0x6001A02")]
		[Address(RVA = "0xAFF975", Offset = "0xAFF975", VA = "0xAFF975", Slot = "98")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001DC")]
	public float KPMCBLPJCAG
	{
		[Token(Token = "0x600193F")]
		[Address(RVA = "0xAF7334", Offset = "0xAF7334", VA = "0xAF7334", Slot = "99")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001DD")]
	public float IBGMCGPECGG
	{
		[Token(Token = "0x6001980")]
		[Address(RVA = "0xAFAFFB", Offset = "0xAFAFFB", VA = "0xAFAFFB", Slot = "100")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001DE")]
	public float KEJHBKBIAND
	{
		[Token(Token = "0x6001995")]
		[Address(RVA = "0xAFBD0E", Offset = "0xAFBD0E", VA = "0xAFBD0E", Slot = "101")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001DF")]
	public int IPFDMLHBOBE
	{
		[Token(Token = "0x600195C")]
		[Address(RVA = "0xAF8778", Offset = "0xAF8778", VA = "0xAF8778", Slot = "102")]
		get
		{
			int num = 0;
			return num + 1;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001914")]
	[Address(RVA = "0xAF2F3B", Offset = "0xAF2F3B", VA = "0xAF2F3B")]
	public Color FLKLAHANLHE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001916")]
	[Address(RVA = "0xAF2F80", Offset = "0xAF2F80", VA = "0xAF2F80")]
	private void EAMIBGDDGLH()
	{
		int num = 0;
		TweenManager.EndTween(num, (byte)num != 0);
		TweenManager.EndTween(num, (byte)num != 0);
		TweenManager.EndTween(num, (byte)num != 0);
	}

	[SpecialName]
	[Token(Token = "0x6001918")]
	[Address(RVA = "0xAF2FED", Offset = "0xAF2FED", VA = "0xAF2FED")]
	public CanvasGroup PEJJMABBEGC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001919")]
	[Address(RVA = "0xAF30D1", Offset = "0xAF30D1", VA = "0xAF30D1")]
	[CompilerGenerated]
	private void KIJLPLNDEOH()
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		int num = 0;
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		CanvasGroup canvasGroup3 = default;
		if ((object)canvasGroup3 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject == null)
		{
		}
		int num2 = 0;
	}

	[SpecialName]
	[Token(Token = "0x600191A")]
	[Address(RVA = "0xAF3278", Offset = "0xAF3278", VA = "0xAF3278")]
	public Color FCONOPCDJLH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600191B")]
	[Address(RVA = "0xAF329C", Offset = "0xAF329C", VA = "0xAF329C")]
	public RectTransform NJKGBCCHIOJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600191C")]
	[Address(RVA = "0xAF32A4", Offset = "0xAF32A4", VA = "0xAF32A4", Slot = "105")]
	protected virtual void NONDOPKOEDD()
	{
	}

	[Token(Token = "0x6001921")]
	[Address(RVA = "0xAF4816", Offset = "0xAF4816", VA = "0xAF4816")]
	private float NLNENEDODDO()
	{
		//IL_002e: Invalid comparison between VT and I4
		InputField inputField = default;
		InputField inputField2 = default;
		InputField.LineType lineType = default;
		do
		{
			int num = 0;
			if ((object)inputField == null)
			{
			}
			if ((object)inputField2 == null)
			{
			}
		}
		while (lineType == InputField.LineType.SingleLine);
		Text text = default;
		if ((object)text == null)
		{
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if (0 == 0)
		{
		}
		Text text2 = default;
		if ((object)text2 == null)
		{
		}
		Text text3 = default;
		if ((object)text3 == null)
		{
		}
		int num2 = 0;
		TextGenerationSettings textGenerationSettings = default;
		if (textGenerationSettings == (TextGenerationSettings)(object)0)
		{
		}
		float result = default;
		return result;
	}

	[Token(Token = "0x6001922")]
	[Address(RVA = "0xAF4D2E", Offset = "0xAF4D2E", VA = "0xAF4D2E", Slot = "93")]
	public void SetLayoutVertical()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001923")]
	[Address(RVA = "0xAF601B", Offset = "0xAF601B", VA = "0xAF601B")]
	public int DOMAJAMHINL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001924")]
	[Address(RVA = "0xAF6023", Offset = "0xAF6023", VA = "0xAF6023")]
	private void PLEBILLBKCB(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001925")]
	[Address(RVA = "0xAF6096", Offset = "0xAF6096", VA = "0xAF6096")]
	public Color NGODJMILPLF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001926")]
	[Address(RVA = "0xAF60BA", Offset = "0xAF60BA", VA = "0xAF60BA")]
	public AACIDDJKKFL KHDNOPKENOJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001928")]
	[Address(RVA = "0xAF60E9", Offset = "0xAF60E9", VA = "0xAF60E9")]
	private void ACMKMIBHPKE(bool PKFNMMMPPHM = false)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			CanvasGroup canvasGroup = default;
			if ((object)canvasGroup == null)
			{
			}
			int num2 = 0;
			CanvasGroup canvasGroup2 = default;
			if ((object)canvasGroup2 == null)
			{
			}
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001929")]
	[Address(RVA = "0xAF6351", Offset = "0xAF6351", VA = "0xAF6351")]
	public AACIDDJKKFL MHPGGANCFKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600192B")]
	[Address(RVA = "0xAF6364", Offset = "0xAF6364", VA = "0xAF6364")]
	public void MGFPLNALICN(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x600192E")]
	[Address(RVA = "0xAF65DB", Offset = "0xAF65DB", VA = "0xAF65DB", Slot = "7")]
	protected override void OnDisable()
	{
	}

	[SpecialName]
	[Token(Token = "0x600192F")]
	[Address(RVA = "0xAF660E", Offset = "0xAF660E", VA = "0xAF660E", Slot = "106")]
	public float PALPFAJNHCB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001930")]
	[Address(RVA = "0xAF6619", Offset = "0xAF6619", VA = "0xAF6619")]
	private void ABPGFDKKGNP(float IKMFIFIMNBJ)
	{
	}

	[Token(Token = "0x6001932")]
	[Address(RVA = "0xAF664D", Offset = "0xAF664D", VA = "0xAF664D")]
	private void KCIJHOLDJJK()
	{
	}

	[Token(Token = "0x6001933")]
	[Address(RVA = "0xAF6C4E", Offset = "0xAF6C4E", VA = "0xAF6C4E")]
	private void BGEIPDPOHKF(float IKMFIFIMNBJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001934")]
	[Address(RVA = "0xAF6C61", Offset = "0xAF6C61", VA = "0xAF6C61")]
	public RectTransform OJBEFNODNLA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001936")]
	[Address(RVA = "0xAF6C8A", Offset = "0xAF6C8A", VA = "0xAF6C8A")]
	[CompilerGenerated]
	private void LOHPHLOJHKG(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001938")]
	[Address(RVA = "0xAF6D25", Offset = "0xAF6D25", VA = "0xAF6D25")]
	public CanvasGroup KPHGHNOFDKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600193A")]
	[Address(RVA = "0xAF6E2A", Offset = "0xAF6E2A", VA = "0xAF6E2A")]
	[CompilerGenerated]
	private void MPIOJPDAMHF(float IKMFIFIMNBJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x600193C")]
	[Address(RVA = "0xAF6E45", Offset = "0xAF6E45", VA = "0xAF6E45")]
	public void FCHMBOMEFIC(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x600193D")]
	[Address(RVA = "0xAF6E6D", Offset = "0xAF6E6D", VA = "0xAF6E6D")]
	private float OLDFJKFHJAO()
	{
		bool flag = default;
		Text text = default;
		Text text2 = default;
		Text text3 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (!flag)
			{
				if ((object)text == null)
				{
				}
				int num4 = 0;
				if ((object)text2 == null)
				{
				}
				if ((object)text3 == null)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x6001940")]
	[Address(RVA = "0xAF7339", Offset = "0xAF7339", VA = "0xAF7339")]
	private void OGGFNJMJKJB(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x6001942")]
	[Address(RVA = "0xAF73AC", Offset = "0xAF73AC", VA = "0xAF73AC")]
	[CompilerGenerated]
	private void ABJLHDMHIMB(float IKMFIFIMNBJ)
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001943")]
	[Address(RVA = "0xAF745D", Offset = "0xAF745D", VA = "0xAF745D")]
	public void ELBCOPNCIFC(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001944")]
	[Address(RVA = "0xAF747E", Offset = "0xAF747E", VA = "0xAF747E")]
	private void LIIFCENMGEJ()
	{
		int num = 0;
		TweenManager.EndTween(num, (byte)num != 0);
	}

	[Token(Token = "0x6001945")]
	[Address(RVA = "0xAF75F1", Offset = "0xAF75F1", VA = "0xAF75F1")]
	private void BFJJMDFJNOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001946")]
	[Address(RVA = "0xAF7D44", Offset = "0xAF7D44", VA = "0xAF7D44")]
	public MaterialInputField()
	{
		int num = 0;
		Color color = CMAFGEEMMGP.NMKANENHODE;
		Color color2 = CMAFGEEMMGP.KEANPBJADLC;
		Color color3 = CMAFGEEMMGP.NMKANENHODE;
		Color color4 = CMAFGEEMMGP.KEANPBJADLC;
		Color color5 = CMAFGEEMMGP.NIPADJGBOGM;
		Color color6 = CMAFGEEMMGP.KEANPBJADLC;
		Color black = Color.black;
		Color color7 = CMAFGEEMMGP.KEANPBJADLC;
		Color color8 = CMAFGEEMMGP.JBAAIHMAECG;
		Color color9 = CMAFGEEMMGP.KEANPBJADLC;
		Color color10 = CMAFGEEMMGP.IIHKDMJIDBM;
		Color color11 = CMAFGEEMMGP.KEANPBJADLC;
	}

	[Token(Token = "0x6001947")]
	[Address(RVA = "0xAF805F", Offset = "0xAF805F", VA = "0xAF805F")]
	private void KIMDDGDHKAI()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Text text = default;
			if ((object)text == null)
			{
			}
			int num2 = 0;
			bool flag2 = default;
			Text text2 = default;
			if (flag2 && (object)text2 != null)
			{
			}
		}
	}

	[Token(Token = "0x6001948")]
	[Address(RVA = "0xAF8185", Offset = "0xAF8185", VA = "0xAF8185", Slot = "104")]
	public void OnDeselect(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001949")]
	[Address(RVA = "0xAF839F", Offset = "0xAF839F", VA = "0xAF839F")]
	public RectTransform AMEILCEEMCL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600194B")]
	[Address(RVA = "0xAF83A7", Offset = "0xAF83A7", VA = "0xAF83A7", Slot = "107")]
	public float JKJENHEHKMC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600194C")]
	[Address(RVA = "0xAF83BA", Offset = "0xAF83BA", VA = "0xAF83BA")]
	public Color JHIFEJFOLGP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600194E")]
	[Address(RVA = "0xAF8420", Offset = "0xAF8420", VA = "0xAF8420")]
	public void FJPJMCLBEMJ(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x600194F")]
	[Address(RVA = "0xAF8452", Offset = "0xAF8452", VA = "0xAF8452")]
	[CompilerGenerated]
	private void AKIBKOILGKD(float IKMFIFIMNBJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001950")]
	[Address(RVA = "0xAF8465", Offset = "0xAF8465", VA = "0xAF8465")]
	public void CFBBCOMNABH(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001951")]
	[Address(RVA = "0xAF8486", Offset = "0xAF8486", VA = "0xAF8486")]
	[CompilerGenerated]
	private void IBCANKAHEFA(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x6001953")]
	[Address(RVA = "0xAF851D", Offset = "0xAF851D", VA = "0xAF851D", Slot = "108")]
	protected virtual void MNAECCICDPO()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001955")]
	[Address(RVA = "0xAF85DF", Offset = "0xAF85DF", VA = "0xAF85DF")]
	public InputField ICHIDKFHIJK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001957")]
	[Address(RVA = "0xAF86A0", Offset = "0xAF86A0", VA = "0xAF86A0")]
	private void JIIFNAAFFOF(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001958")]
	[Address(RVA = "0xAF8713", Offset = "0xAF8713", VA = "0xAF8713")]
	public void GCFCDPLNHND(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x600195D")]
	[Address(RVA = "0xAF877C", Offset = "0xAF877C", VA = "0xAF877C")]
	[CompilerGenerated]
	private void MFALKGKIDCD(float IKMFIFIMNBJ)
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600195F")]
	[Address(RVA = "0xAF87F1", Offset = "0xAF87F1", VA = "0xAF87F1")]
	public Image NCOKBEKCELM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001960")]
	[Address(RVA = "0xAF88D5", Offset = "0xAF88D5", VA = "0xAF88D5")]
	public void FMNPCDPAHBL(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001962")]
	[Address(RVA = "0xAF88FD", Offset = "0xAF88FD", VA = "0xAF88FD")]
	private void HKANJLIIICB(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001964")]
	[Address(RVA = "0xAF8A54", Offset = "0xAF8A54", VA = "0xAF8A54")]
	public Color LBGANMHNAEL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001966")]
	[Address(RVA = "0xAF8A9C", Offset = "0xAF8A9C", VA = "0xAF8A9C")]
	private float NCJEAIEMIMP()
	{
		int num = 0;
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
		}
		Text text = default;
		if ((object)text == null)
		{
		}
		int num3 = 0;
		Text text2 = default;
		if ((object)text2 == null)
		{
		}
		Text text3 = default;
		if ((object)text3 == null)
		{
		}
		float result = default;
		return result;
	}

	[Token(Token = "0x6001967")]
	[Address(RVA = "0xAF8DB6", Offset = "0xAF8DB6", VA = "0xAF8DB6", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001968")]
	[Address(RVA = "0xAF5804", Offset = "0xAF5804", VA = "0xAF5804")]
	private void BHPJNNGOIPG()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			if ((object)NOBHCFNOKAD == null)
			{
			}
			if (0 == 0)
			{
			}
			Text text = default;
			if ((object)text == null)
			{
			}
			int num3 = 0;
			Text text2 = default;
			if ((object)text2 == null)
			{
			}
			int num4 = 0;
			if ((object)text2 == null)
			{
			}
			CanvasGroup canvasGroup = default;
			if ((object)canvasGroup == null)
			{
			}
			int num5 = 0;
			if ((object)canvasGroup == null)
			{
			}
			if ((object)canvasGroup == null)
			{
			}
			Text text3 = default;
			if ((object)text3 == null)
			{
			}
			int num6 = 0;
			Text text4 = default;
			if ((object)text4 == null)
			{
			}
			int num7 = 0;
			Vector3 one = Vector3.one;
			if ((object)text4 == null)
			{
			}
			CanvasGroup canvasGroup2 = default;
			if ((object)canvasGroup2 != null)
			{
			}
		}
	}

	[Token(Token = "0x600196A")]
	[Address(RVA = "0xAF8F29", Offset = "0xAF8F29", VA = "0xAF8F29")]
	[CompilerGenerated]
	private void OEHPJNOHEII(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x600196B")]
	[Address(RVA = "0xAF8F9F", Offset = "0xAF8F9F", VA = "0xAF8F9F")]
	public RectTransform BNNANNLHACO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600196D")]
	[Address(RVA = "0xAF8FA7", Offset = "0xAF8FA7", VA = "0xAF8FA7", Slot = "109")]
	public void ENGHEPDLMMD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600196F")]
	[Address(RVA = "0xAF989A", Offset = "0xAF989A", VA = "0xAF989A")]
	public bool OLHAJCPMAIL()
	{
		bool result = default;
		return result;
	}

	[SpecialName]
	[Token(Token = "0x6001970")]
	[Address(RVA = "0xAF98B1", Offset = "0xAF98B1", VA = "0xAF98B1")]
	public void JHHJDCKGEPJ(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001973")]
	[Address(RVA = "0xAF990F", Offset = "0xAF990F", VA = "0xAF990F")]
	public RectTransform OAOIAHFNDPF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001974")]
	[Address(RVA = "0xAF9917", Offset = "0xAF9917", VA = "0xAF9917")]
	public void OMHLCHDGJAM(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001975")]
	[Address(RVA = "0xAF9938", Offset = "0xAF9938", VA = "0xAF9938", Slot = "110")]
	public void LIOBNAJCEBK()
	{
		//IL_000c: Expected I4, but got F4
		int num = 0;
		if (!TweenManager.TweenIsActive(0))
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			bool flag = default;
			if (!flag)
			{
				InputField inputField2 = default;
				if ((object)inputField2 == null)
				{
				}
				string text = default;
				if (text != null)
				{
				}
			}
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		int num3 = 0;
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		int num4 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num5 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num6 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num7 = 0;
		bool flag3 = default;
		if (flag3)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num8 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num9 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num10 = 0;
		bool flag4 = default;
		if (flag4)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num11 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num12 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num13 = 0;
		bool flag5 = default;
		if (flag5)
		{
			RectTransform rectTransform5 = default;
			if ((object)rectTransform5 == null)
			{
			}
			RectTransform rectTransform6 = default;
			if ((object)rectTransform6 == null)
			{
			}
			int num14 = 0;
			RectTransform rectTransform7 = default;
			if ((object)rectTransform7 == null)
			{
			}
			RectTransform rectTransform8 = default;
			if ((object)rectTransform8 == null)
			{
			}
			RectTransform rectTransform9 = default;
			if ((object)rectTransform9 == null)
			{
			}
			int num15 = 0;
			RectTransform rectTransform10 = default;
			if ((object)rectTransform10 != null)
			{
			}
		}
	}

	[Token(Token = "0x6001977")]
	[Address(RVA = "0xAFA58A", Offset = "0xAFA58A", VA = "0xAFA58A", Slot = "111")]
	public void PKOJPLLAAKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001978")]
	[Address(RVA = "0xAFAE8D", Offset = "0xAFAE8D", VA = "0xAFAE8D")]
	private void LGKDANHDEAN()
	{
		int num = 0;
		TweenManager.HOCGJBBEGLJ(num, (byte)num != 0);
	}

	[Token(Token = "0x600197A")]
	[Address(RVA = "0xAFAEE1", Offset = "0xAFAEE1", VA = "0xAFAEE1", Slot = "13")]
	protected override void OnDidApplyAnimationProperties()
	{
	}

	[SpecialName]
	[Token(Token = "0x600197C")]
	[Address(RVA = "0xAFAF48", Offset = "0xAFAF48", VA = "0xAFAF48")]
	public void MODKOHGGPJO(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x600197D")]
	[Address(RVA = "0xAFAF57", Offset = "0xAFAF57", VA = "0xAFAF57")]
	public bool EAJEIMFBAHJ()
	{
		int num = 0;
		num++;
		bool result = default;
		return result;
	}

	[SpecialName]
	[Token(Token = "0x600197E")]
	[Address(RVA = "0xAFA344", Offset = "0xAFA344", VA = "0xAFA344")]
	public RectTransform APGJKHAHHJE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001981")]
	[Address(RVA = "0xAFB006", Offset = "0xAFB006", VA = "0xAFB006")]
	public void DNIDLBEDFGC(RectTransform PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001982")]
	[Address(RVA = "0xAFB038", Offset = "0xAFB038", VA = "0xAFB038", Slot = "92")]
	public void SetLayoutHorizontal()
	{
		//IL_000c: Expected I4, but got F4
		int num = 0;
		if (!TweenManager.TweenIsActive(0))
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			bool flag = default;
			if (!flag)
			{
				InputField inputField2 = default;
				if ((object)inputField2 == null)
				{
				}
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
				int num3 = default;
				if (num3 <= 0)
				{
				}
			}
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num4 = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		int num5 = 0;
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		int num6 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num7 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num8 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num9 = 0;
		bool flag3 = default;
		if (flag3)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num10 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num11 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num12 = 0;
		bool flag4 = default;
		if (flag4)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num13 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num14 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num15 = 0;
		bool flag5 = default;
		if (flag5)
		{
			RectTransform rectTransform5 = default;
			if ((object)rectTransform5 == null)
			{
			}
			RectTransform rectTransform6 = default;
			if ((object)rectTransform6 == null)
			{
			}
			int num16 = 0;
			RectTransform rectTransform7 = default;
			if ((object)rectTransform7 == null)
			{
			}
			RectTransform rectTransform8 = default;
			if ((object)rectTransform8 == null)
			{
			}
			RectTransform rectTransform9 = default;
			if ((object)rectTransform9 == null)
			{
			}
			int num17 = 0;
			RectTransform rectTransform10 = default;
			if ((object)rectTransform10 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6001983")]
	[Address(RVA = "0xAFBA5D", Offset = "0xAFBA5D", VA = "0xAFBA5D")]
	public bool DEACPEMGOAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001986")]
	[Address(RVA = "0xAFBA97", Offset = "0xAFBA97", VA = "0xAFBA97")]
	[CompilerGenerated]
	private void IEODEICFODL(float IKMFIFIMNBJ)
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001987")]
	[Address(RVA = "0xAFBAE8", Offset = "0xAFBAE8", VA = "0xAFBAE8")]
	public void FIPANAHKIHO(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001988")]
	[Address(RVA = "0xAFBB1A", Offset = "0xAFBB1A", VA = "0xAFBB1A")]
	public void FFMFKNEKNJB(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600198A")]
	[Address(RVA = "0xAFBB44", Offset = "0xAFBB44", VA = "0xAFBB44")]
	public Color KLABLJDGBJP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600198C")]
	[Address(RVA = "0xAFBB74", Offset = "0xAFBB74", VA = "0xAFBB74")]
	public void GBMMKBNJAKK(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x600198D")]
	[Address(RVA = "0xAF8DF9", Offset = "0xAF8DF9", VA = "0xAF8DF9")]
	public void OnTextChanged()
	{
	}

	[Token(Token = "0x600198E")]
	[Address(RVA = "0xAFBB9C", Offset = "0xAFBB9C", VA = "0xAFBB9C")]
	[CompilerGenerated]
	private void DGCLDAHOGPF(float IKMFIFIMNBJ)
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x600198F")]
	[Address(RVA = "0xAFBC4D", Offset = "0xAFBC4D", VA = "0xAFBC4D")]
	public void MLGLNFIGEIN(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001990")]
	[Address(RVA = "0xAFBC79", Offset = "0xAFBC79", VA = "0xAFBC79")]
	public RectTransform FBGKPKPKIHC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001991")]
	[Address(RVA = "0xAFBC81", Offset = "0xAFBC81", VA = "0xAFBC81")]
	public Color KINPNDAJCPE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001992")]
	[Address(RVA = "0xAFBCA5", Offset = "0xAFBCA5", VA = "0xAFBCA5")]
	public void BFIDKCNIOLM(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001994")]
	[Address(RVA = "0xAFBCEA", Offset = "0xAFBCEA", VA = "0xAFBCEA")]
	public Color DNJKALPCGAH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001997")]
	[Address(RVA = "0xAFBD37", Offset = "0xAFBD37", VA = "0xAFBD37")]
	public void MILDDPGKFLN(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001998")]
	[Address(RVA = "0xAFBD58", Offset = "0xAFBD58", VA = "0xAFBD58")]
	private void HOEENMFAJBD(bool PKFNMMMPPHM = false)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			return;
		}
		CanvasGroup canvasGroup = default;
		if (flag2)
		{
			int num3 = 0;
			Vector2 zero = Vector2.zero;
			if (num3 == 0)
			{
			}
			int num4 = 0;
			if ((object)canvasGroup != null)
			{
			}
		}
		int num5 = 0;
		if ((object)canvasGroup == null)
		{
		}
		if ((object)canvasGroup == null)
		{
		}
		int num6 = 0;
		Vector3 mousePosition = Input.mousePosition;
		if ((object)canvasGroup == null)
		{
		}
		if ((object)canvasGroup == null)
		{
		}
		int num7 = 0;
		if ((object)canvasGroup == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		int num8 = 0;
		int num9 = 0;
		num9++;
	}

	[SpecialName]
	[Token(Token = "0x6001999")]
	[Address(RVA = "0xAFC41E", Offset = "0xAFC41E", VA = "0xAFC41E")]
	public AACIDDJKKFL KBFGOFHEMAG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600199A")]
	[Address(RVA = "0xAFC429", Offset = "0xAFC429", VA = "0xAFC429")]
	public string JHNJKFFCEDN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600199D")]
	[Address(RVA = "0xAFC45D", Offset = "0xAFC45D", VA = "0xAFC45D", Slot = "112")]
	protected virtual void KOIEKHPMDBG()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			bool flag = default;
			if (flag)
			{
			}
			int num2 = 0;
			EventSystem current = EventSystem.current;
		}
	}

	[Token(Token = "0x600199E")]
	[Address(RVA = "0xAFC592", Offset = "0xAFC592", VA = "0xAFC592")]
	private void DCKGMJHOCJL(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x600199F")]
	[Address(RVA = "0xAFC608", Offset = "0xAFC608", VA = "0xAFC608")]
	[CompilerGenerated]
	private void KLKCJPHNALF()
	{
	}

	[Token(Token = "0x60019A0")]
	[Address(RVA = "0xAFC630", Offset = "0xAFC630", VA = "0xAFC630", Slot = "10")]
	protected override void OnRectTransformDimensionsChange()
	{
	}

	[Token(Token = "0x60019A2")]
	[Address(RVA = "0xAF75B3", Offset = "0xAF75B3", VA = "0xAF75B3")]
	private void MEFABFFEFFN()
	{
		int num = 0;
		TweenManager.EndTween(num, (byte)num != 0);
	}

	[Token(Token = "0x60019A3")]
	[Address(RVA = "0xAF44F3", Offset = "0xAF44F3", VA = "0xAF44F3")]
	public void OEMFPANPGPD()
	{
	}

	[SpecialName]
	[Token(Token = "0x60019A4")]
	[Address(RVA = "0xAFC86F", Offset = "0xAFC86F", VA = "0xAFC86F")]
	public void CHDMABAHOII(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019A5")]
	[Address(RVA = "0xAFC890", Offset = "0xAFC890", VA = "0xAFC890")]
	public void FIHPCFLEJHD(bool PIABGLFGICC)
	{
		GameObject gameObject = default;
		if ((object)gameObject != null)
		{
		}
	}

	[Token(Token = "0x60019A6")]
	[Address(RVA = "0xAFC91B", Offset = "0xAFC91B", VA = "0xAFC91B")]
	[CompilerGenerated]
	private void DHPPJDMMNLA(float IKMFIFIMNBJ)
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup != null)
		{
		}
	}

	[Token(Token = "0x60019A7")]
	[Address(RVA = "0xAF944E", Offset = "0xAF944E", VA = "0xAF944E")]
	private float KPJMENGANCF()
	{
		int num = 0;
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
		}
		Text text = default;
		if ((object)text == null)
		{
		}
		int num3 = 0;
		Text text2 = default;
		if ((object)text2 == null)
		{
		}
		Text text3 = default;
		if ((object)text3 == null)
		{
		}
		float result = default;
		return result;
	}

	[SpecialName]
	[Token(Token = "0x60019A8")]
	[Address(RVA = "0xAFC96C", Offset = "0xAFC96C", VA = "0xAFC96C")]
	public void GJJPMEMBJKD(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019AB")]
	[Address(RVA = "0xAFC9AE", Offset = "0xAFC9AE", VA = "0xAFC9AE")]
	public void JGLLFMJIPHO(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x60019AC")]
	[Address(RVA = "0xAFC9CF", Offset = "0xAFC9CF", VA = "0xAFC9CF", Slot = "113")]
	protected virtual void EJLPAOCLEGE()
	{
	}

	[Token(Token = "0x60019AD")]
	[Address(RVA = "0xAFCA12", Offset = "0xAFCA12", VA = "0xAFCA12")]
	private void GAPCIDHMLGE()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Text text = default;
			if ((object)text == null)
			{
			}
			int num2 = 0;
			bool flag2 = default;
			Text text2 = default;
			if (flag2 && (object)text2 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60019AE")]
	[Address(RVA = "0xAFCB38", Offset = "0xAFCB38", VA = "0xAFCB38", Slot = "114")]
	public float KEEJLPFKCGP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019B0")]
	[Address(RVA = "0xAFCB8D", Offset = "0xAFCB8D", VA = "0xAFCB8D")]
	public void ClearText()
	{
		InputField inputField = default;
		float b = ((Selectable)inputField).m_Colors.m_DisabledColor.b;
		if ((object)inputField != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60019B1")]
	[Address(RVA = "0xAFCC3B", Offset = "0xAFCC3B", VA = "0xAFCC3B")]
	public RectTransform IFOCAFBLKBL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019B2")]
	[Address(RVA = "0xAF4644", Offset = "0xAF4644", VA = "0xAF4644")]
	public void SetLayoutDirty()
	{
		int num = 0;
	}

	[Token(Token = "0x60019B3")]
	[Address(RVA = "0xAF8560", Offset = "0xAF8560", VA = "0xAF8560")]
	public void DKHHCMCBGMP()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x60019B4")]
	[Address(RVA = "0xAFCC43", Offset = "0xAFCC43", VA = "0xAFCC43")]
	public CanvasGroup FBAEHMGAJMF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019B5")]
	[Address(RVA = "0xAFCD00", Offset = "0xAFCD00", VA = "0xAFCD00")]
	public void FOLDIIEGGEP(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019B7")]
	[Address(RVA = "0xAFCD3A", Offset = "0xAFCD3A", VA = "0xAFCD3A")]
	public void KKFEFNPOHDM(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019B8")]
	[Address(RVA = "0xAFCD5B", Offset = "0xAFCD5B", VA = "0xAFCD5B")]
	public void JJEKLOIIPLH(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019B9")]
	[Address(RVA = "0xAF9768", Offset = "0xAF9768", VA = "0xAF9768")]
	public Text KMFEGBJBIGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019BD")]
	[Address(RVA = "0xAFCE0B", Offset = "0xAFCE0B", VA = "0xAFCE0B")]
	public bool GLPHFHLALOJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019BE")]
	[Address(RVA = "0xAF7D1E", Offset = "0xAF7D1E", VA = "0xAF7D1E")]
	public bool IsSelected()
	{
		bool result = default;
		return result;
	}

	[Token(Token = "0x60019C0")]
	[Address(RVA = "0xAF63B7", Offset = "0xAF63B7", VA = "0xAF63B7")]
	private void LJGKDJKPPCF()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			if ((flag ? 1 : 0) > (false ? 1 : 0))
			{
				int num2 = 0;
			}
			InputField inputField2 = default;
			if ((object)inputField2 == null)
			{
			}
			string text = default;
			if (text == null)
			{
			}
			int num3 = 0;
			Text text2 = default;
			if ((object)text2 != null)
			{
			}
		}
	}

	[Token(Token = "0x60019C1")]
	[Address(RVA = "0xAFCE3C", Offset = "0xAFCE3C", VA = "0xAFCE3C", Slot = "5")]
	protected override void OnEnable()
	{
	}

	[Token(Token = "0x60019C4")]
	[Address(RVA = "0xAFCEC9", Offset = "0xAFCEC9", VA = "0xAFCEC9")]
	private void PKPNAOBDMNB(bool PKFNMMMPPHM = false)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			return;
		}
		CanvasGroup canvasGroup = default;
		if (flag2)
		{
			int num3 = 0;
			Vector2 zero = Vector2.zero;
			if (num3 == 0)
			{
			}
			int num4 = 0;
			if ((object)canvasGroup != null)
			{
			}
		}
		int num5 = 0;
		if ((object)canvasGroup == null)
		{
		}
		if ((object)canvasGroup == null)
		{
		}
		int num6 = 0;
		Vector3 mousePosition = Input.mousePosition;
		if ((object)canvasGroup == null)
		{
		}
		if ((object)canvasGroup == null)
		{
		}
		int num7 = 0;
		if ((object)canvasGroup == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		int num8 = 0;
	}

	[Token(Token = "0x60019C5")]
	[Address(RVA = "0xAFD534", Offset = "0xAFD534", VA = "0xAFD534")]
	private void ECKAKOPKJHA(bool PKFNMMMPPHM = false)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
			return;
		}
		CanvasGroup canvasGroup = default;
		if (flag2)
		{
			int num3 = 0;
			Vector2 zero = Vector2.zero;
			if (num3 == 0)
			{
			}
			int num4 = 0;
			if ((object)canvasGroup != null)
			{
			}
		}
		int num5 = 0;
		if ((object)canvasGroup == null)
		{
		}
		if ((object)canvasGroup == null)
		{
		}
		int num6 = 0;
		Vector3 mousePosition = Input.mousePosition;
		if ((object)canvasGroup == null)
		{
		}
		if ((object)canvasGroup == null)
		{
		}
		int num7 = 0;
		if ((object)canvasGroup == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		int num8 = 0;
	}

	[Token(Token = "0x60019C7")]
	[Address(RVA = "0xAFDBE8", Offset = "0xAFDBE8", VA = "0xAFDBE8")]
	[CompilerGenerated]
	private void FGLAGIJIHDC()
	{
	}

	[SpecialName]
	[Token(Token = "0x60019C8")]
	[Address(RVA = "0xAFDC10", Offset = "0xAFDC10", VA = "0xAFDC10")]
	public Color LHFECKBDGMI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019C9")]
	[Address(RVA = "0xAFDC34", Offset = "0xAFDC34", VA = "0xAFDC34")]
	public Color ENBBAKMPOFO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019CA")]
	[Address(RVA = "0xAFDC58", Offset = "0xAFDC58", VA = "0xAFDC58")]
	public void BLJKLNPACIP(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019CC")]
	[Address(RVA = "0xAFDC79", Offset = "0xAFDC79", VA = "0xAFDC79")]
	public Text BMCLMFKBNJE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019CD")]
	[Address(RVA = "0xAFDD6C", Offset = "0xAFDD6C", VA = "0xAFDD6C")]
	private void HNDGKAIEJCM(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x60019CF")]
	[Address(RVA = "0xAFDDE2", Offset = "0xAFDDE2", VA = "0xAFDDE2")]
	public void HLMIPODKJGH()
	{
		InputField inputField = default;
		float b = ((Selectable)inputField).m_Colors.m_DisabledColor.b;
		if ((object)inputField != null)
		{
		}
	}

	[Token(Token = "0x60019D0")]
	[Address(RVA = "0xAFDE90", Offset = "0xAFDE90", VA = "0xAFDE90", Slot = "115")]
	public void OKBDIJMKPGM(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019D1")]
	[Address(RVA = "0xAFDECB", Offset = "0xAFDECB", VA = "0xAFDECB")]
	public Color DHMPBHJEPAC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019D2")]
	[Address(RVA = "0xAFDEEF", Offset = "0xAFDEEF", VA = "0xAFDEEF")]
	public void HPHKHPJOGBB(bool PIABGLFGICC)
	{
		InputField inputField = default;
		if ((object)inputField != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60019D4")]
	[Address(RVA = "0xAFDF77", Offset = "0xAFDF77", VA = "0xAFDF77")]
	public void NMABPOHFLPK(AACIDDJKKFL PIABGLFGICC)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x60019DA")]
	[Address(RVA = "0xAFE07C", Offset = "0xAFE07C", VA = "0xAFE07C")]
	public void NJMPAJKNLFA()
	{
		InputField inputField = default;
		float b = ((Selectable)inputField).m_Colors.m_DisabledColor.b;
		if ((object)inputField != null)
		{
		}
	}

	[Token(Token = "0x60019DB")]
	[Address(RVA = "0xAFE12A", Offset = "0xAFE12A", VA = "0xAFE12A")]
	private void HFNOJBFBDPB()
	{
		int num = 0;
		TweenManager.EndTween(num, (byte)num != 0);
	}

	[Token(Token = "0x60019DD")]
	[Address(RVA = "0xAFC656", Offset = "0xAFC656", VA = "0xAFC656")]
	private void LNANNGPFEJF()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			if ((flag ? 1 : 0) > (false ? 1 : 0))
			{
				int num2 = 0;
			}
			InputField inputField2 = default;
			if ((object)inputField2 == null)
			{
			}
			string text = default;
			if (text == null)
			{
			}
			int num3 = 0;
			Text text2 = default;
			if ((object)text2 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60019DE")]
	[Address(RVA = "0xAFE168", Offset = "0xAFE168", VA = "0xAFE168")]
	public bool CKIOHCJLPPP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019E0")]
	[Address(RVA = "0xAFE179", Offset = "0xAFE179", VA = "0xAFE179")]
	public Color GFFFFKLCLCL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019E2")]
	[Address(RVA = "0xAFE1BE", Offset = "0xAFE1BE", VA = "0xAFE1BE")]
	public void CMDKKPLKKKJ(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019E3")]
	[Address(RVA = "0xAFE200", Offset = "0xAFE200", VA = "0xAFE200")]
	public CanvasGroup IIGPMNHKFJO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019E4")]
	[Address(RVA = "0xAFE2E4", Offset = "0xAFE2E4", VA = "0xAFE2E4", Slot = "116")]
	public void JPPGFAFENJG()
	{
		//IL_000c: Expected I4, but got F4
		int num = 0;
		if (!TweenManager.TweenIsActive(0))
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			bool flag = default;
			if (!flag)
			{
				InputField inputField2 = default;
				if ((object)inputField2 == null)
				{
				}
				string text = default;
				if (text == null)
				{
				}
				int num2 = 0;
			}
		}
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num3 = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		int num4 = 0;
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		int num5 = 0;
		bool flag2 = default;
		if (flag2)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num6 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num7 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num8 = 0;
		bool flag3 = default;
		if (flag3)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num9 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num10 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num11 = 0;
		bool flag4 = default;
		if (flag4)
		{
			if ((object)rectTransform4 == null)
			{
			}
			int num12 = 0;
			if ((object)rectTransform4 == null)
			{
			}
			if ((object)rectTransform4 == null)
			{
			}
			int num13 = 0;
			if ((object)rectTransform4 != null)
			{
			}
		}
		int num14 = 0;
		bool flag5 = default;
		if (flag5)
		{
			RectTransform rectTransform5 = default;
			if ((object)rectTransform5 == null)
			{
			}
			RectTransform rectTransform6 = default;
			if ((object)rectTransform6 == null)
			{
			}
			int num15 = 0;
			RectTransform rectTransform7 = default;
			if ((object)rectTransform7 == null)
			{
			}
			RectTransform rectTransform8 = default;
			if ((object)rectTransform8 == null)
			{
			}
			RectTransform rectTransform9 = default;
			if ((object)rectTransform9 == null)
			{
			}
			int num16 = 0;
			RectTransform rectTransform10 = default;
			if ((object)rectTransform10 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60019E6")]
	[Address(RVA = "0xAFED32", Offset = "0xAFED32", VA = "0xAFED32")]
	public void BKLHJDLKEDD(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019E8")]
	[Address(RVA = "0xAFED4C", Offset = "0xAFED4C", VA = "0xAFED4C")]
	public Color CKPAIGMDAGK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019E9")]
	[Address(RVA = "0xAFED70", Offset = "0xAFED70", VA = "0xAFED70")]
	public CanvasGroup BOJFPHJFNAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019EA")]
	[Address(RVA = "0xAFEE54", Offset = "0xAFEE54", VA = "0xAFEE54", Slot = "117")]
	protected virtual void NABOHJCABOE()
	{
	}

	[Token(Token = "0x60019EB")]
	[Address(RVA = "0xAFEE87", Offset = "0xAFEE87", VA = "0xAFEE87")]
	private void LOHAGOOGKGN()
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		int num = 0;
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		CanvasGroup canvasGroup3 = default;
		if ((object)canvasGroup3 == null)
		{
		}
		GameObject gameObject = default;
		if ((object)gameObject != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60019EE")]
	[Address(RVA = "0xAFEF88", Offset = "0xAFEF88", VA = "0xAFEF88")]
	public Color JGJHPBAPKCI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019EF")]
	[Address(RVA = "0xAFEFAC", Offset = "0xAFEFAC", VA = "0xAFEFAC", Slot = "51")]
	protected override void Update()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			bool flag = default;
			if (flag)
			{
			}
			int num2 = 0;
			EventSystem current = EventSystem.current;
		}
	}

	[Token(Token = "0x60019F0")]
	[Address(RVA = "0xAF6675", Offset = "0xAF6675", VA = "0xAF6675")]
	private void OJBEIHGLJBM()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			if ((object)BMCLMFKBNJE() == null)
			{
			}
			if (0 == 0)
			{
			}
			Text text = default;
			if ((object)text == null)
			{
			}
			int num3 = 0;
			Text text2 = default;
			if ((object)text2 == null)
			{
			}
			int num4 = 0;
			if ((object)text2 == null)
			{
			}
			CanvasGroup canvasGroup = default;
			if ((object)canvasGroup == null)
			{
			}
			int num5 = 0;
			if ((object)canvasGroup == null)
			{
			}
			if ((object)canvasGroup == null)
			{
			}
			Text text3 = default;
			if ((object)text3 == null)
			{
			}
			int num6 = 0;
			Text text4 = default;
			if ((object)text4 == null)
			{
			}
			int num7 = 0;
			Vector3 one = Vector3.one;
			if ((object)text4 == null)
			{
			}
			CanvasGroup canvasGroup2 = default;
			if ((object)canvasGroup2 != null)
			{
			}
		}
	}

	[Token(Token = "0x60019F2")]
	[Address(RVA = "0xAF81C0", Offset = "0xAF81C0", VA = "0xAF81C0")]
	private void ODDIMNLPKNE()
	{
		int num = 0;
		TweenManager.EndTween(num, (byte)num != 0);
		InputField inputField = default;
		if ((object)inputField == null)
		{
		}
		if (!inputField.isFocused)
		{
			InputField inputField2 = default;
			if ((object)inputField2 == null)
			{
			}
			string text = inputField2.text;
			if (text == null)
			{
			}
			if (text.Length == 0)
			{
				int num2 = 0;
			}
		}
	}

	[Token(Token = "0x60019F3")]
	[Address(RVA = "0xAFF0E1", Offset = "0xAFF0E1", VA = "0xAFF0E1")]
	[CompilerGenerated]
	private void DBOJJNKJKPI(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x60019F4")]
	[Address(RVA = "0xAFF157", Offset = "0xAFF157", VA = "0xAFF157")]
	public bool KOGPLJLEFGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019F5")]
	[Address(RVA = "0xAFF160", Offset = "0xAFF160", VA = "0xAFF160")]
	public RectTransform OCGCMINMDOA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019F6")]
	[Address(RVA = "0xAF32E7", Offset = "0xAF32E7", VA = "0xAF32E7")]
	private void PNCNKJPOBDP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60019F8")]
	[Address(RVA = "0xAFF68B", Offset = "0xAFF68B", VA = "0xAFF68B")]
	public Text MEMDEIPLNBG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60019F9")]
	[Address(RVA = "0xAFF766", Offset = "0xAFF766", VA = "0xAFF766", Slot = "118")]
	protected virtual void PEAHGPBDMEL()
	{
	}

	[SpecialName]
	[Token(Token = "0x60019FB")]
	[Address(RVA = "0xAFF7BA", Offset = "0xAFF7BA", VA = "0xAFF7BA", Slot = "119")]
	public int GODGBLCOEAO()
	{
		int num = 0;
		return num + 1;
	}

	[Token(Token = "0x60019FC")]
	[Address(RVA = "0xAFF7BE", Offset = "0xAFF7BE", VA = "0xAFF7BE", Slot = "120")]
	protected virtual void ILMAFDLFPAK()
	{
	}

	[Token(Token = "0x60019FE")]
	[Address(RVA = "0xAFF80B", Offset = "0xAFF80B", VA = "0xAFF80B")]
	private void DCLPPGIDOJB()
	{
		int num = 0;
		TweenManager.EndTween(num, (byte)num != 0);
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001A04")]
	[Address(RVA = "0xAFF97A", Offset = "0xAFF97A", VA = "0xAFF97A", Slot = "94")]
	public void CalculateLayoutInputHorizontal()
	{
		//IL_0020: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		GameObject gameObject = default;
		if (flag)
		{
			if (num == 0)
			{
			}
			if ((object)gameObject == null)
			{
			}
			if (gameObject.activeSelf)
			{
				int num2 = 0;
			}
		}
		if ((Object)0 != gameObject)
		{
			if ((object)gameObject == null)
			{
			}
			GameObject gameObject2 = default;
			if ((object)gameObject2 == null)
			{
			}
			if (gameObject2.activeSelf)
			{
				int num3 = 0;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6001A07")]
	[Address(RVA = "0xAFFB87", Offset = "0xAFFB87", VA = "0xAFFB87")]
	public Color IDNKNCAFFLH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A08")]
	[Address(RVA = "0xAFFBAB", Offset = "0xAFFBAB", VA = "0xAFFBAB")]
	public RectTransform HJNPFCFPHHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A09")]
	[Address(RVA = "0xAFFBB3", Offset = "0xAFFBB3", VA = "0xAFFBB3")]
	private void NOMMCEKGNPI()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A0A")]
	[Address(RVA = "0xAFFBDB", Offset = "0xAFFBDB", VA = "0xAFFBDB")]
	public void DFDJNBIAEDL(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A0C")]
	[Address(RVA = "0xAFFC1D", Offset = "0xAFFC1D", VA = "0xAFFC1D", Slot = "95")]
	public void CalculateLayoutInputVertical()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A0D")]
	[Address(RVA = "0xAF451E", Offset = "0xAF451E", VA = "0xAF451E")]
	private void AGDFEGNMLFK()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Text text = default;
			if ((object)text == null)
			{
			}
			int num2 = 0;
			bool flag2 = default;
			Text text2 = default;
			if (flag2 && (object)text2 != null)
			{
			}
		}
	}

	[Token(Token = "0x6001A0E")]
	[Address(RVA = "0xB00101", Offset = "0xB00101", VA = "0xB00101")]
	private void FJHOMDKHCMF(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x6001A0F")]
	[Address(RVA = "0xB00177", Offset = "0xB00177", VA = "0xB00177")]
	private void PIFPJBDGAIG(float IKMFIFIMNBJ)
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001A11")]
	[Address(RVA = "0xB0027C", Offset = "0xB0027C", VA = "0xB0027C")]
	public void MMBKHBEEJKP(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A12")]
	[Address(RVA = "0xB0029D", Offset = "0xB0029D", VA = "0xB0029D", Slot = "103")]
	public void OnSelect(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6001A13")]
	[Address(RVA = "0xB002E7", Offset = "0xB002E7", VA = "0xB002E7")]
	private void CNDDLAIAILD()
	{
	}

	[Token(Token = "0x6001A14")]
	[Address(RVA = "0xB0030F", Offset = "0xB0030F", VA = "0xB0030F", Slot = "121")]
	protected virtual void AOCDHJFNNLE()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			InputField inputField = default;
			if ((object)inputField == null)
			{
			}
			bool flag = default;
			if (flag)
			{
			}
			int num2 = 0;
			EventSystem current = EventSystem.current;
		}
	}

	[Token(Token = "0x6001A15")]
	[Address(RVA = "0xB00444", Offset = "0xB00444", VA = "0xB00444")]
	[CompilerGenerated]
	private void FNJFLEMHGFA(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A17")]
	[Address(RVA = "0xB004B7", Offset = "0xB004B7", VA = "0xB004B7")]
	public void CMPCPJBOFMC(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A19")]
	[Address(RVA = "0xB004CE", Offset = "0xB004CE", VA = "0xB004CE")]
	public int CDODHOLNDHL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A1B")]
	[Address(RVA = "0xAFC3D1", Offset = "0xAFC3D1", VA = "0xAFC3D1")]
	private void GDBAKICAOPP()
	{
		int num = 0;
		TweenManager.NFEIEGGCFCH(num, (byte)num != 0);
		TweenManager.HOCGJBBEGLJ(num, AGMPJPEMLAO: true);
		TweenManager.HOCGJBBEGLJ(num, (byte)num != 0);
	}

	[Token(Token = "0x6001A1C")]
	[Address(RVA = "0xB00536", Offset = "0xB00536", VA = "0xB00536")]
	private void JPBGPEFNCHL(Color GIPDFNNJJJA)
	{
	}
}
