using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000A3")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
public class MaterialButton : WidgetController, ILayoutGroup, ILayoutElement, ILayoutSelfController, ILayoutController
{
	[Token(Token = "0x40003CB")]
	private const string KHPODBDHCOD = "Assets/MaterialUI/Prefabs/Components/Buttons/Floating Action Button.prefab";

	[Token(Token = "0x40003CC")]
	private const string NNOGFJLIGBJ = "Assets/MaterialUI/Prefabs/Components/Buttons/Button.prefab";

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003CD")]
	[SerializeField]
	private RectTransform m_RectTransform;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003CE")]
	[SerializeField]
	private RectTransform m_ContentRectTransform;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003CF")]
	[SerializeField]
	private Button m_ButtonObject;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40003D0")]
	[SerializeField]
	private Graphic m_BackgroundImage;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003D1")]
	[SerializeField]
	private Text m_Text;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40003D2")]
	[SerializeField]
	private Graphic m_Icon;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003D3")]
	[SerializeField]
	private MaterialRipple m_MaterialRipple;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40003D4")]
	[SerializeField]
	private MaterialShadow m_MaterialShadow;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003D5")]
	[SerializeField]
	private CanvasGroup m_CanvasGroup;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40003D6")]
	[SerializeField]
	private CanvasGroup m_ShadowsCanvasGroup;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003D7")]
	[SerializeField]
	private bool m_Interactable;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40003D8")]
	[SerializeField]
	private Vector2 m_ContentPadding;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40003D9")]
	[SerializeField]
	private Vector2 m_ContentSize;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40003DA")]
	[SerializeField]
	private Vector2 m_Size;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40003DB")]
	[SerializeField]
	private bool m_FitWidthToContent;

	[FieldOffset(Offset = "0x55")]
	[Token(Token = "0x40003DC")]
	[SerializeField]
	private bool m_FitHeightToContent;

	[FieldOffset(Offset = "0x56")]
	[Token(Token = "0x40003DD")]
	[SerializeField]
	private bool m_IsCircularButton;

	[FieldOffset(Offset = "0x57")]
	[Token(Token = "0x40003DE")]
	[SerializeField]
	private bool m_IsRaisedButton;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40003DF")]
	[SerializeField]
	private bool m_ResetRippleOnDisable;

	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x40003E0")]
	private DrivenRectTransformTracker HBNFCKLKFBP;

