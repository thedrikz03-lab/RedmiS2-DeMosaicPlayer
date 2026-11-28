using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000A1")]
public class ToggleBase : WidgetController
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003A3")]
	[SerializeField]
	protected float m_AnimationDuration;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003A4")]
	[SerializeField]
	protected Color m_OnColor;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40003A5")]
	[SerializeField]
	protected Color m_OffColor;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40003A6")]
	[SerializeField]
	protected Color m_DisabledColor;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40003A7")]
	[SerializeField]
	protected bool m_ChangeGraphicColor;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40003A8")]
	[SerializeField]
	protected Color m_GraphicOnColor;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40003A9")]
	[SerializeField]
	protected Color m_GraphicOffColor;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40003AA")]
	[SerializeField]
	protected Color m_GraphicDisabledColor;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40003AB")]
	[SerializeField]
	protected bool m_ChangeRippleColor;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40003AC")]
	[SerializeField]
	protected Color m_RippleOnColor;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40003AD")]
	[SerializeField]
	protected Color m_RippleOffColor;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40003AE")]
	[SerializeField]
	protected internal Graphic m_Graphic;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40003AF")]
	[SerializeField]
	protected bool m_ToggleGraphic;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40003B0")]
	[SerializeField]
	protected string m_ToggleOnLabel;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40003B1")]
	[SerializeField]
	protected string m_ToggleOffLabel;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40003B2")]
	[SerializeField]
	protected ImageData m_ToggleOnIcon;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40003B3")]
	[SerializeField]
	protected ImageData m_ToggleOffIcon;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40003B4")]
	protected MaterialRipple EBPHMAEOICE;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40003B5")]
	protected Toggle JMPANBHLBGE;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40003B6")]
	protected CanvasGroup HNOLNLPLBHI;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40003B7")]
	[SerializeField]
	protected bool m_Interactable;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40003B8")]
	[SerializeField]
	protected ImageData m_Icon;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40003B9")]
	[SerializeField]
	protected string m_Label;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40003BA")]
	protected VectorImageData GCHJFNCGJJA;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40003BB")]
	protected Sprite ELHNMJJIIDF;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40003BC")]
	protected string BGBNBCBFGMG;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40003BD")]
	protected Color PDBNKIOBPJC;

	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40003BE")]
	protected Color FLGOKHMEJKF;

	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40003BF")]
	protected int FEGMFMBCGKJ;

	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x40003C0")]
	protected float KCPINNAJDNO;

	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40003C1")]
	protected float OFFKIELFAFA;

	[Token(Token = "0x170000D6")]
	public float EAKPFFJJHKD
	{
		[Token(Token = "0x6000E10")]
		[Address(RVA = "0xF14051", Offset = "0xF14051", VA = "0xF14051")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E01")]
		[Address(RVA = "0xF14B7A", Offset = "0xF14B7A", VA = "0xF14B7A")]
		set
		{
		}
	}

	[Token(Token = "0x170000D7")]
	public Color KOOPFJGDBCH
	{
		[Token(Token = "0x6000E12")]
		[Address(RVA = "0xF150E3", Offset = "0xF150E3", VA = "0xF150E3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E16")]
		[Address(RVA = "0xF1525D", Offset = "0xF1525D", VA = "0xF1525D")]
		set
		{
		}
	}

	[Token(Token = "0x170000D8")]
	public Color HGAPHBENAMK
	{
		[Token(Token = "0x6000E06")]
		[Address(RVA = "0xF14EB2", Offset = "0xF14EB2", VA = "0xF14EB2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E11")]
		[Address(RVA = "0xF150C8", Offset = "0xF150C8", VA = "0xF150C8")]
		set
		{
		}
	}

	[Token(Token = "0x170000D9")]
	public Color JJBLLKHBJBA
	{
		[Token(Token = "0x6000DFF")]
		[Address(RVA = "0xF14B51", Offset = "0xF14B51", VA = "0xF14B51")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E18")]
		[Address(RVA = "0xF152E9", Offset = "0xF152E9", VA = "0xF152E9")]
		set
		{
		}
	}

	[Token(Token = "0x170000DA")]
	public bool NGOFILBGBEJ
	{
		[Token(Token = "0x6000E1E")]
		[Address(RVA = "0xF14048", Offset = "0xF14048", VA = "0xF14048")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DED")]
		[Address(RVA = "0xF14517", Offset = "0xF14517", VA = "0xF14517")]
		set
		{
		}
	}

	[Token(Token = "0x170000DB")]
	public Color FDLHAHBFIKM
	{
		[Token(Token = "0x6000E05")]
		[Address(RVA = "0xF14E94", Offset = "0xF14E94", VA = "0xF14E94")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E1D")]
		[Address(RVA = "0xF15347", Offset = "0xF15347", VA = "0xF15347")]
		set
		{
		}
	}

	[Token(Token = "0x170000DC")]
	public Color OOCAOHHOFEA
	{
		[Token(Token = "0x6000E1C")]
		[Address(RVA = "0xF15329", Offset = "0xF15329", VA = "0xF15329")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E02")]
		[Address(RVA = "0xF14B8A", Offset = "0xF14B8A", VA = "0xF14B8A")]
		set
		{
		}
	}

	[Token(Token = "0x170000DD")]
	public Color ALLKMDICPPC
	{
		[Token(Token = "0x6000E2C")]
		[Address(RVA = "0xF15664", Offset = "0xF15664", VA = "0xF15664")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DDD")]
		[Address(RVA = "0xF13B70", Offset = "0xF13B70", VA = "0xF13B70")]
		set
		{
		}
	}

	[Token(Token = "0x170000DE")]
	public bool HIFDDFHGAGD
	{
		[Token(Token = "0x6000DE7")]
		[Address(RVA = "0xF1409C", Offset = "0xF1409C", VA = "0xF1409C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DEE")]
		[Address(RVA = "0xF14523", Offset = "0xF14523", VA = "0xF14523")]
		set
		{
		}
	}

	[Token(Token = "0x170000DF")]
	public Color MPFIDBFGLEB
	{
		[Token(Token = "0x6000E13")]
		[Address(RVA = "0xF15101", Offset = "0xF15101", VA = "0xF15101")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DFB")]
		[Address(RVA = "0xF14AF5", Offset = "0xF14AF5", VA = "0xF14AF5")]
		set
		{
		}
	}

	[Token(Token = "0x170000E0")]
	public Color DMJLMBGECEM
	{
		[Token(Token = "0x6000E0D")]
		[Address(RVA = "0xF14FB3", Offset = "0xF14FB3", VA = "0xF14FB3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DEA")]
		[Address(RVA = "0xF144B3", Offset = "0xF144B3", VA = "0xF144B3")]
		set
		{
		}
	}

	[Token(Token = "0x170000E1")]
	public Graphic PNMNIMEMNJA
	{
		[Token(Token = "0x6000E2B")]
		[Address(RVA = "0xF15659", Offset = "0xF15659", VA = "0xF15659")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DDE")]
		[Address(RVA = "0xF13B8B", Offset = "0xF13B8B", VA = "0xF13B8B")]
		set
		{
		}
	}

	[Token(Token = "0x170000E2")]
	public bool JHBJLJOGBAB
	{
		[Token(Token = "0x6000E0C")]
		[Address(RVA = "0xF14FA7", Offset = "0xF14FA7", VA = "0xF14FA7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DF6")]
		[Address(RVA = "0xF148FC", Offset = "0xF148FC", VA = "0xF148FC")]
		set
		{
		}
	}

	[Token(Token = "0x170000E3")]
	public string DOEAJGLOKCL
	{
		[Token(Token = "0x6000DFE")]
		[Address(RVA = "0xF14B46", Offset = "0xF14B46", VA = "0xF14B46")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E29")]
		[Address(RVA = "0xF1563F", Offset = "0xF1563F", VA = "0xF1563F")]
		set
		{
		}
	}

	[Token(Token = "0x170000E4")]
	public string FIEFNIIJLAA
	{
		[Token(Token = "0x6000DE4")]
		[Address(RVA = "0xF14064", Offset = "0xF14064", VA = "0xF14064")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DE6")]
		[Address(RVA = "0xF1408D", Offset = "0xF1408D", VA = "0xF1408D")]
		set
		{
		}
	}

	[Token(Token = "0x170000E5")]
	public ImageData MFCHELPHIGA
	{
		[Token(Token = "0x6000E00")]
		[Address(RVA = "0xF14B6F", Offset = "0xF14B6F", VA = "0xF14B6F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DEC")]
		[Address(RVA = "0xF14508", Offset = "0xF14508", VA = "0xF14508")]
		set
		{
		}
	}

	[Token(Token = "0x170000E6")]
	public ImageData MAKPODMGIDC
	{
		[Token(Token = "0x6000E2A")]
		[Address(RVA = "0xF1564E", Offset = "0xF1564E", VA = "0xF1564E")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E1A")]
		[Address(RVA = "0xF1530F", Offset = "0xF1530F", VA = "0xF1530F")]
		set
		{
		}
	}

	[Token(Token = "0x170000E7")]
	public MaterialRipple AKFEIMLOGAI
	{
		[Token(Token = "0x6000E28")]
		[Address(RVA = "0xF14059", Offset = "0xF14059", VA = "0xF14059")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DF8")]
		[Address(RVA = "0xF149C1", Offset = "0xF149C1", VA = "0xF149C1")]
		set
		{
		}
	}

	[Token(Token = "0x170000E8")]
	public Toggle AKDHIJDLGAB
	{
		[Token(Token = "0x6000DFC")]
		[Address(RVA = "0xF134C4", Offset = "0xF134C4", VA = "0xF134C4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000E26")]
		[Address(RVA = "0xF15453", Offset = "0xF15453", VA = "0xF15453")]
		set
		{
		}
	}

	[Token(Token = "0x170000E9")]
	public string FOFIFEAAAIO
	{
		[Token(Token = "0x6000DDF")]
		[Address(RVA = "0xF13B9A", Offset = "0xF13B9A", VA = "0xF13B9A")]
		get
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
				if (flag)
				{
				}
				int num2 = 0;
				bool flag2 = default;
				if (flag2 && flag)
				{
				}
			}
			int num3 = 0;
			/*Error: End of method reached without returning.*/;
		}
		[Token(Token = "0x6000DF9")]
		[Address(RVA = "0xF149D0", Offset = "0xF149D0", VA = "0xF149D0")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
				if (flag)
				{
				}
				int num2 = 0;
				bool flag2 = default;
				if (flag2 && flag)
				{
				}
			}
		}
	}

	[Token(Token = "0x170000EA")]
	public ImageData PIKBDGLEEEJ
	{
		[Token(Token = "0x6000E21")]
		[Address(RVA = "0xF15379", Offset = "0xF15379", VA = "0xF15379")]
		get
		{
			//IL_000c: Expected Obj, but got I4
			int num = 0;
			bool flag = default;
			if (flag)
			{
			}
			return ((Graphic)num).ACMCMFBLFLL();
		}
		[Token(Token = "0x6000DE1")]
		[Address(RVA = "0xF13CBF", Offset = "0xF13CBF", VA = "0xF13CBF")]
		set
		{
			//IL_000d: Expected Obj, but got I4
			//IL_000d: Expected Obj, but got I4
			int num = 0;
			bool flag = default;
			if (!flag)
			{
				((Graphic)num).ALBFOEDFEHA((ImageData)num);
			}
		}
	}

	[Token(Token = "0x170000EB")]
	private CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x6000E23")]
		[Address(RVA = "0xF139B0", Offset = "0xF139B0", VA = "0xF139B0")]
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

	[Token(Token = "0x170000EC")]
	public bool EIFNGDNBCBN
	{
		[Token(Token = "0x6000E24")]
		[Address(RVA = "0xF1542C", Offset = "0xF1542C", VA = "0xF1542C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000DD9")]
		[Address(RVA = "0xF1342F", Offset = "0xF1342F", VA = "0xF1342F")]
		set
		{
			Toggle toggle = default;
			if ((object)toggle != null)
			{
			}
		}
	}

	[Token(Token = "0x6000DDA")]
	[Address(RVA = "0xF1393B", Offset = "0xF1393B", VA = "0xF1393B", Slot = "92")]
	public virtual void Disable()
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		int num = 0;
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DDB")]
	[Address(RVA = "0xF13A5E", Offset = "0xF13A5E", VA = "0xF13A5E")]
	public string FHFFBJJFJDG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DDC")]
	[Address(RVA = "0xF13A69", Offset = "0xF13A69", VA = "0xF13A69", Slot = "93")]
	public virtual void TurnOn()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6000DE0")]
	[Address(RVA = "0xF13CB3", Offset = "0xF13CB3", VA = "0xF13CB3")]
	public void AGICCBMACFL(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000DE2")]
	[Address(RVA = "0xF13D51", Offset = "0xF13D51", VA = "0xF13D51")]
	public void EHBLDOBGGHB(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000DE3")]
	[Address(RVA = "0xF13D6C", Offset = "0xF13D6C", VA = "0xF13D6C", Slot = "94")]
	public virtual void AnimOn()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
		bool flag2 = default;
		RippleData rippleData = default;
		if (flag2 && rippleData != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DE5")]
	[Address(RVA = "0xF1406F", Offset = "0xF1406F", VA = "0xF1406F")]
	public void IONGIOJPOJC(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000DE8")]
	[Address(RVA = "0xF140A5", Offset = "0xF140A5", VA = "0xF140A5")]
	protected void JKKDCBKFLKA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		RuntimeTypeHandle handle = default;
		Type typeFromHandle = Type.GetTypeFromHandle(handle);
		Type type = default;
		if (type != typeFromHandle)
		{
			int num3 = 0;
			RuntimeTypeHandle handle2 = default;
			Type typeFromHandle2 = Type.GetTypeFromHandle(handle2);
			if (type != typeFromHandle2)
			{
				return;
			}
			if (type == null)
			{
			}
			if (type == null)
			{
			}
			if (type != null)
			{
			}
		}
		if (0 == 0)
		{
		}
		int num4 = 0;
	}

	[Token(Token = "0x6000DE9")]
	[Address(RVA = "0xF142E3", Offset = "0xF142E3", VA = "0xF142E3", Slot = "95")]
	public virtual void OMPOOPKADOH()
	{
	}

	[Token(Token = "0x6000DEB")]
	[Address(RVA = "0xF144D4", Offset = "0xF144D4", VA = "0xF144D4", Slot = "96")]
	public virtual void TurnOnInstant()
	{
	}

	[Token(Token = "0x6000DEF")]
	[Address(RVA = "0xF13581", Offset = "0xF13581", VA = "0xF13581")]
	protected void NIGIGGPDBNP()
	{
		bool flag = default;
		bool flag2 = default;
		RuntimeTypeHandle handle = default;
		RuntimeTypeHandle handle2 = default;
		RuntimeTypeHandle handle3 = default;
		bool flag3 = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				break;
			}
			int num2 = 0;
			if (flag2)
			{
				break;
			}
			int num3 = 0;
			Type typeFromHandle = Type.GetTypeFromHandle(handle);
			int num4 = 0;
			Type typeFromHandle2 = Type.GetTypeFromHandle(handle2);
			int num5 = 0;
			Type typeFromHandle3 = Type.GetTypeFromHandle(handle3);
			int num6 = 0;
			if (!flag3)
			{
				continue;
			}
			if (0 == 0)
			{
			}
			if (false)
			{
				if (false)
				{
				}
				break;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000DF0")]
	[Address(RVA = "0xF1452F", Offset = "0xF1452F", VA = "0xF1452F")]
	public void OIJGNHEAIIE(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000DF1")]
	[Address(RVA = "0xF14550", Offset = "0xF14550", VA = "0xF14550")]
	public bool AKDFIDNGGIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DF2")]
	[Address(RVA = "0xF1455C", Offset = "0xF1455C", VA = "0xF1455C", Slot = "97")]
	public virtual void AnimOnComplete()
	{
	}

	[Token(Token = "0x6000DF3")]
	[Address(RVA = "0xF14589", Offset = "0xF14589", VA = "0xF14589", Slot = "51")]
	protected override void Update()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000DF4")]
	[Address(RVA = "0xF14656", Offset = "0xF14656", VA = "0xF14656", Slot = "98")]
	public virtual void HJOCMLIDFOI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000DF5")]
	[Address(RVA = "0xF1475D", Offset = "0xF1475D", VA = "0xF1475D")]
	private void KCMCADICNEJ()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num2 = 0;
		bool flag2 = default;
		RippleData rippleData = default;
		if (flag2 && rippleData != null)
		{
		}
	}

	[Token(Token = "0x6000DF7")]
	[Address(RVA = "0xF1490B", Offset = "0xF1490B", VA = "0xF1490B", Slot = "5")]
	protected override void OnEnable()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000DFA")]
	[Address(RVA = "0xF14AEA", Offset = "0xF14AEA", VA = "0xF14AEA")]
	public string PNGCIFGAGPM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000DFD")]
	[Address(RVA = "0xF14B13", Offset = "0xF14B13", VA = "0xF14B13", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000E03")]
	[Address(RVA = "0xF14BA5", Offset = "0xF14BA5", VA = "0xF14BA5", Slot = "99")]
	public virtual void AnimOff()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
		bool flag2 = default;
		RippleData rippleData = default;
		if (flag2 && rippleData != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000E04")]
	[Address(RVA = "0xF14E8C", Offset = "0xF14E8C", VA = "0xF14E8C")]
	public float LIPCFDPPKPO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E07")]
	[Address(RVA = "0xF14ED0", Offset = "0xF14ED0", VA = "0xF14ED0")]
	public Color BKHBHMPJMMP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E08")]
	[Address(RVA = "0xF14EEE", Offset = "0xF14EEE", VA = "0xF14EEE")]
	public ImageData HJGBPOPOJBL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000E09")]
	[Address(RVA = "0xF14317", Offset = "0xF14317", VA = "0xF14317")]
	private void PKPLJCIAOOB()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num2 = 0;
		bool flag2 = default;
		RippleData rippleData = default;
		if (flag2 && rippleData != null)
		{
		}
	}

	[Token(Token = "0x6000E0A")]
	[Address(RVA = "0xF14EF9", Offset = "0xF14EF9", VA = "0xF14EF9", Slot = "100")]
	public virtual void HBLLNJGLKBI()
	{
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 != null)
		{
		}
	}

	[Token(Token = "0x6000E0B")]
	[Address(RVA = "0xF14F7A", Offset = "0xF14F7A", VA = "0xF14F7A", Slot = "101")]
	public virtual void AnimOffComplete()
	{
	}

	[Token(Token = "0x6000E0E")]
	[Address(RVA = "0xF14FD7", Offset = "0xF14FD7", VA = "0xF14FD7", Slot = "102")]
	public virtual void Enable()
	{
		bool flag = default;
		if (flag)
		{
		}
		CanvasGroup canvasGroup = default;
		if ((object)canvasGroup == null)
		{
		}
		CanvasGroup canvasGroup2 = default;
		if ((object)canvasGroup2 != null)
		{
		}
	}

	[Token(Token = "0x6000E0F")]
	[Address(RVA = "0xF15094", Offset = "0xF15094", VA = "0xF15094", Slot = "103")]
	public virtual void GFLBJOLFCOM()
	{
	}

	[Token(Token = "0x6000E14")]
	[Address(RVA = "0xF15122", Offset = "0xF15122", VA = "0xF15122", Slot = "104")]
	public virtual void TurnOffInstant()
	{
	}

	[Token(Token = "0x6000E15")]
	[Address(RVA = "0xF15156", Offset = "0xF15156", VA = "0xF15156", Slot = "105")]
	public virtual void TurnOff()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000E17")]
	[Address(RVA = "0xF15278", Offset = "0xF15278", VA = "0xF15278")]
	public void Toggle()
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000E19")]
	[Address(RVA = "0xF15304", Offset = "0xF15304", VA = "0xF15304")]
	public Graphic JBBOJMBECNE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E1B")]
	[Address(RVA = "0xF1531E", Offset = "0xF1531E", VA = "0xF1531E")]
	public Graphic PNJBBAAONGE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E1F")]
	[Address(RVA = "0xF15362", Offset = "0xF15362", VA = "0xF15362")]
	public bool HADCKKGDING()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E20")]
	[Address(RVA = "0xF1536E", Offset = "0xF1536E", VA = "0xF1536E")]
	public MaterialRipple PGLKNAHLAEM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E22")]
	[Address(RVA = "0xF1540E", Offset = "0xF1540E", VA = "0xF1540E")]
	public Color LINPKGAFIDO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000E25")]
	[Address(RVA = "0xF15438", Offset = "0xF15438", VA = "0xF15438")]
	public void KMEIIDLPLHH(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000E27")]
	[Address(RVA = "0xF15462", Offset = "0xF15462", VA = "0xF15462")]
	public ToggleBase()
	{
		int num = 0;
		Color black = Color.black;
		Color black2 = Color.black;
		Color black3 = Color.black;
		Color black4 = Color.black;
		Color black5 = Color.black;
		Color black6 = Color.black;
		Color black7 = Color.black;
		Color black8 = Color.black;
	}

	[SpecialName]
	[Token(Token = "0x6000E2D")]
	[Address(RVA = "0xF15682", Offset = "0xF15682", VA = "0xF15682")]
	public void BEOCGCIEBIJ(Color PIABGLFGICC)
	{
	}
}
