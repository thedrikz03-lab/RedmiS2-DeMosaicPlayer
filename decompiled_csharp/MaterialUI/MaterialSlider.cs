using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000CD")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MaterialSlider : WidgetController, ISelectHandler, IDeselectHandler, IPointerDownHandler, IPointerUpHandler, ILayoutGroup, ILayoutElement, IEventSystemHandler, ILayoutController
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400051F")]
	[SerializeField]
	private float offset;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000520")]
	[SerializeField]
	private float scale;

	[Token(Token = "0x4000521")]
	public static float vidTime;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000522")]
	public Text m_TimeText;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000523")]
	private float FLLGFKNLJDD;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000524")]
	private float PEDMHOJCAMI;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000525")]
	private bool EOGFJPMGCJC;

	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4000526")]
	private bool FLFMADEAFCB;

	[FieldOffset(Offset = "0x26")]
	[Token(Token = "0x4000527")]
	[SerializeField]
	private bool m_HasPopup;

	[FieldOffset(Offset = "0x27")]
	[Token(Token = "0x4000528")]
	[SerializeField]
	private bool m_HasDots;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000529")]
	[SerializeField]
	private float m_AnimationDuration;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400052A")]
	[SerializeField]
	private Color m_EnabledColor;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400052B")]
	[SerializeField]
	private Color m_DisabledColor;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400052C")]
	[SerializeField]
	private Color m_BackgroundColor;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400052D")]
	[SerializeField]
	private RectTransform m_SliderHandleTransform;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400052E")]
	[SerializeField]
	private Graphic m_HandleGraphic;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400052F")]
	private RectTransform GMJCNCOGKOM;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000530")]
	[SerializeField]
	private RectTransform m_PopupTransform;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000531")]
	[SerializeField]
	private Text m_PopupText;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000532")]
	[SerializeField]
	private Text m_ValueText;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000533")]
	[SerializeField]
	private string m_ValueTextSuffix;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000534")]
	[SerializeField]
	private MaterialInputField m_InputField;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000535")]
	[SerializeField]
	private RectTransform m_FillTransform;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000536")]
	[SerializeField]
	private Graphic m_BackgroundGraphic;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000537")]
	[SerializeField]
	private RectTransform m_LeftContentTransform;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000538")]
	[SerializeField]
	private RectTransform m_RightContentTransform;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000539")]
	[SerializeField]
	private RectTransform m_SliderContentTransform;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400053A")]
	[SerializeField]
	private RectTransform m_RectTransform;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x400053B")]
	[SerializeField]
	private VectorImageData m_DotTemplateIcon;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400053C")]
	[SerializeField]
	private Graphic[] m_DotGraphics;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x400053D")]
	[SerializeField]
	private int m_NumberOfDots;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400053E")]
	private RectTransform NGIGDBFFLLI;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x400053F")]
	private Slider DBFNLGKBLPD;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000540")]
	private CanvasGroup HNOLNLPLBHI;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000541")]
	private Canvas PCODHACJCPH;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000542")]
	private bool JLBDAOJKBCN;

	[FieldOffset(Offset = "0xB1")]
	[Token(Token = "0x4000543")]
	[SerializeField]
	private bool m_HasManualPreferredWidth;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000544")]
	[SerializeField]
	private float m_ManualPreferredWidth;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000545")]
	[SerializeField]
	private bool m_Interactable;

	[FieldOffset(Offset = "0xB9")]
	[Token(Token = "0x4000546")]
	[SerializeField]
	private bool m_LowLeftDisabledOpacity;

	[FieldOffset(Offset = "0xBA")]
	[Token(Token = "0x4000547")]
	[SerializeField]
	private bool m_LowRightDisabledOpacity;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000548")]
	[SerializeField]
	private CanvasGroup m_LeftCanvasGroup;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000549")]
	[SerializeField]
	private CanvasGroup m_RightCanvasGroup;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x400054A")]
	private int KEAKKMJFHGI;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400054B")]
	private int NMLOCDGFMIL;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x400054C")]
	private int NAHDBAKCKIC;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400054D")]
	private int IDGFEIMOPKA;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x400054E")]
	private int EHPBEOFCAOJ;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400054F")]
	private int BDDIEANIFMM;

	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x4000550")]
	private DrivenRectTransformTracker HBNFCKLKFBP;

	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000551")]
	private float HJMBMEOLOME;

	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x4000552")]
	private float IHBGFHMPAHE;

	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000553")]
	private float CMOPJHMGLON;

	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x4000554")]
	private float NPLAFJIFIFF;

	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000555")]
	private float HDILAHJPCKL;

	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x4000556")]
	private float NDMKEPJJBGB;

	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000557")]
	private MaterialUIScaler HPHCIPBEOMM;

	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x4000558")]
	private bool EGEOLEEBOAK;

	[Token(Token = "0x170001E8")]
	public bool ONPLLKCFHOK
	{
		[Token(Token = "0x6001AD2")]
		[Address(RVA = "0xA0AE62", Offset = "0xA0AE62", VA = "0xA0AE62")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AD0")]
		[Address(RVA = "0xA0AB39", Offset = "0xA0AB39", VA = "0xA0AB39")]
		set
		{
		}
	}

	[Token(Token = "0x170001E9")]
	public bool HHHGJGHJHEN
	{
		[Token(Token = "0x6001AD7")]
		[Address(RVA = "0xA0B2AF", Offset = "0xA0B2AF", VA = "0xA0B2AF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AB5")]
		[Address(RVA = "0xA0997F", Offset = "0xA0997F", VA = "0xA0997F")]
		set
		{
		}
	}

	[Token(Token = "0x170001EA")]
	public bool LKEDBELLKEK
	{
		[Token(Token = "0x6001AB7")]
		[Address(RVA = "0xA099F0", Offset = "0xA099F0", VA = "0xA099F0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AD9")]
		[Address(RVA = "0xA0B2C4", Offset = "0xA0B2C4", VA = "0xA0B2C4")]
		set
		{
		}
	}

	[Token(Token = "0x170001EB")]
	public float EAKPFFJJHKD
	{
		[Token(Token = "0x6001AE1")]
		[Address(RVA = "0xA0BB9F", Offset = "0xA0BB9F", VA = "0xA0BB9F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AB0")]
		[Address(RVA = "0xA0924F", Offset = "0xA0924F", VA = "0xA0924F")]
		set
		{
		}
	}

	[Token(Token = "0x170001EC")]
	public Color FEENEBLBHBD
	{
		[Token(Token = "0x6001AE3")]
		[Address(RVA = "0xA0BBA7", Offset = "0xA0BBA7", VA = "0xA0BBA7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AF8")]
		[Address(RVA = "0xA0AB45", Offset = "0xA0AB45", VA = "0xA0AB45")]
		set
		{
			int num = 0;
			int num2 = 0;
			bool flag = default;
			if (flag)
			{
			}
			int num3 = 0;
			num3++;
			int num4 = 0;
			int num5 = 0;
			bool flag2 = default;
			while (flag2)
			{
			}
			Slider slider = default;
			if ((object)slider == null)
			{
			}
			if ((object)slider == null)
			{
			}
			int num6 = 0;
			if ((object)slider == null)
			{
			}
			if ((object)slider != null)
			{
			}
		}
	}

	[Token(Token = "0x170001ED")]
	public Color JJBLLKHBJBA
	{
		[Token(Token = "0x6001A88")]
		[Address(RVA = "0xA05774", Offset = "0xA05774", VA = "0xA05774")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AE0")]
		[Address(RVA = "0xA0B882", Offset = "0xA0B882", VA = "0xA0B882")]
		set
		{
			int num = 0;
			int num2 = 0;
			bool flag = default;
			if (flag)
			{
			}
			int num3 = 0;
			num3++;
			int num4 = 0;
			int num5 = 0;
			bool flag2 = default;
			while (flag2)
			{
			}
			Slider slider = default;
			if ((object)slider == null)
			{
			}
			if ((object)slider == null)
			{
			}
			int num6 = 0;
			if ((object)slider == null)
			{
			}
			if ((object)slider != null)
			{
			}
		}
	}

	[Token(Token = "0x170001EE")]
	public Color GAKALLAJOPI
	{
		[Token(Token = "0x6001ADB")]
		[Address(RVA = "0xA0B2D0", Offset = "0xA0B2D0", VA = "0xA0B2D0")]
		get
		{
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					int num2 = 0;
					if (flag2)
					{
						/*Error: End of method reached without returning.*/;
					}
				}
			}
		}
		[Token(Token = "0x6001AB1")]
		[Address(RVA = "0xA0925F", Offset = "0xA0925F", VA = "0xA0925F")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
			}
		}
	}

	[Token(Token = "0x170001EF")]
	public RectTransform OFCDKEICHCG
	{
		[Token(Token = "0x6001AC6")]
		[Address(RVA = "0xA0A8DA", Offset = "0xA0A8DA", VA = "0xA0A8DA")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AA7")]
		[Address(RVA = "0xA08FBD", Offset = "0xA08FBD", VA = "0xA08FBD")]
		set
		{
		}
	}

	[Token(Token = "0x170001F0")]
	public Graphic OAGPFKNCIOJ
	{
		[Token(Token = "0x6001AAD")]
		[Address(RVA = "0xA0905B", Offset = "0xA0905B", VA = "0xA0905B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AFA")]
		[Address(RVA = "0xA0C9F4", Offset = "0xA0C9F4", VA = "0xA0C9F4")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
			}
		}
	}

	[Token(Token = "0x170001F1")]
	public RectTransform LJCHELOIIFO
	{
		[Token(Token = "0x6001AC1")]
		[Address(RVA = "0xA06449", Offset = "0xA06449", VA = "0xA06449")]
		get
		{
			int num = 0;
			bool flag = default;
			if (flag)
			{
				int num2 = 0;
				bool flag2 = default;
				if (!flag2)
				{
				}
			}
			RectTransform result = default;
			return result;
		}
	}

	[Token(Token = "0x170001F2")]
	public RectTransform DDLAFFIMJOH
	{
		[Token(Token = "0x6001A81")]
		[Address(RVA = "0xA054E3", Offset = "0xA054E3", VA = "0xA054E3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AD8")]
		[Address(RVA = "0xA0B2B8", Offset = "0xA0B2B8", VA = "0xA0B2B8")]
		set
		{
		}
	}

	[Token(Token = "0x170001F3")]
	public Text HGAPOENABFB
	{
		[Token(Token = "0x6001A84")]
		[Address(RVA = "0xA0575A", Offset = "0xA0575A", VA = "0xA0575A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AA2")]
		[Address(RVA = "0xA08F0D", Offset = "0xA08F0D", VA = "0xA08F0D")]
		set
		{
		}
	}

	[Token(Token = "0x170001F4")]
	public Text INFNGLKLMAA
	{
		[Token(Token = "0x6001A87")]
		[Address(RVA = "0xA0576C", Offset = "0xA0576C", VA = "0xA0576C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AAE")]
		[Address(RVA = "0xA09063", Offset = "0xA09063", VA = "0xA09063")]
		set
		{
		}
	}

	[Token(Token = "0x170001F5")]
	public MaterialInputField EKBPLKLHFGO
	{
		[Token(Token = "0x6001AC8")]
		[Address(RVA = "0xA0A8ED", Offset = "0xA0A8ED", VA = "0xA0A8ED")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AE8")]
		[Address(RVA = "0xA0BBFE", Offset = "0xA0BBFE", VA = "0xA0BBFE")]
		set
		{
		}
	}

	[Token(Token = "0x170001F6")]
	public RectTransform GLLCDBHJNOF
	{
		[Token(Token = "0x6001AB4")]
		[Address(RVA = "0xA09977", Offset = "0xA09977", VA = "0xA09977")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A99")]
		[Address(RVA = "0xA07F81", Offset = "0xA07F81", VA = "0xA07F81")]
		set
		{
		}
	}

	[Token(Token = "0x170001F7")]
	public Graphic GJFOOKPOAPH
	{
		[Token(Token = "0x6001AB8")]
		[Address(RVA = "0xA099F9", Offset = "0xA099F9", VA = "0xA099F9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AF2")]
		[Address(RVA = "0xA0C3A1", Offset = "0xA0C3A1", VA = "0xA0C3A1")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
			}
		}
	}

	[Token(Token = "0x170001F8")]
	public RectTransform IKJIDDBLBLP
	{
		[Token(Token = "0x6001AAC")]
		[Address(RVA = "0xA09050", Offset = "0xA09050", VA = "0xA09050")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001ACB")]
		[Address(RVA = "0xA0AA2C", Offset = "0xA0AA2C", VA = "0xA0AA2C")]
		set
		{
		}
	}

	[Token(Token = "0x170001F9")]
	public RectTransform KLEEECLKPLC
	{
		[Token(Token = "0x6001AAA")]
		[Address(RVA = "0xA0903D", Offset = "0xA0903D", VA = "0xA0903D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AED")]
		[Address(RVA = "0xA0BDB8", Offset = "0xA0BDB8", VA = "0xA0BDB8")]
		set
		{
		}
	}

	[Token(Token = "0x170001FA")]
	public RectTransform LPKAGGFOGGE
	{
		[Token(Token = "0x6001A9B")]
		[Address(RVA = "0xA08166", Offset = "0xA08166", VA = "0xA08166")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AA6")]
		[Address(RVA = "0xA08FAE", Offset = "0xA08FAE", VA = "0xA08FAE")]
		set
		{
		}
	}

	[Token(Token = "0x170001FB")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x6001A91")]
		[Address(RVA = "0xA07E64", Offset = "0xA07E64", VA = "0xA07E64")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AC9")]
		[Address(RVA = "0xA0A8F5", Offset = "0xA0A8F5", VA = "0xA0A8F5")]
		set
		{
		}
	}

	[Token(Token = "0x170001FC")]
	public VectorImageData BKLMHCBCALI
	{
		[Token(Token = "0x6001A9E")]
		[Address(RVA = "0xA08188", Offset = "0xA08188", VA = "0xA08188")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AA9")]
		[Address(RVA = "0xA0902E", Offset = "0xA0902E", VA = "0xA0902E")]
		set
		{
		}
	}

	[Token(Token = "0x170001FD")]
	public RectTransform JODDLBFHFBH
	{
		[Token(Token = "0x6001ADA")]
		[Address(RVA = "0xA06ED8", Offset = "0xA06ED8", VA = "0xA06ED8")]
		get
		{
			bool flag = default;
			bool flag2 = default;
			Transform transform = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					int num2 = 0;
					if (flag2 && (object)transform != null)
					{
						/*Error: End of method reached without returning.*/;
					}
				}
			}
		}
	}

	[Token(Token = "0x170001FE")]
	public Slider LPGKJCFHAOM
	{
		[Token(Token = "0x6001A9F")]
		[Address(RVA = "0xA053B3", Offset = "0xA053B3", VA = "0xA053B3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170001FF")]
	public CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x6001ABA")]
		[Address(RVA = "0xA0544B", Offset = "0xA0544B", VA = "0xA0544B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000200")]
	public Canvas HKAJJDKEKAM
	{
		[Token(Token = "0x6001A93")]
		[Address(RVA = "0xA07826", Offset = "0xA07826", VA = "0xA07826")]
		get
		{
			//IL_000c: Expected Obj, but got I4
			int num;
			bool flag = default;
			do
			{
				num = 0;
			}
			while (!flag);
			return ((Transform)num).LOFPLAEMIAG();
		}
	}

	[Token(Token = "0x17000201")]
	public bool IAMFCLIAEAB
	{
		[Token(Token = "0x6001AEF")]
		[Address(RVA = "0xA0C24E", Offset = "0xA0C24E", VA = "0xA0C24E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000202")]
	public bool EGNHKGLDJDC
	{
		[Token(Token = "0x6001AC5")]
		[Address(RVA = "0xA0A8CE", Offset = "0xA0A8CE", VA = "0xA0A8CE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A8F")]
		[Address(RVA = "0xA078CD", Offset = "0xA078CD", VA = "0xA078CD")]
		set
		{
		}
	}

	[Token(Token = "0x17000203")]
	public float PDDJEJAIAFO
	{
		[Token(Token = "0x6001AC7")]
		[Address(RVA = "0xA0A8E2", Offset = "0xA0A8E2", VA = "0xA0A8E2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AC4")]
		[Address(RVA = "0xA0A895", Offset = "0xA0A895", VA = "0xA0A895")]
		set
		{
		}
	}

	[Token(Token = "0x17000204")]
	public bool EIFNGDNBCBN
	{
		[Token(Token = "0x6001AE9")]
		[Address(RVA = "0xA0BC0A", Offset = "0xA0BC0A", VA = "0xA0BC0A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A80")]
		[Address(RVA = "0xA05251", Offset = "0xA05251", VA = "0xA05251")]
		set
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000205")]
	public bool HAAHMHGKJNA
	{
		[Token(Token = "0x6001ACC")]
		[Address(RVA = "0xA0AA3B", Offset = "0xA0AA3B", VA = "0xA0AA3B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AEC")]
		[Address(RVA = "0xA0BCD2", Offset = "0xA0BCD2", VA = "0xA0BCD2")]
		set
		{
			int num = 0;
			bool flag = default;
			CanvasGroup canvasGroup = default;
			if (flag && (object)canvasGroup != null)
			{
			}
		}
	}

	[Token(Token = "0x17000206")]
	public bool HMIDNBLEJCI
	{
		[Token(Token = "0x6001A92")]
		[Address(RVA = "0xA07E6F", Offset = "0xA07E6F", VA = "0xA07E6F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001AAF")]
		[Address(RVA = "0xA0906F", Offset = "0xA0906F", VA = "0xA0906F")]
		set
		{
			int num = 0;
			bool flag = default;
			CanvasGroup canvasGroup = default;
			if (flag && (object)canvasGroup != null)
			{
			}
		}
	}

	[Token(Token = "0x17000207")]
	public CanvasGroup GGHPDICDDLH
	{
		[Token(Token = "0x6001AC2")]
		[Address(RVA = "0xA0A241", Offset = "0xA0A241", VA = "0xA0A241")]
		get
		{
			//IL_0012: Expected Obj, but got I4
			//IL_0014: Expected VT, but got Obj
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					int num2 = 0;
					if (flag2)
					{
						break;
					}
				}
			}
			_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)0);
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000208")]
	public CanvasGroup GAGIGGNJFOA
	{
		[Token(Token = "0x6001AE2")]
		[Address(RVA = "0xA09155", Offset = "0xA09155", VA = "0xA09155")]
		get
		{
			//IL_0012: Expected Obj, but got I4
			//IL_0014: Expected VT, but got Obj
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					int num2 = 0;
					if (flag2)
					{
						break;
					}
				}
			}
			_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)0);
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000209")]
	public float OIBANHBLLBM
	{
		[Token(Token = "0x6001AE5")]
		[Address(RVA = "0xA0BBD8", Offset = "0xA0BBD8", VA = "0xA0BBD8", Slot = "98")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700020A")]
	public float KBNMBCAFGDO
	{
		[Token(Token = "0x6001AF9")]
		[Address(RVA = "0xA0C9BE", Offset = "0xA0C9BE", VA = "0xA0C9BE", Slot = "99")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700020B")]
	public float EEKLFALBKOG
	{
		[Token(Token = "0x6001A86")]
		[Address(RVA = "0xA05767", Offset = "0xA05767", VA = "0xA05767", Slot = "100")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700020C")]
	public float KPMCBLPJCAG
	{
		[Token(Token = "0x6001AA3")]
		[Address(RVA = "0xA08F19", Offset = "0xA08F19", VA = "0xA08F19", Slot = "101")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700020D")]
	public float IBGMCGPECGG
	{
		[Token(Token = "0x6001AFB")]
		[Address(RVA = "0xA0CAE3", Offset = "0xA0CAE3", VA = "0xA0CAE3", Slot = "102")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700020E")]
	public float KEJHBKBIAND
	{
		[Token(Token = "0x6001A85")]
		[Address(RVA = "0xA05762", Offset = "0xA05762", VA = "0xA05762", Slot = "103")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700020F")]
	public int IPFDMLHBOBE
	{
		[Token(Token = "0x6001A9D")]
		[Address(RVA = "0xA08184", Offset = "0xA08184", VA = "0xA08184", Slot = "104")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x6001A82")]
	[Address(RVA = "0xA054EB", Offset = "0xA054EB", VA = "0xA054EB")]
	private void IGPDMOMJJFP()
	{
		int num = 0;
	}

	[Token(Token = "0x6001A83")]
	[Address(RVA = "0xA05577", Offset = "0xA05577", VA = "0xA05577")]
	private void MFAHBAFOBGE()
	{
		int num = 0;
		int num2 = 0;
		num2++;
		bool flag = default;
		while (!flag)
		{
		}
		bool isPlaying = Application.isPlaying;
	}

	[Token(Token = "0x6001A89")]
	[Address(RVA = "0xA05792", Offset = "0xA05792", VA = "0xA05792", Slot = "10")]
	protected override void OnRectTransformDimensionsChange()
	{
	}

	[Token(Token = "0x6001A8A")]
	[Address(RVA = "0xA05E33", Offset = "0xA05E33", VA = "0xA05E33")]
	private void EAMLBENGLMA()
	{
		int num = 0;
		TweenManager.EndTween(num, (byte)num != 0);
		TweenManager.EndTween(num, (byte)num != 0);
		TweenManager.EndTween(num, (byte)num != 0);
		TweenManager.EndTween(num, (byte)num != 0);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		Slider slider = default;
		if ((object)slider == null)
		{
		}
		if (slider.wholeNumbers)
		{
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 == null)
			{
			}
			int num4 = 0;
		}
		int num5 = 0;
		int num6 = 0;
		int num8 = default;
		int num7 = num8;
		num7 = num8;
		int num9 = 0;
		Vector3 one = Vector3.one;
		int num10 = 0;
	}

	[Token(Token = "0x6001A8B")]
	[Address(RVA = "0xA0651E", Offset = "0xA0651E", VA = "0xA0651E")]
	[CompilerGenerated]
	private void PEOCKDDPLFB(float IKMFIFIMNBJ)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 != null)
		{
		}
	}

	[Token(Token = "0x6001A8C")]
	[Address(RVA = "0xA065E2", Offset = "0xA065E2", VA = "0xA065E2", Slot = "51")]
	protected override void Update()
	{
		//IL_0017: Expected F4, but got I4
		//IL_0037: Expected F4, but got I4
		//IL_0024: Expected F4, but got I4
		//IL_0061: Expected F4, but got I4
		//IL_006e: Expected F4, but got I4
		int num = 0;
		int num2 = 0;
		if (Input.GetKeyDown(KeyCode.None))
		{
			int num3 = 0;
			string text = DGBPEOJHFEI.GDEONMEONPC(0f);
			Slider slider = default;
			if ((object)slider == null)
			{
			}
			string text2 = DGBPEOJHFEI.GDEONMEONPC(0f);
			int num4 = 0;
		}
		Slider slider2 = default;
		if ((object)slider2 == null)
		{
		}
		int num5 = 0;
		string text3 = DGBPEOJHFEI.GDEONMEONPC(0f);
		Slider slider3 = default;
		if ((object)slider3 == null)
		{
		}
		int num6 = 0;
		Slider slider4 = default;
		if ((object)slider4 == null)
		{
		}
		if ((object)slider4 == null)
		{
		}
		int num7 = 0;
		bool flag = default;
		if (flag)
		{
			Slider slider5 = default;
			if ((object)slider5 == null)
			{
			}
			int num8 = 0;
			string text4 = DGBPEOJHFEI.GDEONMEONPC(0f);
			Slider slider6 = default;
			if ((object)slider6 == null)
			{
			}
			string text5 = DGBPEOJHFEI.GDEONMEONPC(0f);
			int num9 = 0;
		}
		Slider slider7 = default;
		if ((object)slider7 == null)
		{
		}
		int num10 = 0;
		if (TweenManager.TweenIsActive(0))
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num11 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			if ((object)rectTransform2 == null)
			{
			}
			int num12 = 0;
		}
		int num13 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Slider slider8 = default;
			if ((object)slider8 == null)
			{
			}
			if ((object)slider8 == null)
			{
			}
			InputField inputField = default;
			if ((object)inputField != null)
			{
			}
		}
		Slider slider9 = default;
		if ((object)slider9 == null)
		{
		}
		bool flag3 = default;
		Slider slider10 = default;
		if (flag3)
		{
			int num14 = default;
			if ((nint)slider9 != num14)
			{
			}
			int num15 = 0;
			num15++;
			if ((object)slider9 == null)
			{
			}
			if ((object)slider10 == null)
			{
			}
			if ((object)slider10 == null)
			{
			}
			int num16 = 0;
			if ((object)slider10 == null)
			{
			}
			if ((object)slider10 != null)
			{
			}
		}
		int num17 = 0;
		bool flag4 = default;
		if (flag4 && (object)slider10 != null)
		{
		}
	}

	[Token(Token = "0x6001A8D")]
	[Address(RVA = "0xA073CF", Offset = "0xA073CF", VA = "0xA073CF", Slot = "95")]
	public void SetLayoutVertical()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A8E")]
	[Address(RVA = "0xA06FCB", Offset = "0xA06FCB", VA = "0xA06FCB")]
	private int BIFEDAOFHHD()
	{
		Slider slider = default;
		if ((object)slider == null)
		{
		}
		Slider slider2 = default;
		if ((object)slider2 == null)
		{
		}
		int num = 0;
		return Mathf.RoundToInt(0f);
	}

	[Token(Token = "0x6001A90")]
	[Address(RVA = "0xA07DD7", Offset = "0xA07DD7", VA = "0xA07DD7")]
	[CompilerGenerated]
	private Color GMHGKMKBAOJ()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6001A94")]
	[Address(RVA = "0xA07E7B", Offset = "0xA07E7B", VA = "0xA07E7B")]
	public void FODMPJMJOFN(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A95")]
	[Address(RVA = "0xA07E8B", Offset = "0xA07E8B", VA = "0xA07E8B")]
	[DebuggerHidden]
	private IEnumerator ABCCOFNKBLP()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001A96")]
	[Address(RVA = "0xA07902", Offset = "0xA07902", VA = "0xA07902", Slot = "96")]
	public void CalculateLayoutInputHorizontal()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A97")]
	[Address(RVA = "0xA07F24", Offset = "0xA07F24", VA = "0xA07F24", Slot = "92")]
	public void OnSelect(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6001A98")]
	[Address(RVA = "0xA07F4E", Offset = "0xA07F4E", VA = "0xA07F4E", Slot = "12")]
	protected override void OnTransformParentChanged()
	{
	}

	[Token(Token = "0x6001A9A")]
	[Address(RVA = "0xA07F8D", Offset = "0xA07F8D", VA = "0xA07F8D")]
	private Graphic NALADHPNFEB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A9C")]
	[Address(RVA = "0xA08171", Offset = "0xA08171", VA = "0xA08171", Slot = "105")]
	public float GELMDNNIHAJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AA0")]
	[Address(RVA = "0xA08193", Offset = "0xA08193", VA = "0xA08193")]
	private void POLIODAHKNF(bool CPKBLIAJLOE, bool OHOMONHBJKH)
	{
		int num = 0;
		Slider slider = default;
		if ((object)slider != null)
		{
		}
	}

	[Token(Token = "0x6001AA1")]
	[Address(RVA = "0xA08E26", Offset = "0xA08E26", VA = "0xA08E26")]
	public MaterialSlider()
	{
	}

	[Token(Token = "0x6001AA4")]
	[Address(RVA = "0xA08F1E", Offset = "0xA08F1E", VA = "0xA08F1E")]
	[CompilerGenerated]
	private void AFLHGEOOLOO(Vector3 GOBMDJEMFHG)
	{
	}

	[Token(Token = "0x6001AA5")]
	[Address(RVA = "0xA08F84", Offset = "0xA08F84", VA = "0xA08F84", Slot = "106")]
	public void BKGNEPJKHOK(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6001AA8")]
	[Address(RVA = "0xA08FC9", Offset = "0xA08FC9", VA = "0xA08FC9")]
	[CompilerGenerated]
	private void AGDHCCJCNBD(Vector2 EDCCEMLLEGH)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001AAB")]
	[Address(RVA = "0xA09048", Offset = "0xA09048", VA = "0xA09048")]
	public float FIKKGAJLLOL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AB2")]
	[Address(RVA = "0xA0934E", Offset = "0xA0934E", VA = "0xA0934E")]
	[CompilerGenerated]
	private void NCCEGMOBJFK(float IKMFIFIMNBJ)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 != null)
		{
		}
	}

	[Token(Token = "0x6001AB3")]
	[Address(RVA = "0xA09412", Offset = "0xA09412", VA = "0xA09412", Slot = "93")]
	public void OnDeselect(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6001AB6")]
	[Address(RVA = "0xA0998B", Offset = "0xA0998B", VA = "0xA0998B")]
	[CompilerGenerated]
	private void PBNLIOACNEB(Vector2 EDCCEMLLEGH)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001AB9")]
	[Address(RVA = "0xA09A04", Offset = "0xA09A04", VA = "0xA09A04")]
	public MaterialInputField ECMGOMJFGHN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001ABB")]
	[Address(RVA = "0xA09A0C", Offset = "0xA09A0C", VA = "0xA09A0C", Slot = "7")]
	protected override void OnDisable()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6001ABC")]
	[Address(RVA = "0xA09B1E", Offset = "0xA09B1E", VA = "0xA09B1E", Slot = "107")]
	public void JLLIOOKLNOB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001ABD")]
	[Address(RVA = "0xA09F9D", Offset = "0xA09F9D", VA = "0xA09F9D")]
	[CompilerGenerated]
	private void JHGLFPNIFKD(float IKMFIFIMNBJ)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 != null)
		{
		}
	}

	[Token(Token = "0x6001ABE")]
	[Address(RVA = "0xA0A061", Offset = "0xA0A061", VA = "0xA0A061")]
	[CompilerGenerated]
	private void FKIHKMMNCED(Color GIPDFNNJJJA)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001ABF")]
	[Address(RVA = "0xA0A0D4", Offset = "0xA0A0D4", VA = "0xA0A0D4")]
	public CanvasGroup NBEGPMKAOLH()
	{
		//IL_0012: Expected Obj, but got I4
		//IL_0014: Expected VT, but got Obj
		bool flag = default;
		bool flag2 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				int num2 = 0;
				if (flag2)
				{
					break;
				}
			}
		}
		_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)0);
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001AC0")]
	[Address(RVA = "0xA0A1CE", Offset = "0xA0A1CE", VA = "0xA0A1CE")]
	[CompilerGenerated]
	private void CBLIKILJIDK(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x6001AC3")]
	[Address(RVA = "0xA0A33B", Offset = "0xA0A33B", VA = "0xA0A33B")]
	public void RefreshSeekBar()
	{
		Slider slider = default;
		if ((object)slider == null)
		{
		}
		bool flag = default;
		if (flag)
		{
			int num = 0;
			if (Application.isPlaying)
			{
				RectTransform rectTransform = default;
				if ((object)rectTransform == null)
				{
				}
				if ((object)rectTransform == null)
				{
				}
				RectTransform rectTransform2 = default;
				if ((object)rectTransform2 == null)
				{
				}
				int num2 = 0;
				RectTransform rectTransform3 = default;
				if ((object)rectTransform3 == null)
				{
				}
				if ((object)rectTransform3 == null)
				{
				}
				RectTransform rectTransform4 = default;
				if ((object)rectTransform4 == null)
				{
				}
				int num3 = 0;
			}
		}
		RectTransform rectTransform5 = default;
		if ((object)rectTransform5 == null)
		{
		}
		if ((object)rectTransform5 == null)
		{
		}
		RectTransform rectTransform6 = default;
		if ((object)rectTransform6 == null)
		{
		}
		RectTransform rectTransform7 = default;
		if ((object)rectTransform7 == null)
		{
		}
		RectTransform rectTransform8 = default;
		if ((object)rectTransform8 == null)
		{
		}
		if ((object)rectTransform8 == null)
		{
		}
		RectTransform rectTransform9 = default;
		if ((object)rectTransform9 == null)
		{
		}
		RectTransform rectTransform10 = default;
		if ((object)rectTransform10 == null)
		{
		}
		if ((object)LJCHELOIIFO == null)
		{
		}
		int num4 = 0;
		RectTransform rectTransform11 = default;
		if ((object)rectTransform11 != null)
		{
		}
	}

	[Token(Token = "0x6001ACA")]
	[Address(RVA = "0xA0A904", Offset = "0xA0A904", VA = "0xA0A904")]
	public void OnInputChange(string PIABGLFGICC)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Slider slider = default;
			if ((object)slider == null)
			{
			}
			Slider slider2 = default;
			if ((object)slider2 == null)
			{
			}
			Slider slider3 = default;
			if ((object)slider3 != null)
			{
			}
		}
	}

	[Token(Token = "0x6001ACD")]
	[Address(RVA = "0xA0AA47", Offset = "0xA0AA47", VA = "0xA0AA47", Slot = "38")]
	protected override void CBEJPPKIOCG()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001ACE")]
	[Address(RVA = "0xA0AA68", Offset = "0xA0AA68", VA = "0xA0AA68")]
	public bool PCLJDGFOGNI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001ACF")]
	[Address(RVA = "0xA0AA74", Offset = "0xA0AA74", VA = "0xA0AA74")]
	public void OnBeforeValidate()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6001AD1")]
	[Address(RVA = "0xA08241", Offset = "0xA08241", VA = "0xA08241")]
	public void OnSliderValueChanged(float PIABGLFGICC)
	{
		int num = 0;
		TweenManager.EndTween(0);
		TweenManager.EndTween(0);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform == null)
		{
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		if ((object)rectTransform4 == null)
		{
		}
		RectTransform rectTransform5 = default;
		if ((object)rectTransform5 == null)
		{
		}
		RectTransform rectTransform6 = default;
		if ((object)rectTransform6 == null)
		{
		}
		RectTransform rectTransform7 = default;
		if ((object)rectTransform7 == null)
		{
		}
		int num2 = 0;
		RectTransform rectTransform8 = default;
		if ((object)rectTransform8 == null)
		{
		}
		int num3 = 0;
		RectTransform rectTransform9 = default;
		if ((object)rectTransform9 == null)
		{
		}
		if ((object)rectTransform7 == null)
		{
		}
		int num4 = 0;
		Slider slider = default;
		if ((object)slider == null)
		{
		}
		int num5 = 0;
		Slider slider2 = default;
		if ((object)slider2 == null)
		{
		}
		if ((object)slider2 == null)
		{
			Slider slider3 = default;
			if ((object)slider3 == null)
			{
			}
			if ((object)slider3 == null)
			{
				if ((object)slider3 == null)
				{
				}
				int num6 = 0;
				Color black = Color.black;
				if ((object)rectTransform7 == null)
				{
				}
				Color white = Color.white;
			}
		}
		Slider slider4 = default;
		if ((object)slider4 == null)
		{
		}
		if ((object)slider4 == null)
		{
			int num7 = 0;
			Color white2 = Color.white;
			if ((object)rectTransform7 == null)
			{
			}
			Color black2 = Color.black;
		}
		Slider slider5 = default;
		if ((object)slider5 == null)
		{
		}
		int num8 = 0;
		if ((object)rectTransform7 == null)
		{
		}
		int num9 = 0;
		bool flag = default;
		if (flag)
		{
			Slider slider6 = default;
			if ((object)slider6 == null)
			{
			}
			int num10 = 0;
			bool flag2 = default;
			if (flag2)
			{
			}
			int num11 = 0;
		}
		int num12 = 0;
		bool flag3 = default;
		if (flag3)
		{
			string text = default;
			if (text == null)
			{
			}
			Slider slider7 = default;
			if ((object)slider7 == null)
			{
			}
			int num13 = 0;
			InputField inputField = default;
			if ((object)inputField != null)
			{
			}
		}
		int num14 = 0;
		bool flag4 = default;
		if (flag4)
		{
			int num15 = 0;
			bool flag5 = default;
			if (flag5)
			{
			}
			Slider slider8 = default;
			if ((object)slider8 == null)
			{
			}
			Slider slider9 = default;
			if ((object)slider9 == null)
			{
			}
			if ((object)slider9 == null)
			{
			}
			Slider slider10 = default;
			if ((object)slider10 == null)
			{
			}
			Slider slider11 = default;
			if ((object)slider11 == null)
			{
			}
			int num16 = 0;
			Slider slider12 = default;
			if ((object)slider12 == null)
			{
			}
			Slider slider13 = default;
			if ((object)slider13 != null)
			{
			}
		}
	}

	[Token(Token = "0x6001AD3")]
	[Address(RVA = "0xA0AE6B", Offset = "0xA0AE6B", VA = "0xA0AE6B", Slot = "6")]
	protected override void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AD4")]
	[Address(RVA = "0xA0B0C9", Offset = "0xA0B0C9", VA = "0xA0B0C9")]
	[CompilerGenerated]
	private void PAKGNJOCPEK(Vector2 EDCCEMLLEGH)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001AD5")]
	[Address(RVA = "0xA070C0", Offset = "0xA070C0", VA = "0xA070C0")]
	private void JEBCLIHBKDF()
	{
		int num = 0;
		int num2 = 0;
		int num3 = num3 + 1;
		int num4 = 0;
		num4++;
		if (num3 == 0)
		{
		}
		Graphic graphic = default;
		if ((object)graphic != null && !graphic.m_RaycastTarget)
		{
			int num5 = 0;
		}
		int num6 = 0;
		if ((object)graphic == null)
		{
		}
		if ((nint)graphic.m_Material <= num4)
		{
			int num7 = 0;
		}
		if ((object)graphic == null)
		{
		}
		int num8 = 0;
		Slider slider = default;
		if ((object)slider == null)
		{
		}
		if ((object)slider == null)
		{
		}
		int num9 = 0;
		if ((object)slider == null)
		{
		}
		if ((object)slider != null)
		{
		}
	}

	[Token(Token = "0x6001AD6")]
	[Address(RVA = "0xA0943C", Offset = "0xA0943C", VA = "0xA0943C")]
	private void JJKLPJMHBPN()
	{
		int num = 0;
		TweenManager.EndTween(0);
		TweenManager.EndTween(0);
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler == null)
		{
		}
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		int num3 = 0;
		bool flag = default;
		if (!flag)
		{
			int num4 = 0;
		}
		int num5 = 0;
		Vector3 zero = Vector3.zero;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		int num6 = 0;
		int num7 = 0;
	}

	[Token(Token = "0x6001ADC")]
	[Address(RVA = "0xA0B43B", Offset = "0xA0B43B", VA = "0xA0B43B")]
	public void OnInputEnd()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Slider slider = default;
			if ((object)slider == null)
			{
			}
			if ((object)slider == null)
			{
			}
			Slider slider2 = default;
			if ((object)slider2 == null)
			{
			}
			int num2 = 0;
			InputField inputField = default;
			if ((object)inputField != null)
			{
			}
		}
	}

	[Token(Token = "0x6001ADD")]
	[Address(RVA = "0xA0B59A", Offset = "0xA0B59A", VA = "0xA0B59A")]
	private void DAGMJDIHDNL(Vector2 EDCCEMLLEGH)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform != null)
		{
		}
	}

	[Token(Token = "0x6001ADE")]
	[Address(RVA = "0xA0B5FF", Offset = "0xA0B5FF", VA = "0xA0B5FF")]
	private Graphic CJDNIJJHGKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001ADF")]
	[Address(RVA = "0xA0B7D4", Offset = "0xA0B7D4", VA = "0xA0B7D4")]
	private void NKHPEMKEGBN(bool CPKBLIAJLOE, bool OHOMONHBJKH)
	{
		int num = 0;
		Slider slider = default;
		if ((object)slider != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001AE4")]
	[Address(RVA = "0xA0BBC5", Offset = "0xA0BBC5", VA = "0xA0BBC5", Slot = "108")]
	public float DOLEKCHLCHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AE6")]
	[Address(RVA = "0xA057C5", Offset = "0xA057C5", VA = "0xA057C5", Slot = "94")]
	public void SetLayoutHorizontal()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AE7")]
	[Address(RVA = "0xA0BBDD", Offset = "0xA0BBDD", VA = "0xA0BBDD", Slot = "37")]
	protected override void OAJAFMGNAKL()
	{
	}

	[Token(Token = "0x6001AEA")]
	[Address(RVA = "0xA0BC16", Offset = "0xA0BC16", VA = "0xA0BC16")]
	[CompilerGenerated]
	private Color JAOABCONHFO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AEB")]
	[Address(RVA = "0xA0BC5F", Offset = "0xA0BC5F", VA = "0xA0BC5F")]
	private void GHKFPMDKIGH(Color GIPDFNNJJJA)
	{
	}

	[Token(Token = "0x6001AEE")]
	[Address(RVA = "0xA0BDC7", Offset = "0xA0BDC7", VA = "0xA0BDC7", Slot = "97")]
	public void CalculateLayoutInputVertical()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AF0")]
	[Address(RVA = "0xA0C25A", Offset = "0xA0C25A", VA = "0xA0C25A", Slot = "109")]
	protected virtual void NCGLLKJLJGP()
	{
	}

	[Token(Token = "0x6001AF1")]
	[Address(RVA = "0xA0C27B", Offset = "0xA0C27B", VA = "0xA0C27B", Slot = "5")]
	protected override void OnEnable()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			if (materialUIScaler.m_OnCanvasAreaChanged != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6001AF3")]
	[Address(RVA = "0xA0C47B", Offset = "0xA0C47B", VA = "0xA0C47B")]
	public bool KEEADHGOJDA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001AF4")]
	[Address(RVA = "0xA0C487", Offset = "0xA0C487", VA = "0xA0C487")]
	public void UpdateColors()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
		}
		int num3 = 0;
		num3++;
		int num4 = 0;
		int num5 = 0;
		bool flag3 = default;
		while (flag3)
		{
		}
		Slider slider = default;
		if ((object)slider == null)
		{
		}
		if ((object)slider == null)
		{
		}
		int num6 = 0;
		if ((object)slider == null)
		{
		}
		if ((object)slider == null)
		{
		}
		int num7 = 0;
		bool flag4 = default;
		CanvasGroup canvasGroup = default;
		if (!flag4 || (object)canvasGroup == null)
		{
		}
		int num8 = 0;
		bool flag5 = default;
		CanvasGroup canvasGroup2 = default;
		if (flag5 && (object)canvasGroup2 != null)
		{
		}
	}

	[Token(Token = "0x6001AF5")]
	[Address(RVA = "0xA0C94C", Offset = "0xA0C94C", VA = "0xA0C94C")]
	[CompilerGenerated]
	private void CKIGICDIEBE(Vector3 GOBMDJEMFHG)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001AF6")]
	[Address(RVA = "0xA0C9B2", Offset = "0xA0C9B2", VA = "0xA0C9B2")]
	public void FMEIEPKPGDI(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001AF7")]
	[Address(RVA = "0xA0B034", Offset = "0xA0B034", VA = "0xA0B034")]
	private void GCEGHKABBED()
	{
		int num = 0;
	}

	[Token(Token = "0x6001AFC")]
	[Address(RVA = "0xA0CAEE", Offset = "0xA0CAEE", VA = "0xA0CAEE")]
	[CompilerGenerated]
	private void IIIPNJJAJPP(float IKMFIFIMNBJ)
	{
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num = 0;
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 != null)
		{
		}
	}
}
