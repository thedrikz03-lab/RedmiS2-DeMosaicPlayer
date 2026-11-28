using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x2000092")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MaterialRipple : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, OFEGDOCLPEN, ISelectHandler, IDeselectHandler, ISubmitHandler, IEventSystemHandler
{
	[Token(Token = "0x2000093")]
	public enum IBFOBEPOCFC
	{
		[Token(Token = "0x4000349")]
		Never,
		[Token(Token = "0x400034A")]
		Hovered,
		[Token(Token = "0x400034B")]
		Clicked
	}

	[Token(Token = "0x2000094")]
	public enum BNGHNFLMODK
	{
		[Token(Token = "0x400034D")]
		None,
		[Token(Token = "0x400034E")]
		Mask,
		[Token(Token = "0x400034F")]
		RectMask2D
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000331")]
	[SerializeField]
	private bool m_RipplesEnabled;

	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x4000332")]
	[SerializeField]
	private bool m_AutoMatchGraphicColor;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000333")]
	[SerializeField]
	private Graphic m_ColorMatchGraphic;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000334")]
	[SerializeField]
	private RippleData m_RippleData;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000335")]
	[SerializeField]
	private Graphic m_HighlightGraphic;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000336")]
	[SerializeField]
	private IBFOBEPOCFC m_HighlightWhen;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000337")]
	[SerializeField]
	private bool m_AutoHighlightColor;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000338")]
	[SerializeField]
	private Color m_HighlightColor;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000339")]
	[SerializeField]
	private BNGHNFLMODK m_MaskMode;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400033A")]
	[SerializeField]
	private bool m_CheckForScroll;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400033B")]
	private int COJHBJPBIBP;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400033C")]
	private Mask NMOHBACMJJE;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400033D")]
	private RectMask2D HMLEAMJPAMN;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400033E")]
	[SerializeField]
	private float m_AutoHighlightBlendAmount;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400033F")]
	private Ripple JBIJIJBGCAD;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000340")]
	private Color DEEOKOENOOD;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000341")]
	private Color PDBNKIOBPJC;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000342")]
	private int FEGMFMBCGKJ;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000343")]
	private float KCPINNAJDNO;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000344")]
	private float OFFKIELFAFA;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000345")]
	private float FIMGFJDAACC;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000346")]
	private bool MEBKCNDPMOE;

	[FieldOffset(Offset = "0x81")]
	[Token(Token = "0x4000347")]
	private bool POHDCMNIIMN;

	[Token(Token = "0x170000AF")]
	public bool CKKJNPNJMLC
	{
		[Token(Token = "0x6000A84")]
		[Address(RVA = "0xB1107F", Offset = "0xB1107F", VA = "0xB1107F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A6D")]
		[Address(RVA = "0xB104EE", Offset = "0xB104EE", VA = "0xB104EE")]
		set
		{
		}
	}

	[Token(Token = "0x170000B0")]
	public bool NEDIAFABAKL
	{
		[Token(Token = "0x6000A58")]
		[Address(RVA = "0xB0F503", Offset = "0xB0F503", VA = "0xB0F503")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A71")]
		[Address(RVA = "0xB1054A", Offset = "0xB1054A", VA = "0xB1054A")]
		set
		{
		}
	}

	[Token(Token = "0x170000B1")]
	public Graphic JKOLNFNJJJK
	{
		[Token(Token = "0x6000A87")]
		[Address(RVA = "0xB11094", Offset = "0xB11094", VA = "0xB11094")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A07")]
		[Address(RVA = "0xB0A65D", Offset = "0xB0A65D", VA = "0xB0A65D")]
		set
		{
		}
	}

	[Token(Token = "0x170000B2")]
	public RippleData PECFJIFIFGK
	{
		[Token(Token = "0x6000A11")]
		[Address(RVA = "0xB0A81F", Offset = "0xB0A81F", VA = "0xB0A81F", Slot = "10")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0xB108D3", Offset = "0xB108D3", VA = "0xB108D3")]
		set
		{
		}
	}

	[Token(Token = "0x170000B3")]
	public Color CGDLMBJELMP
	{
		[Token(Token = "0x6000A67")]
		[Address(RVA = "0xB0FCA7", Offset = "0xB0FCA7", VA = "0xB0FCA7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A0D")]
		[Address(RVA = "0xB0AD6E", Offset = "0xB0AD6E", VA = "0xB0AD6E")]
		set
		{
		}
	}

	[Token(Token = "0x170000B4")]
	public Graphic ADEGMBLHFOJ
	{
		[Token(Token = "0x6000A0F")]
		[Address(RVA = "0xB0AE6D", Offset = "0xB0AE6D", VA = "0xB0AE6D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A88")]
		[Address(RVA = "0xB1109C", Offset = "0xB1109C", VA = "0xB1109C")]
		set
		{
		}
	}

	[Token(Token = "0x170000B5")]
	public IBFOBEPOCFC PLCPFHJAIHF
	{
		[Token(Token = "0x6000A6E")]
		[Address(RVA = "0xB0AB07", Offset = "0xB0AB07", VA = "0xB0AB07")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A26")]
		[Address(RVA = "0xB0D216", Offset = "0xB0D216", VA = "0xB0D216")]
		set
		{
		}
	}

	[Token(Token = "0x170000B6")]
	public bool FMLLNMDFOJJ
	{
		[Token(Token = "0x6000A90")]
		[Address(RVA = "0xB0BBD5", Offset = "0xB0BBD5", VA = "0xB0BBD5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0xB0D7F4", Offset = "0xB0D7F4", VA = "0xB0D7F4")]
		set
		{
		}
	}

	[Token(Token = "0x170000B7")]
	public Color KMNMMLLLBOM
	{
		[Token(Token = "0x6000A2D")]
		[Address(RVA = "0xB0BBDE", Offset = "0xB0BBDE", VA = "0xB0BBDE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A74")]
		[Address(RVA = "0xB0A827", Offset = "0xB0A827", VA = "0xB0A827")]
		set
		{
		}
	}

	[Token(Token = "0x170000B8")]
	public BNGHNFLMODK PDNKMHICPLN
	{
		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0xB110D7", Offset = "0xB110D7", VA = "0xB110D7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A7D")]
		[Address(RVA = "0xB108DF", Offset = "0xB108DF", VA = "0xB108DF")]
		set
		{
		}
	}

	[Token(Token = "0x170000B9")]
	public bool FMGBGNEKBPL
	{
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0xB0E83F", Offset = "0xB0E83F", VA = "0xB0E83F")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A52")]
		[Address(RVA = "0xB0F134", Offset = "0xB0F134", VA = "0xB0F134")]
		set
		{
		}
	}

	[Token(Token = "0x170000BA")]
	public int BCNPKAMPMEE
	{
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0xB0B3C0", Offset = "0xB0B3C0", VA = "0xB0B3C0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000BB")]
	public Mask KCDNBDIBJDG
	{
		[Token(Token = "0x6000A89")]
		[Address(RVA = "0xB0E92B", Offset = "0xB0E92B", VA = "0xB0E92B")]
		get
		{
			//IL_000d: Expected Obj, but got I4
			//IL_0018: Expected VT, but got Obj
			bool flag = default;
			Graphic graphic = default;
			do
			{
				int num = 0;
			}
			while (!flag || !((Object)0 != graphic));
			Graphic lFMFBFBCEOB = default;
			_0021_00210 val = (_0021_00210)HODMDNLOOOB.CGLNHPKJJIC<T>((MonoBehaviour)lFMFBFBCEOB);
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x170000BC")]
	public RectMask2D MBJANBPMLPH
	{
		[Token(Token = "0x6000A20")]
		[Address(RVA = "0xB0C2CD", Offset = "0xB0C2CD", VA = "0xB0C2CD")]
		get
		{
			//IL_000d: Expected Obj, but got I4
			//IL_0018: Expected VT, but got Obj
			bool flag = default;
			Graphic graphic = default;
			do
			{
				int num = 0;
			}
			while (!flag || !((Object)0 != graphic));
			Graphic lFMFBFBCEOB = default;
			_0021_00210 val = (_0021_00210)HODMDNLOOOB.CGLNHPKJJIC<T>((MonoBehaviour)lFMFBFBCEOB);
			/*Error: End of method reached without returning.*/;
		}
	}

	[Token(Token = "0x170000BD")]
	public float HIJJBHJCIAB
	{
		[Token(Token = "0x6000A94")]
		[Address(RVA = "0xB1114C", Offset = "0xB1114C", VA = "0xB1114C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000A77")]
		[Address(RVA = "0xB1061F", Offset = "0xB1061F", VA = "0xB1061F")]
		set
		{
			int num = 0;
		}
	}

	[Token(Token = "0x6000A08")]
	[Address(RVA = "0xB0A6DF", Offset = "0xB0A6DF", VA = "0xB0A6DF")]
	public void RefreshGraphicMatchColor()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A09")]
	[Address(RVA = "0xB0AAC0", Offset = "0xB0AAC0", VA = "0xB0AAC0", Slot = "14")]
	public RippleData ELPAICLFIKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A0A")]
	[Address(RVA = "0xB0AAC8", Offset = "0xB0AAC8", VA = "0xB0AAC8", Slot = "4")]
	public void OnPointerEnter(PointerEventData NAKODJHDHML)
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0xB0ACC5", Offset = "0xB0ACC5", VA = "0xB0ACC5", Slot = "15")]
	public RippleData FJNFNLPKCGL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A0C")]
	[Address(RVA = "0xB0ACCD", Offset = "0xB0ACCD", VA = "0xB0ACCD")]
	private void MDFHBGONCDK()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
	}

	[Token(Token = "0x6000A0E")]
	[Address(RVA = "0xB0ADD4", Offset = "0xB0ADD4", VA = "0xB0ADD4")]
	private IEnumerator AALJBGFBDHD()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6000A10")]
	[Address(RVA = "0xB0AF74", Offset = "0xB0AF74", VA = "0xB0AF74")]
	public void BGNBHCBHHEF(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A12")]
	[Address(RVA = "0xB0AF8F", Offset = "0xB0AF8F", VA = "0xB0AF8F")]
	public void FJJNBEABBOI(float PIABGLFGICC)
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x6000A13")]
	[Address(RVA = "0xB0B01D", Offset = "0xB0B01D", VA = "0xB0B01D")]
	public float KKNNAJNGFJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A14")]
	[Address(RVA = "0xB0B025", Offset = "0xB0B025", VA = "0xB0B025")]
	public Color HOPJGOAODFH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A15")]
	[Address(RVA = "0xB0B043", Offset = "0xB0B043", VA = "0xB0B043")]
	public void IEIMHJOPGHN(Graphic PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A16")]
	[Address(RVA = "0xB0B04F", Offset = "0xB0B04F", VA = "0xB0B04F")]
	public void SetGraphicColor(Color GIPDFNNJJJA, bool KDMPDHLDEGL = true)
	{
		int num = 0;
		int num2 = 0;
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		int num3 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num4 = 0;
		Graphic graphic2 = default;
		if ((object)graphic2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A17")]
	[Address(RVA = "0xB0B37A", Offset = "0xB0B37A", VA = "0xB0B37A")]
	public bool EOBIKPDJJAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A18")]
	[Address(RVA = "0xB0B383", Offset = "0xB0B383", VA = "0xB0B383")]
	public void OJDHBMBMMBM(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A19")]
	[Address(RVA = "0xB0B38F", Offset = "0xB0B38F", VA = "0xB0B38F", Slot = "8")]
	public void OnCreateRipple()
	{
	}

	[Token(Token = "0x6000A1A")]
	[Address(RVA = "0xB0B5EA", Offset = "0xB0B5EA", VA = "0xB0B5EA")]
	private void MMFHDDGBEOB()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
	}

	[Token(Token = "0x6000A1B")]
	[Address(RVA = "0xB0B68B", Offset = "0xB0B68B", VA = "0xB0B68B", Slot = "16")]
	public void MGBDMNEOHCL(PointerEventData NAKODJHDHML)
	{
		bool flag = default;
		if (flag)
		{
			int num = 0;
		}
	}

	[Token(Token = "0x6000A1C")]
	[Address(RVA = "0xB0BB1D", Offset = "0xB0BB1D", VA = "0xB0BB1D")]
	public MaterialRipple()
	{
		int num = 0;
		Color black = Color.black;
	}

	[Token(Token = "0x6000A1D")]
	[Address(RVA = "0xB0A842", Offset = "0xB0A842", VA = "0xB0A842")]
	public void RefreshAutoHighlightColor()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Graphic graphic = default;
			if ((object)graphic == null)
			{
			}
			if ((object)graphic == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
			Graphic graphic2 = default;
			if ((object)graphic2 != null)
			{
			}
		}
	}

	[Token(Token = "0x6000A1E")]
	[Address(RVA = "0xB0BBFC", Offset = "0xB0BBFC", VA = "0xB0BBFC", Slot = "17")]
	public void EENFIAPCHHI()
	{
	}

	[Token(Token = "0x6000A1F")]
	[Address(RVA = "0xB0C024", Offset = "0xB0C024", VA = "0xB0C024")]
	public void ENAGOBNLFLI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Graphic graphic = default;
			if ((object)graphic == null)
			{
			}
			if ((object)graphic == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
			Graphic graphic2 = default;
			if ((object)graphic2 != null)
			{
			}
		}
	}

	[Token(Token = "0x6000A21")]
	[Address(RVA = "0xB0C3B7", Offset = "0xB0C3B7", VA = "0xB0C3B7")]
	public void GFKKCHEDBLM(bool HNBDBCBECCL = true)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A22")]
	[Address(RVA = "0xB0C7F7", Offset = "0xB0C7F7", VA = "0xB0C7F7")]
	private IEnumerator PHBIOHNJFFP()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000A23")]
	[Address(RVA = "0xB0C890", Offset = "0xB0C890", VA = "0xB0C890")]
	private void Update()
	{
		int num = 0;
		bool flag = default;
		Graphic graphic = default;
		if (flag)
		{
			if (!flag)
			{
				if (!flag)
				{
					return;
				}
				int num2 = 0;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if ((flag ? 1 : 0) >= (true ? 1 : 0))
				{
					goto IL_002e;
				}
			}
			int num3 = 0;
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			if ((flag ? 1 : 0) < (true ? 1 : 0) && (object)graphic != null)
			{
			}
		}
		goto IL_002e;
		IL_002e:
		if ((nint)graphic > 0)
		{
			int num4 = 0;
		}
		int num5 = 0;
		Graphic graphic2 = default;
		if ((object)graphic2 != null)
		{
		}
	}

	[Token(Token = "0x6000A24")]
	[Address(RVA = "0xB0CF49", Offset = "0xB0CF49", VA = "0xB0CF49")]
	private void NAICLMMOLPC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A25")]
	[Address(RVA = "0xB0B95B", Offset = "0xB0B95B", VA = "0xB0B95B")]
	public IBFOBEPOCFC LLMJEONEFAK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A27")]
	[Address(RVA = "0xB0D222", Offset = "0xB0D222", VA = "0xB0D222")]
	public void IJEJAHNNBDI(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A28")]
	[Address(RVA = "0xB0C2AA", Offset = "0xB0C2AA", VA = "0xB0C2AA")]
	public IBFOBEPOCFC PAHCGCGOIND()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A29")]
	[Address(RVA = "0xB0D288", Offset = "0xB0D288", VA = "0xB0D288")]
	public void InstantDestroyAllRipples(bool HNBDBCBECCL = true)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A2A")]
	[Address(RVA = "0xB0D426", Offset = "0xB0D426", VA = "0xB0D426", Slot = "18")]
	public void IOILOIIIDND()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A2B")]
	[Address(RVA = "0xB0D672", Offset = "0xB0D672", VA = "0xB0D672")]
	public Graphic GHCHFOLNFAG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A2C")]
	[Address(RVA = "0xB0D779", Offset = "0xB0D779", VA = "0xB0D779")]
	public int EJHHOJFIFIL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A2E")]
	[Address(RVA = "0xB0BC23", Offset = "0xB0BC23", VA = "0xB0BC23")]
	private void GEJLGHDEOPN()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		Graphic graphic2 = default;
		if ((object)graphic2 == null)
		{
		}
		Graphic graphic3 = default;
		if ((object)graphic3 == null)
		{
		}
		Graphic graphic4 = default;
		if ((object)graphic4 == null)
		{
		}
		int num = 0;
		int num2 = 0;
		Graphic graphic5 = default;
		if ((object)graphic5 == null)
		{
		}
		Graphic graphic6 = default;
		if ((object)graphic6 == null)
		{
		}
		Graphic graphic7 = default;
		if ((object)graphic7 == null)
		{
		}
		Graphic graphic8 = default;
		if ((object)graphic8 == null)
		{
		}
		Graphic graphic9 = default;
		if ((object)graphic9 == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		Graphic graphic10 = default;
		if ((object)graphic10 == null)
		{
		}
		int num5 = 0;
	}

	[Token(Token = "0x6000A2F")]
	[Address(RVA = "0xB0D781", Offset = "0xB0D781", VA = "0xB0D781")]
	[DebuggerHidden]
	private IEnumerator FBLMFKPEAKO()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6000A31")]
	[Address(RVA = "0xB0D820", Offset = "0xB0D820", VA = "0xB0D820")]
	public float KPNNCFGKPMC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A32")]
	[Address(RVA = "0xB0D828", Offset = "0xB0D828", VA = "0xB0D828")]
	public bool KKOAAPOOOAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A33")]
	[Address(RVA = "0xB0D831", Offset = "0xB0D831", VA = "0xB0D831", Slot = "19")]
	public void COGGFMEOAAK(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000A35")]
	[Address(RVA = "0xB0D865", Offset = "0xB0D865", VA = "0xB0D865", Slot = "7")]
	public void OnPointerExit(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000A36")]
	[Address(RVA = "0xB0D8A5", Offset = "0xB0D8A5", VA = "0xB0D8A5")]
	private void CIHACJELBBF(Vector2 CKJEADCIAHB, bool CFEBAFMIPDK = false)
	{
		int num = 0;
		if ((object)RippleManager.IOJKNNLAIEA() == null)
		{
		}
		Ripple ripple = default;
		if ((object)ripple == null)
		{
		}
		if ((object)((MaskableGraphic)ripple).m_ParentMask != null)
		{
		}
	}

	[Token(Token = "0x6000A37")]
	[Address(RVA = "0xB0D988", Offset = "0xB0D988", VA = "0xB0D988")]
	private void CKDFBLPJDDB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A38")]
	[Address(RVA = "0xB0C2B2", Offset = "0xB0C2B2", VA = "0xB0C2B2")]
	public void ABMAPDJMIMG(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A39")]
	[Address(RVA = "0xB0DBFB", Offset = "0xB0DBFB", VA = "0xB0DBFB")]
	public void EGDIFOACPLB(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A3A")]
	[Address(RVA = "0xB0B75B", Offset = "0xB0B75B", VA = "0xB0B75B")]
	private void MEIGMIIGNNA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
	}

	[Token(Token = "0x6000A3B")]
	[Address(RVA = "0xB0DC07", Offset = "0xB0DC07", VA = "0xB0DC07", Slot = "20")]
	public void OPGKFALMHHD()
	{
	}

	[Token(Token = "0x6000A3C")]
	[Address(RVA = "0xB0E02F", Offset = "0xB0E02F", VA = "0xB0E02F")]
	private void JMOHGNLGFGJ()
	{
		int num = 0;
		bool flag = default;
		Graphic graphic = default;
		if (flag && !flag)
		{
			if (flag)
			{
				return;
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if ((flag ? 1 : 0) >= (false ? 1 : 0))
			{
				goto IL_0034;
			}
			if ((object)graphic != null)
			{
			}
		}
		int num3 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		Graphic graphic2 = default;
		if ((nint)graphic < 0 && (object)graphic2 != null)
		{
		}
		goto IL_0034;
		IL_0034:
		if ((nint)graphic2 > 0)
		{
			int num4 = 0;
		}
		int num5 = 0;
		Graphic graphic3 = default;
		if ((object)graphic3 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A3D")]
	[Address(RVA = "0xB0E74A", Offset = "0xB0E74A", VA = "0xB0E74A")]
	public void BDOAPCCMIGA(Color PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A3E")]
	[Address(RVA = "0xB0E765", Offset = "0xB0E765", VA = "0xB0E765")]
	public bool OOLKAFMFNCH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A3F")]
	[Address(RVA = "0xB0E76E", Offset = "0xB0E76E", VA = "0xB0E76E", Slot = "5")]
	public void OnPointerDown(PointerEventData NAKODJHDHML)
	{
		bool flag = default;
		if (flag)
		{
			int num = 0;
		}
	}

	[Token(Token = "0x6000A40")]
	[Address(RVA = "0xB0E46F", Offset = "0xB0E46F", VA = "0xB0E46F")]
	private void PPGIPJAKEID()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		if ((nint)graphic < 0)
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
				return;
			}
			int num2 = 0;
		}
		Graphic graphic2 = default;
		if ((object)graphic2 == null)
		{
		}
		Graphic graphic3 = default;
		if ((object)graphic3 == null)
		{
		}
		Graphic graphic4 = default;
		if ((object)graphic4 == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool flag2 = default;
		Mask mask = default;
		if (flag2 && (object)mask != null)
		{
		}
	}

	[Token(Token = "0x6000A41")]
	[Address(RVA = "0xB0EA15", Offset = "0xB0EA15", VA = "0xB0EA15")]
	private void IGDGJGKMDFP(int JADBLBPKNMI)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Graphic graphic = default;
			if ((object)graphic == null)
			{
			}
			int num2 = 0;
			if ((nint)graphic > 0)
			{
			}
			Graphic graphic2 = default;
			if ((object)graphic2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6000A42")]
	[Address(RVA = "0xB0EBCF", Offset = "0xB0EBCF", VA = "0xB0EBCF", Slot = "13")]
	public void OnSubmit(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000A43")]
	[Address(RVA = "0xB0EC24", Offset = "0xB0EC24", VA = "0xB0EC24", Slot = "21")]
	public void FGNKMEAGENP()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A44")]
	[Address(RVA = "0xB0EC4B", Offset = "0xB0EC4B", VA = "0xB0EC4B")]
	public void NKNPCBHBFBB(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A45")]
	[Address(RVA = "0xB0EC66", Offset = "0xB0EC66", VA = "0xB0EC66")]
	private void GPMOEGBOMEN(Vector2 CKJEADCIAHB, bool CFEBAFMIPDK = false)
	{
		int num = 0;
		if ((object)RippleManager.HKFIJNPEPFI() == null)
		{
		}
		Ripple ripple = default;
		if ((object)ripple == null)
		{
		}
		if ((object)((MaskableGraphic)ripple).m_ParentMask != null)
		{
		}
	}

	[Token(Token = "0x6000A46")]
	[Address(RVA = "0xB0ED49", Offset = "0xB0ED49", VA = "0xB0ED49", Slot = "22")]
	public void DHHLHBICHBA(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A47")]
	[Address(RVA = "0xB0ED7D", Offset = "0xB0ED7D", VA = "0xB0ED7D")]
	public void NNOGFEDIPGF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A48")]
	[Address(RVA = "0xB0B7FC", Offset = "0xB0B7FC", VA = "0xB0B7FC")]
	public bool AGELHMMDKKB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A49")]
	[Address(RVA = "0xB0ED89", Offset = "0xB0ED89", VA = "0xB0ED89")]
	public void BFCAFEOFOBH()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Graphic graphic = default;
			if ((object)graphic == null)
			{
			}
			if ((object)graphic == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
			Graphic graphic2 = default;
			if ((object)graphic2 != null)
			{
			}
		}
	}

	[Token(Token = "0x6000A4A")]
	[Address(RVA = "0xB0F017", Offset = "0xB0F017", VA = "0xB0F017", Slot = "23")]
	public void EHNPJLEMNCH()
	{
	}

	[Token(Token = "0x6000A4B")]
	[Address(RVA = "0xB0DC2D", Offset = "0xB0DC2D", VA = "0xB0DC2D")]
	private void GINAGAJBOPG()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		Graphic graphic2 = default;
		if ((object)graphic2 == null)
		{
		}
		Graphic graphic3 = default;
		if ((object)graphic3 == null)
		{
		}
		Graphic graphic4 = default;
		if ((object)graphic4 == null)
		{
		}
		int num = 0;
		int num2 = 0;
		Graphic graphic5 = default;
		if ((object)graphic5 == null)
		{
		}
		Graphic graphic6 = default;
		if ((object)graphic6 == null)
		{
		}
		Graphic graphic7 = default;
		if ((object)graphic7 == null)
		{
		}
		Graphic graphic8 = default;
		if ((object)graphic8 == null)
		{
		}
		Graphic graphic9 = default;
		if ((object)graphic9 == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		Graphic graphic10 = default;
		if ((object)graphic10 == null)
		{
		}
		int num5 = 0;
	}

	[Token(Token = "0x6000A4C")]
	[Address(RVA = "0xB0B878", Offset = "0xB0B878", VA = "0xB0B878")]
	private void CODIOEMBIEE(Vector2 CKJEADCIAHB, bool CFEBAFMIPDK = false)
	{
		int num = 0;
		if ((object)RippleManager.FDAAOMDLNBH() == null)
		{
		}
		Ripple ripple = default;
		if ((object)ripple == null)
		{
		}
		if ((object)((MaskableGraphic)ripple).m_ParentMask != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A4D")]
	[Address(RVA = "0xB0F046", Offset = "0xB0F046", VA = "0xB0F046")]
	public bool BIABNKGDHDE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A4E")]
	[Address(RVA = "0xB0B805", Offset = "0xB0B805", VA = "0xB0B805")]
	[DebuggerHidden]
	private IEnumerator NNDDIHIOINJ()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6000A4F")]
	[Address(RVA = "0xB0F04F", Offset = "0xB0F04F", VA = "0xB0F04F")]
	public float LFANBPFMGKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A50")]
	[Address(RVA = "0xB0F057", Offset = "0xB0F057", VA = "0xB0F057", Slot = "24")]
	public void EPHBNCGKIIP(PointerEventData NAKODJHDHML)
	{
		bool flag = default;
		if (flag)
		{
			int num = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A51")]
	[Address(RVA = "0xB0F12B", Offset = "0xB0F12B", VA = "0xB0F12B")]
	public bool IOLMHLGAHFC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A53")]
	[Address(RVA = "0xB0AB0F", Offset = "0xB0AB0F", VA = "0xB0AB0F")]
	private void ICLBNBLCKEN(int JADBLBPKNMI)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Graphic graphic = default;
			if ((object)graphic == null)
			{
			}
			int num2 = 0;
			if ((nint)graphic > 0)
			{
			}
			Graphic graphic2 = default;
			if ((object)graphic2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6000A54")]
	[Address(RVA = "0xB0F140", Offset = "0xB0F140", VA = "0xB0F140", Slot = "6")]
	public void OnPointerUp(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000A55")]
	[Address(RVA = "0xB0F217", Offset = "0xB0F217", VA = "0xB0F217", Slot = "25")]
	public void DENGGCHJFFG(PointerEventData NAKODJHDHML)
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A56")]
	[Address(RVA = "0xB0F410", Offset = "0xB0F410", VA = "0xB0F410")]
	public Mask CIKHKDGFOBG()
	{
		//IL_000d: Expected Obj, but got I4
		//IL_0018: Expected VT, but got Obj
		bool flag = default;
		Graphic graphic = default;
		do
		{
			int num = 0;
		}
		while (!flag || !((Object)0 != graphic));
		Graphic lFMFBFBCEOB = default;
		_0021_00210 val = (_0021_00210)HODMDNLOOOB.CGLNHPKJJIC<T>((MonoBehaviour)lFMFBFBCEOB);
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6000A57")]
	[Address(RVA = "0xB0F4FA", Offset = "0xB0F4FA", VA = "0xB0F4FA")]
	public bool CIKEKKAHIPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A59")]
	[Address(RVA = "0xB0D457", Offset = "0xB0D457", VA = "0xB0D457")]
	private void PEMDBAEAMKH()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		if ((nint)graphic > 0)
		{
			Graphic graphic2 = default;
			if ((object)graphic2 == null)
			{
			}
			Graphic graphic3 = default;
			if ((object)graphic3 == null)
			{
			}
			Graphic graphic4 = default;
			if ((object)graphic4 == null)
			{
			}
			int num = 0;
			int num2 = 0;
			Graphic graphic5 = default;
			if ((object)graphic5 != null)
			{
			}
		}
		RectMask2D rectMask2D = default;
		if ((object)rectMask2D == null)
		{
		}
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6000A5A")]
	[Address(RVA = "0xB0F03E", Offset = "0xB0F03E", VA = "0xB0F03E")]
	public int FCCGLMNNFHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A5B")]
	[Address(RVA = "0xB0F1A4", Offset = "0xB0F1A4", VA = "0xB0F1A4")]
	[DebuggerHidden]
	private IEnumerator GEFFOAKIECI()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000A5C")]
	[Address(RVA = "0xB0A685", Offset = "0xB0A685", VA = "0xB0A685")]
	public void RefreshSettings()
	{
	}

	[Token(Token = "0x6000A5D")]
	[Address(RVA = "0xB0CC6C", Offset = "0xB0CC6C", VA = "0xB0CC6C")]
	private void FNEHFIMHADM()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		if ((nint)graphic < 0)
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
				return;
			}
		}
		Graphic graphic2 = default;
		if ((object)graphic2 == null)
		{
		}
		Graphic graphic3 = default;
		if ((object)graphic3 == null)
		{
		}
		Graphic graphic4 = default;
		if ((object)graphic4 == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		bool flag2 = default;
		if (flag2)
		{
			Mask mask = default;
			if ((object)mask == null)
			{
			}
			int num6 = 0;
		}
	}

	[Token(Token = "0x6000A5E")]
	[Address(RVA = "0xB0F532", Offset = "0xB0F532", VA = "0xB0F532")]
	public void RefreshTransparencySettings()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A60")]
	[Address(RVA = "0xB0F70F", Offset = "0xB0F70F", VA = "0xB0F70F")]
	private void IFJGPKAJFFO()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		Graphic graphic2 = default;
		if ((object)graphic2 == null)
		{
		}
		Graphic graphic3 = default;
		if ((object)graphic3 == null)
		{
		}
		Graphic graphic4 = default;
		if ((object)graphic4 == null)
		{
		}
		int num = 0;
		int num2 = 0;
		Graphic graphic5 = default;
		if ((object)graphic5 == null)
		{
		}
		Graphic graphic6 = default;
		if ((object)graphic6 == null)
		{
		}
		Graphic graphic7 = default;
		if ((object)graphic7 == null)
		{
		}
		Graphic graphic8 = default;
		if ((object)graphic8 == null)
		{
		}
		Graphic graphic9 = default;
		if ((object)graphic9 == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		Graphic graphic10 = default;
		if ((object)graphic10 == null)
		{
		}
		int num5 = 0;
	}

	[Token(Token = "0x6000A61")]
	[Address(RVA = "0xB0FB09", Offset = "0xB0FB09", VA = "0xB0FB09", Slot = "26")]
	public void MJHKELJFNEG(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A62")]
	[Address(RVA = "0xB0C531", Offset = "0xB0C531", VA = "0xB0C531", Slot = "27")]
	public RippleData FGBFHBHDKEN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A63")]
	[Address(RVA = "0xB0FB5E", Offset = "0xB0FB5E", VA = "0xB0FB5E")]
	public void KBIEMJMCLIP(Color PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A64")]
	[Address(RVA = "0xB0FBC4", Offset = "0xB0FBC4", VA = "0xB0FBC4")]
	private void EBGAALOGOAJ(Vector2 CKJEADCIAHB, bool CFEBAFMIPDK = false)
	{
		int num = 0;
		if ((object)RippleManager.CBFPAIHAJNB() == null)
		{
		}
		Ripple ripple = default;
		if ((object)ripple == null)
		{
		}
		if ((object)((MaskableGraphic)ripple).m_ParentMask != null)
		{
		}
	}

	[Token(Token = "0x6000A65")]
	[Address(RVA = "0xB0B963", Offset = "0xB0B963", VA = "0xB0B963")]
	private void BFPOGJJKEBE(int JADBLBPKNMI)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Graphic graphic = default;
			if ((object)graphic == null)
			{
			}
			int num2 = 0;
			if ((nint)graphic > 0)
			{
			}
			Graphic graphic2 = default;
			if ((object)graphic2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6000A66")]
	[Address(RVA = "0xB0D1BC", Offset = "0xB0D1BC", VA = "0xB0D1BC")]
	public void KFLANJANOJG()
	{
	}

	[Token(Token = "0x6000A68")]
	[Address(RVA = "0xB0FCF2", Offset = "0xB0FCF2", VA = "0xB0FCF2")]
	public void AIKJLHNKPFI(bool HNBDBCBECCL = true)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A69")]
	[Address(RVA = "0xB0E848", Offset = "0xB0E848", VA = "0xB0E848")]
	private void DFNGOKBNGKA(Vector2 CKJEADCIAHB, bool CFEBAFMIPDK = false)
	{
		int num = 0;
		if ((object)RippleManager.CKCJMDCMBGB == null)
		{
		}
		Ripple ripple = default;
		if ((object)ripple == null)
		{
		}
		if ((object)((MaskableGraphic)ripple).m_ParentMask != null)
		{
		}
	}

	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0xB0FE6C", Offset = "0xB0FE6C", VA = "0xB0FE6C")]
	public void GLCIGBEEBOI(Color GIPDFNNJJJA, bool KDMPDHLDEGL = true)
	{
		int num = 0;
		int num2 = 0;
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		int num3 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num4 = 0;
		Graphic graphic2 = default;
		if ((object)graphic2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A6B")]
	[Address(RVA = "0xB10197", Offset = "0xB10197", VA = "0xB10197")]
	public void MBHJHEEDBBI(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A6C")]
	[Address(RVA = "0xB101C3", Offset = "0xB101C3", VA = "0xB101C3")]
	public void CCFJELJFMGG(Color GIPDFNNJJJA, bool KDMPDHLDEGL = true)
	{
		int num = 0;
		int num2 = 0;
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		int num3 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num4 = 0;
		Graphic graphic2 = default;
		if ((object)graphic2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A6F")]
	[Address(RVA = "0xB104FA", Offset = "0xB104FA", VA = "0xB104FA")]
	public void KHLEMOOHJFB(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A70")]
	[Address(RVA = "0xB10522", Offset = "0xB10522", VA = "0xB10522")]
	public void NDDGADPJOKH(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A72")]
	[Address(RVA = "0xB10572", Offset = "0xB10572", VA = "0xB10572", Slot = "28")]
	public void OFJAFAMGLOD()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A73")]
	[Address(RVA = "0xB10599", Offset = "0xB10599", VA = "0xB10599")]
	public bool AIPJMHIEDDH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A75")]
	[Address(RVA = "0xB105A2", Offset = "0xB105A2", VA = "0xB105A2", Slot = "29")]
	public void KILALPLODAA(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A76")]
	[Address(RVA = "0xB105F7", Offset = "0xB105F7", VA = "0xB105F7")]
	public void FHEHJBFCEHC(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0xB106A9", Offset = "0xB106A9", VA = "0xB106A9", Slot = "30")]
	public void ADLLBMIGFFI(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000A79")]
	[Address(RVA = "0xB106E9", Offset = "0xB106E9", VA = "0xB106E9", Slot = "31")]
	public void OKBDIJMKPGM(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000A7A")]
	[Address(RVA = "0xB10729", Offset = "0xB10729", VA = "0xB10729")]
	public void EILFBEMPBHO(bool HNBDBCBECCL = true)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A7B")]
	[Address(RVA = "0xB108C7", Offset = "0xB108C7", VA = "0xB108C7")]
	public void EKBKPGIMDKP(IBFOBEPOCFC PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A7E")]
	[Address(RVA = "0xB108EB", Offset = "0xB108EB", VA = "0xB108EB")]
	private void LNGJHIJFEJA()
	{
		int num = 0;
		bool flag = default;
		Graphic graphic = default;
		if (flag && !flag)
		{
			if (!flag)
			{
				return;
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if ((flag ? 1 : 0) >= (true ? 1 : 0))
			{
				goto IL_0034;
			}
			if ((object)graphic != null)
			{
			}
		}
		int num3 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		Graphic graphic2 = default;
		if ((nint)graphic < 0 && (object)graphic2 != null)
		{
		}
		goto IL_0034;
		IL_0034:
		if ((nint)graphic2 > 0)
		{
			int num4 = 0;
		}
		int num5 = 0;
		Graphic graphic3 = default;
		if ((object)graphic3 != null)
		{
		}
	}

	[Token(Token = "0x6000A7F")]
	[Address(RVA = "0xB0F256", Offset = "0xB0F256", VA = "0xB0F256")]
	private void EIKHDNBAOKJ(int JADBLBPKNMI)
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Graphic graphic = default;
			if ((object)graphic == null)
			{
			}
			int num2 = 0;
			if ((nint)graphic > 0)
			{
			}
			Graphic graphic2 = default;
			if ((object)graphic2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			int num3 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6000A80")]
	[Address(RVA = "0xB10D1B", Offset = "0xB10D1B", VA = "0xB10D1B")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A81")]
	[Address(RVA = "0xB10F7E", Offset = "0xB10F7E", VA = "0xB10F7E", Slot = "32")]
	public void CCLINNJDGBA(PointerEventData NAKODJHDHML)
	{
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A82")]
	[Address(RVA = "0xB11053", Offset = "0xB11053", VA = "0xB11053")]
	public void LJBCNLGEKBI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A83")]
	[Address(RVA = "0xB0F00F", Offset = "0xB0F00F", VA = "0xB0F00F")]
	public IBFOBEPOCFC IBOKNMLDMCK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A85")]
	[Address(RVA = "0xB0B3C8", Offset = "0xB0B3C8", VA = "0xB0B3C8")]
	private void PNDJKIBPDLI()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		if ((nint)graphic > 0)
		{
			Graphic graphic2 = default;
			if ((object)graphic2 == null)
			{
			}
			Graphic graphic3 = default;
			if ((object)graphic3 == null)
			{
			}
			Graphic graphic4 = default;
			if ((object)graphic4 == null)
			{
			}
			int num = 0;
			int num2 = 0;
			Graphic graphic5 = default;
			if ((object)graphic5 != null)
			{
			}
		}
		RectMask2D rectMask2D = default;
		if ((object)rectMask2D != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000A86")]
	[Address(RVA = "0xB11088", Offset = "0xB11088", VA = "0xB11088")]
	public void PHNNPHFHMKO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A8A")]
	[Address(RVA = "0xB110A8", Offset = "0xB110A8", VA = "0xB110A8")]
	public bool HPMPNFDGNKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A8B")]
	[Address(RVA = "0xB0C539", Offset = "0xB0C539", VA = "0xB0C539")]
	private void CAMJNHBKBEE()
	{
		Graphic graphic = default;
		if ((object)graphic == null)
		{
		}
		if ((nint)graphic < 0)
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
				return;
			}
		}
		Graphic graphic2 = default;
		if ((object)graphic2 == null)
		{
		}
		Graphic graphic3 = default;
		if ((object)graphic3 == null)
		{
		}
		Graphic graphic4 = default;
		if ((object)graphic4 == null)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag2 = default;
		Mask mask = default;
		if (flag2 && (object)mask != null)
		{
		}
	}

	[Token(Token = "0x6000A8C")]
	[Address(RVA = "0xB110B1", Offset = "0xB110B1", VA = "0xB110B1", Slot = "9")]
	public void OnDestroyRipple()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A8E")]
	[Address(RVA = "0xB110DF", Offset = "0xB110DF", VA = "0xB110DF")]
	public void KIPBFMGDHMB(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A8F")]
	[Address(RVA = "0xB110EB", Offset = "0xB110EB", VA = "0xB110EB")]
	public bool DHOGMPJMKLA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A91")]
	[Address(RVA = "0xB110F4", Offset = "0xB110F4", VA = "0xB110F4")]
	public void CFLHJCCNGFH(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A92")]
	[Address(RVA = "0xB11100", Offset = "0xB11100", VA = "0xB11100")]
	public void HJIKFENCCNH(IBFOBEPOCFC PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000A93")]
	[Address(RVA = "0xB1110C", Offset = "0xB1110C", VA = "0xB1110C", Slot = "12")]
	public void OnDeselect(BaseEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6000A95")]
	[Address(RVA = "0xB11154", Offset = "0xB11154", VA = "0xB11154", Slot = "11")]
	public void OnSelect(BaseEventData NAKODJHDHML)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A96")]
	[Address(RVA = "0xB11188", Offset = "0xB11188", VA = "0xB11188")]
	public Graphic HBPLPJPMLAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