	[Token(Token = "0x170000FB")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x6000EFD")]
		[Address(RVA = "0xC6336C", Offset = "0xC6336C", VA = "0xC6336C")]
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

	[Token(Token = "0x170000FC")]
	public RectTransform LMKBHOKODCP
	{
		[Token(Token = "0x6000ED0")]
		[Address(RVA = "0xC638AC", Offset = "0xC638AC", VA = "0xC638AC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0xC62E1C", Offset = "0xC62E1C", VA = "0xC62E1C")]
		set
		{
		}
	}

	[Token(Token = "0x170000FD")]
	public Button DLOLFJPCHGL
	{
		[Token(Token = "0x6000ECB")]
		[Address(RVA = "0xC634B3", Offset = "0xC634B3", VA = "0xC634B3")]
		get
		{
			//IL_000c: Expected Obj, but got I4
			//IL_000d: Expected VT, but got Obj
			int num;
			bool flag = default;
			do
			{
				num = 0;
			}
			while (!flag);
			_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num);
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x170000FE")]
	public Graphic IHKMIJMPAAF
	{
		[Token(Token = "0x6000EE6")]
		[Address(RVA = "0xC6062A", Offset = "0xC6062A", VA = "0xC6062A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000ECA")]
		[Address(RVA = "0xC634A7", Offset = "0xC634A7", VA = "0xC634A7")]
		set
		{
		}
	}

	[Token(Token = "0x170000FF")]
	public Text ELDBMMDGMEL
	{
		[Token(Token = "0x6000EE7")]
		[Address(RVA = "0xC6061A", Offset = "0xC6061A", VA = "0xC6061A")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F10")]
		[Address(RVA = "0xC6491A", Offset = "0xC6491A", VA = "0xC6491A")]
		set
		{
		}
	}

	[Token(Token = "0x17000100")]
	public Graphic PIKBDGLEEEJ
	{
		[Token(Token = "0x6000F2D")]
		[Address(RVA = "0xC60622", Offset = "0xC60622", VA = "0xC60622")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000EDC")]
		[Address(RVA = "0xC63AE7", Offset = "0xC63AE7", VA = "0xC63AE7")]
		set
		{
		}
	}

	[Token(Token = "0x17000101")]
	public MaterialRipple AKFEIMLOGAI
	{
		[Token(Token = "0x6000F01")]
		[Address(RVA = "0xC64503", Offset = "0xC64503", VA = "0xC64503")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000102")]
	public MaterialShadow NKGEAGFCOGN
	{
		[Token(Token = "0x6000EC0")]
		[Address(RVA = "0xC630BD", Offset = "0xC630BD", VA = "0xC630BD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000103")]
	public CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x6000F31")]
		[Address(RVA = "0xC63EAA", Offset = "0xC63EAA", VA = "0xC63EAA")]
		get
		{
			//IL_000c: Expected Obj, but got I4
			//IL_000d: Expected VT, but got Obj
			int num;
			bool flag = default;
			do
			{
				num = 0;
			}
			while (!flag);
			_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num);
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x17000104")]
	public CanvasGroup KHCAKPLLBOH
	{
		[Token(Token = "0x6000F2C")]
		[Address(RVA = "0xC63F4F", Offset = "0xC63F4F", VA = "0xC63F4F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F12")]
		[Address(RVA = "0xC6494E", Offset = "0xC6494E", VA = "0xC6494E")]
		set
		{
		}
	}

	[Token(Token = "0x17000105")]
	public bool EIFNGDNBCBN
	{
		[Token(Token = "0x6000F14")]
		[Address(RVA = "0xC6496E", Offset = "0xC6496E", VA = "0xC6496E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F04")]
		[Address(RVA = "0xC645A7", Offset = "0xC645A7", VA = "0xC645A7")]
		set
		{
			CanvasGroup canvasGroup = default;
			if ((object)canvasGroup == null)
			{
			}
			CanvasGroup canvasGroup2 = default;
			if ((object)canvasGroup2 == null)
			{
			}
			int num = 0;
			bool flag = default;
			if (flag)
			{
				int num2 = 0;
				if ((object)canvasGroup2 != null)
				{
				}
			}
		}
	}

	[Token(Token = "0x17000106")]
	public Vector2 FIMOCKKBCNB
	{
		[Token(Token = "0x6000EB8")]
		[Address(RVA = "0xC62F68", Offset = "0xC62F68", VA = "0xC62F68")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0xC64B8C", Offset = "0xC64B8C", VA = "0xC64B8C")]
		set
		{
		}
	}

	[Token(Token = "0x17000107")]
	public Vector2 CLGFGCHFNOG
	{
		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0xC64E85", Offset = "0xC64E85", VA = "0xC64E85")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000108")]
	public Vector2 OCBBDNGGJPP
	{
		[Token(Token = "0x6000EFB")]
		[Address(RVA = "0xC643F4", Offset = "0xC643F4", VA = "0xC643F4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000109")]
	public bool IMLCCAGNAEB
	{
		[Token(Token = "0x6000F16")]
		[Address(RVA = "0xC649A3", Offset = "0xC649A3", VA = "0xC649A3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F32")]
		[Address(RVA = "0xC65273", Offset = "0xC65273", VA = "0xC65273")]
		set
		{
		}
	}

	[Token(Token = "0x1700010A")]
	public bool PLJOFAHLJOE
	{
		[Token(Token = "0x6000F05")]
		[Address(RVA = "0xC64723", Offset = "0xC64723", VA = "0xC64723")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F23")]
		[Address(RVA = "0xC650C7", Offset = "0xC650C7", VA = "0xC650C7")]
		set
		{
		}
	}

	[Token(Token = "0x1700010B")]
	public bool HMBPFBBNGAJ
	{
		[Token(Token = "0x6000F2B")]
		[Address(RVA = "0xC651D9", Offset = "0xC651D9", VA = "0xC651D9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000EEC")]
		[Address(RVA = "0xC6406A", Offset = "0xC6406A", VA = "0xC6406A")]
		set
		{
		}
	}

	[Token(Token = "0x1700010C")]
	public bool LLPDNMIPNBI
	{
		[Token(Token = "0x6000EB9")]
		[Address(RVA = "0xC62F7C", Offset = "0xC62F7C", VA = "0xC62F7C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000EF4")]
		[Address(RVA = "0xC64269", Offset = "0xC64269", VA = "0xC64269")]
		set
		{
		}
	}

	[Token(Token = "0x1700010D")]
	public bool KKBFDGHKNLO
	{
		[Token(Token = "0x6000F1F")]
		[Address(RVA = "0xC64E99", Offset = "0xC64E99", VA = "0xC64E99")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F02")]
		[Address(RVA = "0xC64592", Offset = "0xC64592", VA = "0xC64592")]
		set
		{
		}
	}

	[Token(Token = "0x1700010E")]
	public string CEAJHCFFACK
	{
		[Token(Token = "0x6000EB5")]
		[Address(RVA = "0xC62EBB", Offset = "0xC62EBB", VA = "0xC62EBB")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000F2E")]
		[Address(RVA = "0xC651E2", Offset = "0xC651E2", VA = "0xC651E2")]
		set
		{
		}
	}

	[Token(Token = "0x1700010F")]
	public Color EAEJNIGKCGN
	{
		[Token(Token = "0x6000EB2")]
		[Address(RVA = "0xC62DCE", Offset = "0xC62DCE", VA = "0xC62DCE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000EC1")]
		[Address(RVA = "0xC6314C", Offset = "0xC6314C", VA = "0xC6314C")]
		set
		{
		}
	}

	[Token(Token = "0x17000110")]
	public VectorImageData KIBKLGCKBEI
	{
		[Token(Token = "0x6000F24")]
		[Address(RVA = "0xC65104", Offset = "0xC65104", VA = "0xC65104")]
		get
		{
			//IL_0006: Expected Obj, but got I4
			return ((Graphic)0).NGFCLEKAKJC();
		}
		[Token(Token = "0x6000ED1")]
		[Address(RVA = "0xC638B4", Offset = "0xC638B4", VA = "0xC638B4")]
		set
		{
			//IL_0009: Expected Obj, but got I4
			//IL_0009: Expected Obj, but got I4
			int num = 0;
			((Graphic)num).ALBFOEDFEHA((VectorImageData)num);
		}
	}

	[Token(Token = "0x17000111")]
	public Sprite CLGKJJPAIPI
	{
		[Token(Token = "0x6000ED5")]
		[Address(RVA = "0xC639B7", Offset = "0xC639B7", VA = "0xC639B7")]
		get
		{
			//IL_0006: Expected Obj, but got I4
			return ((Graphic)0).IPMMOEGAJMG();
		}
		[Token(Token = "0x6000F33")]
		[Address(RVA = "0xC652B0", Offset = "0xC652B0", VA = "0xC652B0")]
		set
		{
			//IL_0009: Expected Obj, but got I4
			//IL_0009: Expected Obj, but got I4
			int num = 0;
			((Graphic)num).ALBFOEDFEHA((Sprite)num);
		}
	}

	[Token(Token = "0x17000112")]
	public Color EOKNKPEBCEN
	{
		[Token(Token = "0x6000ED3")]
		[Address(RVA = "0xC63929", Offset = "0xC63929", VA = "0xC63929")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000EFE")]
		[Address(RVA = "0xC64411", Offset = "0xC64411", VA = "0xC64411")]
		set
		{
		}
	}

	[Token(Token = "0x17000113")]
	public VectorImageData CJJLCOLLMPD
	{
		[Token(Token = "0x6000EF5")]
		[Address(RVA = "0xC64275", Offset = "0xC64275", VA = "0xC64275")]
		get
		{
			//IL_0006: Expected Obj, but got I4
			return ((Graphic)0).NGFCLEKAKJC();
		}
		[Token(Token = "0x6000F29")]
		[Address(RVA = "0xC651A1", Offset = "0xC651A1", VA = "0xC651A1")]
		set
		{
			//IL_0009: Expected Obj, but got I4
			//IL_0009: Expected Obj, but got I4
			int num = 0;
			((Graphic)num).ALBFOEDFEHA((VectorImageData)num);
		}
	}

	[Token(Token = "0x17000114")]
	public Sprite LFHAAMDHHLN
	{
		[Token(Token = "0x6000EC5")]
		[Address(RVA = "0xC631D4", Offset = "0xC631D4", VA = "0xC631D4")]
		get
		{
			//IL_0006: Expected Obj, but got I4
			return ((Graphic)0).IPMMOEGAJMG();
		}
		[Token(Token = "0x6000EDA")]
		[Address(RVA = "0xC63ABA", Offset = "0xC63ABA", VA = "0xC63ABA")]
		set
		{
			//IL_0009: Expected Obj, but got I4
			//IL_0009: Expected Obj, but got I4
			int num = 0;
			((Graphic)num).ALBFOEDFEHA((Sprite)num);
		}
	}

	[Token(Token = "0x17000115")]
	public Color GAKALLAJOPI
	{
		[Token(Token = "0x6000EBD")]
		[Address(RVA = "0xC6304B", Offset = "0xC6304B", VA = "0xC6304B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000EED")]
		[Address(RVA = "0xC64076", Offset = "0xC64076", VA = "0xC64076")]
		set
		{
		}
	}

	[Token(Token = "0x17000116")]
	public float OIBANHBLLBM
	{
		[Token(Token = "0x6000ED8")]
		[Address(RVA = "0xC63A36", Offset = "0xC63A36", VA = "0xC63A36", Slot = "96")]
		get
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x17000117")]
	public float KBNMBCAFGDO
	{
		[Token(Token = "0x6000EEF")]
		[Address(RVA = "0xC640E9", Offset = "0xC640E9", VA = "0xC640E9", Slot = "97")]
		get
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x17000118")]
	public float EEKLFALBKOG
	{
		[Token(Token = "0x6000EC3")]
		[Address(RVA = "0xC631C7", Offset = "0xC631C7", VA = "0xC631C7", Slot = "98")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000119")]
	public float KPMCBLPJCAG
	{
		[Token(Token = "0x6000EF7")]
		[Address(RVA = "0xC64345", Offset = "0xC64345", VA = "0xC64345", Slot = "99")]
		get
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x1700011A")]
	public float IBGMCGPECGG
	{
		[Token(Token = "0x6000F1C")]
		[Address(RVA = "0xC64E29", Offset = "0xC64E29", VA = "0xC64E29", Slot = "100")]
		get
		{
			bool flag = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x1700011B")]
	public float KEJHBKBIAND
	{
		[Token(Token = "0x6000EB3")]
		[Address(RVA = "0xC62E17", Offset = "0xC62E17", VA = "0xC62E17", Slot = "101")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700011C")]
	public int IPFDMLHBOBE
	{
		[Token(Token = "0x6000EE1")]
		[Address(RVA = "0xC63BA3", Offset = "0xC63BA3", VA = "0xC63BA3", Slot = "102")]
		get
		{
			int num = 0;
			return num + 1;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000EB1")]
	[Address(RVA = "0xC62DA3", Offset = "0xC62DA3", VA = "0xC62DA3")]
	public Sprite NGPBPHEBJNP()
	{
		//IL_0006: Expected Obj, but got I4
		return ((Graphic)0).IPMMOEGAJMG();
	}

	[Token(Token = "0x6000EB6")]
	[Address(RVA = "0xC62EFE", Offset = "0xC62EFE", VA = "0xC62EFE", Slot = "103")]
	protected virtual void FOOHOBNBCOP()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EB7")]
	[Address(RVA = "0xC62F1F", Offset = "0xC62F1F", VA = "0xC62F1F")]
	public Color FIOHJCHLLGB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000EBA")]
	[Address(RVA = "0xC61876", Offset = "0xC61876", VA = "0xC61876")]
	public void RefreshRippleMatchColor()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x6000EBB")]
	[Address(RVA = "0xC62F85", Offset = "0xC62F85", VA = "0xC62F85", Slot = "104")]
	protected virtual void IBJBOINBBMB()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EBC")]
	[Address(RVA = "0xC62FA6", Offset = "0xC62FA6", VA = "0xC62FA6")]
	public CanvasGroup OOMOJFFAJEM()
	{
		//IL_000c: Expected Obj, but got I4
		//IL_000d: Expected VT, but got Obj
		int num;
		bool flag = default;
		do
		{
			num = 0;
		}
		while (!flag);
		_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num);
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000EBE")]
	[Address(RVA = "0xC63094", Offset = "0xC63094", VA = "0xC63094", Slot = "5")]
	protected override void OnEnable()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EBF")]
	[Address(RVA = "0xC630B5", Offset = "0xC630B5", VA = "0xC630B5")]
	public Text KEICCPNNFMG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EC2")]
	[Address(RVA = "0xC631BF", Offset = "0xC631BF", VA = "0xC631BF")]
	public Text MOHMOILGONM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EC4")]
	[Address(RVA = "0xC631CC", Offset = "0xC631CC", VA = "0xC631CC")]
	public CanvasGroup GAFAMCFBDCO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EC6")]
	[Address(RVA = "0xC631FF", Offset = "0xC631FF", VA = "0xC631FF")]
	public Vector2 CEMPCPPOGLG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000EC7")]
	[Address(RVA = "0xC63213", Offset = "0xC63213", VA = "0xC63213", Slot = "92")]
	public void SetLayoutHorizontal()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			if ((object)rectTransform != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000EC8")]
	[Address(RVA = "0xC63468", Offset = "0xC63468", VA = "0xC63468")]
	public Vector2 FCJKODNDAIE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EC9")]
	[Address(RVA = "0xC6347C", Offset = "0xC6347C", VA = "0xC6347C")]
	public VectorImageData CIJEIIENHDF()
	{
		//IL_0006: Expected Obj, but got I4
		return ((Graphic)0).NGFCLEKAKJC();
	}

	[SpecialName]
	[Token(Token = "0x6000ECC")]
	[Address(RVA = "0xC63558", Offset = "0xC63558", VA = "0xC63558")]
	public void DJMPDNCNBGA(CanvasGroup PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000ECD")]
	[Address(RVA = "0xC63564", Offset = "0xC63564", VA = "0xC63564", Slot = "14")]
	protected override void OnCanvasGroupChanged()
	{
	}

	[Token(Token = "0x6000ECE")]
	[Address(RVA = "0xC63585", Offset = "0xC63585", VA = "0xC63585")]
	public void KCBBIOGKFFC(Color GIPDFNNJJJA, bool KDMPDHLDEGL = true)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (flag2)
			{
			}
			int num3 = 0;
			if (Application.isPlaying)
			{
				int num4 = 0;
			}
		}
	}

	[Token(Token = "0x6000ECF")]
	[Address(RVA = "0xC637F9", Offset = "0xC637F9", VA = "0xC637F9", Slot = "94")]
	public void CalculateLayoutInputHorizontal()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			float preferredWidth = LayoutUtility.GetPreferredWidth((RectTransform)num);
		}
	}

	[SpecialName]
	[Token(Token = "0x6000ED2")]
	[Address(RVA = "0xC638E0", Offset = "0xC638E0", VA = "0xC638E0")]
	public Color HHKCIEKAJGM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000ED4")]
	[Address(RVA = "0xC63972", Offset = "0xC63972", VA = "0xC63972")]
	public void LCFKLCAEOIN(string PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000ED6")]
	[Address(RVA = "0xC639E2", Offset = "0xC639E2", VA = "0xC639E2")]
	public void ClearTracker()
	{
	}

	[Token(Token = "0x6000ED7")]
	[Address(RVA = "0xC63A0C", Offset = "0xC63A0C", VA = "0xC63A0C")]
	public void JFKJBPFDLPJ()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000ED9")]
	[Address(RVA = "0xC63A71", Offset = "0xC63A71", VA = "0xC63A71")]
	public Color HHKANOOBEKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000EDB")]
	[Address(RVA = "0xC63AE6", Offset = "0xC63AE6", VA = "0xC63AE6")]
	public void KFAIGDDPEMD(bool HODALPNOMOI = false)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EDD")]
	[Address(RVA = "0xC63B0F", Offset = "0xC63B0F", VA = "0xC63B0F")]
	public void ILDCOLOCEMD(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EDE")]
	[Address(RVA = "0xC63B82", Offset = "0xC63B82", VA = "0xC63B82")]
	public bool ACDAKIHCGDB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EDF")]
	[Address(RVA = "0xC63B8B", Offset = "0xC63B8B", VA = "0xC63B8B")]
	public void FDEJJFNOIPM(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EE0")]
	[Address(RVA = "0xC63B97", Offset = "0xC63B97", VA = "0xC63B97")]
	public void CGEJMEHFJPB(CanvasGroup PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EE2")]
	[Address(RVA = "0xC63BA7", Offset = "0xC63BA7", VA = "0xC63BA7")]
	public void GFOFEJHBIPO(Text PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000EE3")]
	[Address(RVA = "0xC63BCF", Offset = "0xC63BCF", VA = "0xC63BCF", Slot = "93")]
	public void SetLayoutVertical()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			if ((object)rectTransform != null)
			{
			}
		}
	}

	[Token(Token = "0x6000EE4")]
	[Address(RVA = "0xC62E44", Offset = "0xC62E44", VA = "0xC62E44")]
	public void SetLayoutDirty()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6000EE5")]
	[Address(RVA = "0xC63D34", Offset = "0xC63D34", VA = "0xC63D34")]
	public void FHHGMBGMHMG(bool PIABGLFGICC)
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 == null)
		{
		}
		int num = 0;
		bool flag = default;
		if (flag && (object)canvasGroup2 != null)
		{
		}
	}

	[Token(Token = "0x6000EE8")]
	[Address(RVA = "0xC63F57", Offset = "0xC63F57", VA = "0xC63F57", Slot = "105")]
	public void DKGAFODDNAC()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			float preferredWidth = LayoutUtility.GetPreferredWidth((RectTransform)num);
		}
	}

	[SpecialName]
	[Token(Token = "0x6000EE9")]
	[Address(RVA = "0xC6400A", Offset = "0xC6400A", VA = "0xC6400A")]
	public void JMEOPEPGIDE(Sprite PIABGLFGICC)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_0009: Expected Obj, but got I4
		int num = 0;
		((Graphic)num).ALBFOEDFEHA((Sprite)num);
	}

	[SpecialName]
	[Token(Token = "0x6000EEA")]
	[Address(RVA = "0xC64036", Offset = "0xC64036", VA = "0xC64036")]
	public void OALOMMNOBKB(CanvasGroup PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000EEB")]
	[Address(RVA = "0xC64042", Offset = "0xC64042", VA = "0xC64042")]
	public void EIONPEEODJD(Text PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000EEE")]
	[Address(RVA = "0xC61941", Offset = "0xC61941", VA = "0xC61941")]
	public void NEMOHCOBOFE()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000EF0")]
	[Address(RVA = "0xC64124", Offset = "0xC64124", VA = "0xC64124")]
	public CanvasGroup OJFICOBBKDP()
	{
		//IL_000c: Expected Obj, but got I4
		//IL_000d: Expected VT, but got Obj
		int num;
		bool flag = default;
		do
		{
			num = 0;
		}
		while (!flag);
		_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num);
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6000EF1")]
	[Address(RVA = "0xC641C9", Offset = "0xC641C9", VA = "0xC641C9")]
	public MaterialShadow MJKLIFINDMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EF2")]
	[Address(RVA = "0xC64258", Offset = "0xC64258", VA = "0xC64258")]
	public bool EBDEGKIHDOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EF3")]
	[Address(RVA = "0xC64261", Offset = "0xC64261", VA = "0xC64261")]
	public CanvasGroup AHIBEPNAOBH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EF6")]
	[Address(RVA = "0xC642A0", Offset = "0xC642A0", VA = "0xC642A0")]
	public CanvasGroup CEOIHOLCKIL()
	{
		//IL_000c: Expected Obj, but got I4
		//IL_000d: Expected VT, but got Obj
		int num;
		bool flag = default;
		do
		{
			num = 0;
		}
		while (!flag);
		_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num);
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000EF8")]
	[Address(RVA = "0xC64380", Offset = "0xC64380", VA = "0xC64380")]
	[CompilerGenerated]
	private void JKNBJJMJJMO(Color PMDLOCIOJDF)
	{
	}

	[Token(Token = "0x6000EF9")]
	[Address(RVA = "0xC643F3", Offset = "0xC643F3", VA = "0xC643F3")]
	public void Convert(bool HODALPNOMOI = false)
	{
	}

	[Token(Token = "0x6000EFA")]
	[Address(RVA = "0xC61A42", Offset = "0xC61A42", VA = "0xC61A42")]
	public void EOPOODBMNLH()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000EFC")]
	[Address(RVA = "0xC64408", Offset = "0xC64408", VA = "0xC64408")]
	public bool JNEBPIDADBD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000EFF")]
	[Address(RVA = "0xC64484", Offset = "0xC64484", VA = "0xC64484")]
	public void BNHCMHDMNIH(CanvasGroup PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F00")]
	[Address(RVA = "0xC64490", Offset = "0xC64490", VA = "0xC64490")]
	public void GGOAPPBPAMP(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F03")]
	[Address(RVA = "0xC6459E", Offset = "0xC6459E", VA = "0xC6459E")]
	public bool GLOFDKGPELK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F06")]
	[Address(RVA = "0xC6472C", Offset = "0xC6472C", VA = "0xC6472C")]
	public bool DKIKBHLABFL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F07")]
	[Address(RVA = "0xC64735", Offset = "0xC64735", VA = "0xC64735")]
	public void JFIMMELCNHO(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000F08")]
	[Address(RVA = "0xC64741", Offset = "0xC64741", VA = "0xC64741", Slot = "95")]
	public void CalculateLayoutInputVertical()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			float preferredHeight = LayoutUtility.GetPreferredHeight((RectTransform)num);
		}
	}

	[Token(Token = "0x6000F09")]
	[Address(RVA = "0xC647F4", Offset = "0xC647F4", VA = "0xC647F4", Slot = "106")]
	protected virtual void ILMAFDLFPAK()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F0A")]
	[Address(RVA = "0xC64815", Offset = "0xC64815", VA = "0xC64815")]
	public void BHDFFIHNMJM(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F0B")]
	[Address(RVA = "0xC64821", Offset = "0xC64821", VA = "0xC64821")]
	public void PCKEAHHAGJN(Text PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000F0C")]
	[Address(RVA = "0xC64849", Offset = "0xC64849", VA = "0xC64849")]
	public MaterialButton()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6000F0D")]
	[Address(RVA = "0xC648F2", Offset = "0xC648F2", VA = "0xC648F2")]
	public RectTransform HEIAELCENKI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F0E")]
	[Address(RVA = "0xC648FA", Offset = "0xC648FA", VA = "0xC648FA")]
	public void OMEINJPKGFC(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F0F")]
	[Address(RVA = "0xC64906", Offset = "0xC64906", VA = "0xC64906")]
	public Vector2 FAFFDKFOODI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F11")]
	[Address(RVA = "0xC64942", Offset = "0xC64942", VA = "0xC64942")]
	public void KDOGFIBLILN(Graphic PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F13")]
	[Address(RVA = "0xC6495A", Offset = "0xC6495A", VA = "0xC6495A")]
	public Vector2 DANGNIFLDBB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F15")]
	[Address(RVA = "0xC64977", Offset = "0xC64977", VA = "0xC64977")]
	public void BFHBFLMABGB(VectorImageData PIABGLFGICC)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_0009: Expected Obj, but got I4
		int num = 0;
		((Graphic)num).ALBFOEDFEHA((VectorImageData)num);
	}

	[SpecialName]
	[Token(Token = "0x6000F17")]
	[Address(RVA = "0xC649AC", Offset = "0xC649AC", VA = "0xC649AC")]
	public void OFGAAMDDLLJ(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000F18")]
	[Address(RVA = "0xC64A1F", Offset = "0xC64A1F", VA = "0xC64A1F", Slot = "107")]
	public void AEIDLAOGFFK()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			if ((object)rectTransform != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000F19")]
	[Address(RVA = "0xC64B84", Offset = "0xC64B84", VA = "0xC64B84")]
	public Graphic ALOGDNNINNM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000F1B")]
	[Address(RVA = "0xC64BB8", Offset = "0xC64BB8", VA = "0xC64BB8")]
	public void SetButtonBackgroundColor(Color GIPDFNNJJJA, bool KDMPDHLDEGL = true)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (flag2)
			{
			}
			int num3 = 0;
			if (Application.isPlaying)
			{
				int num4 = 0;
			}
		}
	}

	[Token(Token = "0x6000F1D")]
	[Address(RVA = "0xC64E64", Offset = "0xC64E64", VA = "0xC64E64", Slot = "108")]
	protected virtual void OENCFPMJOOG()
	{
	}

	[Token(Token = "0x6000F20")]
	[Address(RVA = "0xC64EA2", Offset = "0xC64EA2", VA = "0xC64EA2", Slot = "7")]
	protected override void OnDisable()
	{
		int num = 0;
		EventSystem current = EventSystem.current;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		if ((object)current == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		bool flag2 = default;
		if (flag2)
		{
			int num4 = 0;
			if ((object)EventSystem.current == null)
			{
			}
			MaterialRipple materialRipple = default;
			if ((object)materialRipple != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000F21")]
	[Address(RVA = "0xC6505B", Offset = "0xC6505B", VA = "0xC6505B", Slot = "109")]
	public float OMNLNODMDCB()
	{
		bool flag = default;
		while (true)
		{
			if (flag)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6000F22")]
	[Address(RVA = "0xC6509D", Offset = "0xC6509D", VA = "0xC6509D")]
	public void HCNNGEDAPNP()
	{
	}

	[Token(Token = "0x6000F25")]
	[Address(RVA = "0xC6512F", Offset = "0xC6512F", VA = "0xC6512F", Slot = "10")]
	protected override void OnRectTransformDimensionsChange()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F26")]
	[Address(RVA = "0xC65150", Offset = "0xC65150", VA = "0xC65150")]
	public Color MOOLLPBCKAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F27")]
	[Address(RVA = "0xC65199", Offset = "0xC65199", VA = "0xC65199")]
	public RectTransform AGGPMOIOFBD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F28")]
	[Address(RVA = "0xC60ABA", Offset = "0xC60ABA", VA = "0xC60ABA")]
	public Text MCFDNLPAAGD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000F2A")]
	[Address(RVA = "0xC651CD", Offset = "0xC651CD", VA = "0xC651CD")]
	public void DKFHBDMECMK(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000F2F")]
	[Address(RVA = "0xC65227", Offset = "0xC65227", VA = "0xC65227", Slot = "13")]
	protected override void OnDidApplyAnimationProperties()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000F30")]
	[Address(RVA = "0xC65248", Offset = "0xC65248", VA = "0xC65248")]
	public Sprite ABCMABKFNDM()
	{
		//IL_0006: Expected Obj, but got I4
		return ((Graphic)0).IPMMOEGAJMG();
	}

	[SpecialName]
	[Token(Token = "0x6000F34")]
	[Address(RVA = "0xC652DC", Offset = "0xC652DC", VA = "0xC652DC")]
	public Color PDCOOMODBPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
