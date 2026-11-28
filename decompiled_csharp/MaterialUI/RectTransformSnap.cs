using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x2000091")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
public class RectTransformSnap : MonoBehaviour, ILayoutElement, ILayoutSelfController, ILayoutController
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000322")]
	[SerializeField]
	private RectTransform m_RectTransform;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000323")]
	[SerializeField]
	private RectTransform m_SourceRectTransform;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000324")]
	[SerializeField]
	private Vector2 m_Padding;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000325")]
	[SerializeField]
	private Vector2 m_Offset;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000326")]
	[SerializeField]
	private bool m_ValuesArePercentage;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000327")]
	[SerializeField]
	private Vector2 m_PaddingPercent;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000328")]
	[SerializeField]
	private Vector2 m_OffsetPercent;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000329")]
	[SerializeField]
	private bool m_SnapEveryFrame;

	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x400032A")]
	[SerializeField]
	private bool m_SnapWidth;

	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x400032B")]
	[SerializeField]
	private bool m_SnapHeight;

	[FieldOffset(Offset = "0x3B")]
	[Token(Token = "0x400032C")]
	[SerializeField]
	private bool m_SnapPositionX;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400032D")]
	[SerializeField]
	private bool m_SnapPositionY;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400032E")]
	private Rect GPKBAMAONGL;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400032F")]
	private Rect BBDNGIAPJNF;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000330")]
	private DrivenRectTransformTracker HBNFCKLKFBP;

	[Token(Token = "0x1700009C")]
	public RectTransform NONFPINJOEI
	{
		[Token(Token = "0x60009B3")]
		[Address(RVA = "0xCF19E2", Offset = "0xCF19E2", VA = "0xCF19E2")]
		get
		{
			bool flag = default;
			Transform transform = default;
			while (true)
			{
				int num = 0;
				if (flag)
				{
				}
				if ((object)transform != null)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x1700009D")]
	public RectTransform GFFOGBHDECB
	{
		[Token(Token = "0x6000986")]
		[Address(RVA = "0xCF1B2C", Offset = "0xCF1B2C", VA = "0xCF1B2C")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600099A")]
		[Address(RVA = "0xCF2C9C", Offset = "0xCF2C9C", VA = "0xCF2C9C")]
		set
		{
		}
	}

	[Token(Token = "0x1700009E")]
	public Vector2 GFBPNAEAHFD
	{
		[Token(Token = "0x60009DF")]
		[Address(RVA = "0xCF440B", Offset = "0xCF440B", VA = "0xCF440B")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60009C8")]
		[Address(RVA = "0xCF3C24", Offset = "0xCF3C24", VA = "0xCF3C24")]
		set
		{
		}
	}

	[Token(Token = "0x1700009F")]
	public Vector2 AFMOGDDKMIN
	{
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0xCF38FD", Offset = "0xCF38FD", VA = "0xCF38FD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60009E5")]
		[Address(RVA = "0xCF464B", Offset = "0xCF464B", VA = "0xCF464B")]
		set
		{
		}
	}

	[Token(Token = "0x170000A0")]
	public bool JLKLODCJOGE
	{
		[Token(Token = "0x60009B8")]
		[Address(RVA = "0xCF333D", Offset = "0xCF333D", VA = "0xCF333D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600099F")]
		[Address(RVA = "0xCF2D08", Offset = "0xCF2D08", VA = "0xCF2D08")]
		set
		{
		}
	}

	[Token(Token = "0x170000A1")]
	public Vector2 GPPPAHIEIAG
	{
		[Token(Token = "0x600098A")]
		[Address(RVA = "0xCF1DA4", Offset = "0xCF1DA4", VA = "0xCF1DA4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60009BA")]
		[Address(RVA = "0xCF38D1", Offset = "0xCF38D1", VA = "0xCF38D1")]
		set
		{
		}
	}

	[Token(Token = "0x170000A2")]
	public Vector2 DLCDNOIMBCA
	{
		[Token(Token = "0x60009E4")]
		[Address(RVA = "0xCF4637", Offset = "0xCF4637", VA = "0xCF4637")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60009AD")]
		[Address(RVA = "0xCF3259", Offset = "0xCF3259", VA = "0xCF3259")]
		set
		{
		}
	}

	[Token(Token = "0x170000A3")]
	public bool BLMEFNEJCCK
	{
		[Token(Token = "0x600098F")]
		[Address(RVA = "0xCF1E70", Offset = "0xCF1E70", VA = "0xCF1E70")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60009EE")]
		[Address(RVA = "0xCF4730", Offset = "0xCF4730", VA = "0xCF4730")]
		set
		{
		}
	}

	[Token(Token = "0x170000A4")]
	public bool IMBOJNBNHGM
	{
		[Token(Token = "0x60009CC")]
		[Address(RVA = "0xCF3CD4", Offset = "0xCF3CD4", VA = "0xCF3CD4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000997")]
		[Address(RVA = "0xCF2A8C", Offset = "0xCF2A8C", VA = "0xCF2A8C")]
		set
		{
		}
	}

	[Token(Token = "0x170000A5")]
	public bool KEBDELLPPEB
	{
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0xCF2FAD", Offset = "0xCF2FAD", VA = "0xCF2FAD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000994")]
		[Address(RVA = "0xCF20E7", Offset = "0xCF20E7", VA = "0xCF20E7")]
		set
		{
		}
	}

	[Token(Token = "0x170000A6")]
	public bool FLOKOJDBPDN
	{
		[Token(Token = "0x60009B4")]
		[Address(RVA = "0xCF32F8", Offset = "0xCF32F8", VA = "0xCF32F8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60009E8")]
		[Address(RVA = "0xCF46A4", Offset = "0xCF46A4", VA = "0xCF46A4")]
		set
		{
		}
	}

	[Token(Token = "0x170000A7")]
	public bool CHNOKGBEDAA
	{
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0xCF2FA4", Offset = "0xCF2FA4", VA = "0xCF2FA4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60009F5")]
		[Address(RVA = "0xCF47DE", Offset = "0xCF47DE", VA = "0xCF47DE")]
		set
		{
		}
	}

	[Token(Token = "0x170000A8")]
	public float OIBANHBLLBM
	{
		[Token(Token = "0x60009DD")]
		[Address(RVA = "0xCF43FD", Offset = "0xCF43FD", VA = "0xCF43FD", Slot = "6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000A9")]
	public float KBNMBCAFGDO
	{
		[Token(Token = "0x60009F1")]
		[Address(RVA = "0xCF4777", Offset = "0xCF4777", VA = "0xCF4777", Slot = "7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000AA")]
	public float EEKLFALBKOG
	{
		[Token(Token = "0x60009BE")]
		[Address(RVA = "0xCF396F", Offset = "0xCF396F", VA = "0xCF396F", Slot = "8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000AB")]
	public float KPMCBLPJCAG
	{
		[Token(Token = "0x60009F9")]
		[Address(RVA = "0xCF49FF", Offset = "0xCF49FF", VA = "0xCF49FF", Slot = "9")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000AC")]
	public float IBGMCGPECGG
	{
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0xCF3299", Offset = "0xCF3299", VA = "0xCF3299", Slot = "10")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000AD")]
	public float KEJHBKBIAND
	{
		[Token(Token = "0x60009E7")]
		[Address(RVA = "0xCF469F", Offset = "0xCF469F", VA = "0xCF469F", Slot = "11")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000AE")]
	public int IPFDMLHBOBE
	{
		[Token(Token = "0x6000993")]
		[Address(RVA = "0xCF20E4", Offset = "0xCF20E4", VA = "0xCF20E4", Slot = "12")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x6000985")]
	[Address(RVA = "0xCF1749", Offset = "0xCF1749", VA = "0xCF1749", Slot = "15")]
	public void NHIAKLBJEFB()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[Token(Token = "0x6000987")]
	[Address(RVA = "0xCF1B34", Offset = "0xCF1B34", VA = "0xCF1B34", Slot = "16")]
	public void LPLAHKPKFFA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000988")]
	[Address(RVA = "0xCF1CF8", Offset = "0xCF1CF8", VA = "0xCF1CF8")]
	public bool DPJEAOJNHDC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000989")]
	[Address(RVA = "0xCF1D01", Offset = "0xCF1D01", VA = "0xCF1D01")]
	public void ONMMACMDKHJ(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600098B")]
	[Address(RVA = "0xCF1DB8", Offset = "0xCF1DB8", VA = "0xCF1DB8", Slot = "17")]
	public int OODHMDFIKNB()
	{
		int num = 0;
		return num + 1;
	}

	[SpecialName]
	[Token(Token = "0x600098C")]
	[Address(RVA = "0xCF1DBC", Offset = "0xCF1DBC", VA = "0xCF1DBC")]
	public void ALNHPBIEOCA(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600098D")]
	[Address(RVA = "0xCF1E5F", Offset = "0xCF1E5F", VA = "0xCF1E5F")]
	public bool NNGLLLKHAGA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600098E")]
	[Address(RVA = "0xCF1E68", Offset = "0xCF1E68", VA = "0xCF1E68")]
	public RectTransform APAHMAFGMKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000990")]
	[Address(RVA = "0xCF1E79", Offset = "0xCF1E79", VA = "0xCF1E79")]
	public RectTransform HGABDLMJPOB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000991")]
	[Address(RVA = "0xCF1E81", Offset = "0xCF1E81", VA = "0xCF1E81", Slot = "18")]
	public void CPFLJFMMBDG()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000992")]
	[Address(RVA = "0xCF2045", Offset = "0xCF2045", VA = "0xCF2045")]
	public void PCJKKOEDNJM(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000995")]
	[Address(RVA = "0xCF210F", Offset = "0xCF210F", VA = "0xCF210F")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6000996")]
	[Address(RVA = "0xCF2130", Offset = "0xCF2130", VA = "0xCF2130")]
	private void LateUpdate()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Vector3 vector2 = default;
			Vector2 vector = vector2;
			bool flag2 = default;
			if (flag2)
			{
				SetLayoutHorizontal();
			}
		}
	}

	[Token(Token = "0x6000998")]
	[Address(RVA = "0xCF2AB4", Offset = "0xCF2AB4", VA = "0xCF2AB4", Slot = "19")]
	public void LNFDIDLJKJO()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[Token(Token = "0x6000999")]
	[Address(RVA = "0xCF26D4", Offset = "0xCF26D4", VA = "0xCF26D4", Slot = "5")]
	public void CalculateLayoutInputVertical()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x600099B")]
	[Address(RVA = "0xCF2CC4", Offset = "0xCF2CC4", VA = "0xCF2CC4", Slot = "20")]
	public float FFGCEPILJEP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600099C")]
	[Address(RVA = "0xCF2CD7", Offset = "0xCF2CD7", VA = "0xCF2CD7")]
	public void NJODOJOGMKF(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x600099D")]
	[Address(RVA = "0xCF230F", Offset = "0xCF230F", VA = "0xCF230F", Slot = "4")]
	public void CalculateLayoutInputHorizontal()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x600099E")]
	[Address(RVA = "0xCF2CFF", Offset = "0xCF2CFF", VA = "0xCF2CFF")]
	public bool FIFILPIOBGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009A0")]
	[Address(RVA = "0xCF2D30", Offset = "0xCF2D30", VA = "0xCF2D30")]
	public void GOBGIJJPNKG(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009A1")]
	[Address(RVA = "0xCF2D58", Offset = "0xCF2D58", VA = "0xCF2D58", Slot = "21")]
	public void MNHOJHIIBGA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num4 = 0;
			int num5 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[Token(Token = "0x60009A2")]
	[Address(RVA = "0xCF2F59", Offset = "0xCF2F59", VA = "0xCF2F59")]
	private void KJOIACFADKK()
	{
	}

	[SpecialName]
	[Token(Token = "0x60009A3")]
	[Address(RVA = "0xCF2F7A", Offset = "0xCF2F7A", VA = "0xCF2F7A", Slot = "22")]
	public float NNJGDKFHKEH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009A6")]
	[Address(RVA = "0xCF2FB6", Offset = "0xCF2FB6", VA = "0xCF2FB6")]
	public RectTransform HMJNOPMBPMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60009A7")]
	[Address(RVA = "0xCF2FBE", Offset = "0xCF2FBE", VA = "0xCF2FBE")]
	private void EFEBEOPNHEJ()
	{
	}

	[SpecialName]
	[Token(Token = "0x60009A8")]
	[Address(RVA = "0xCF2FDF", Offset = "0xCF2FDF", VA = "0xCF2FDF")]
	public void FLFGBPADAMA(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009A9")]
	[Address(RVA = "0xCF3007", Offset = "0xCF3007", VA = "0xCF3007", Slot = "23")]
	public void PHOGEDGHACI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009AA")]
	[Address(RVA = "0xCF31FB", Offset = "0xCF31FB", VA = "0xCF31FB")]
	public void GMJKNOPAEKI(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009AB")]
	[Address(RVA = "0xCF3223", Offset = "0xCF3223", VA = "0xCF3223")]
	private void OnDisable()
	{
	}

	[SpecialName]
	[Token(Token = "0x60009AC")]
	[Address(RVA = "0xCF1A87", Offset = "0xCF1A87", VA = "0xCF1A87")]
	public RectTransform BGAOOAIDJPP()
	{
		bool flag = default;
		Transform transform = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
			}
			if ((object)transform != null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009AE")]
	[Address(RVA = "0xCF3285", Offset = "0xCF3285", VA = "0xCF3285")]
	public Vector2 MBKNHIJFPIH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009B0")]
	[Address(RVA = "0xCF32C3", Offset = "0xCF32C3", VA = "0xCF32C3")]
	public bool NLIGCGLIJOE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60009B1")]
	[Address(RVA = "0xCF206D", Offset = "0xCF206D", VA = "0xCF206D")]
	public void SetLayoutDirty()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x60009B2")]
	[Address(RVA = "0xCF32CC", Offset = "0xCF32CC", VA = "0xCF32CC")]
	public void GFJJBNEOCMJ(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009B5")]
	[Address(RVA = "0xCF3301", Offset = "0xCF3301", VA = "0xCF3301")]
	public void NIOLMHNHPIM(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009B6")]
	[Address(RVA = "0xCF3329", Offset = "0xCF3329", VA = "0xCF3329")]
	public RectTransform PMLKPIOHCEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009B7")]
	[Address(RVA = "0xCF3331", Offset = "0xCF3331", VA = "0xCF3331")]
	public void HIKELELBGDB(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009B9")]
	[Address(RVA = "0xCF3346", Offset = "0xCF3346", VA = "0xCF3346")]
	private void IBNIEKKBMPO()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Vector3 vector2 = default;
			Vector2 vector = vector2;
			bool flag2 = default;
			if (flag2)
			{
				SetLayoutHorizontal();
			}
		}
	}

	[Token(Token = "0x60009BC")]
	[Address(RVA = "0xCF3911", Offset = "0xCF3911", VA = "0xCF3911")]
	private void MBDGJEIOIMP()
	{
	}

	[SpecialName]
	[Token(Token = "0x60009BD")]
	[Address(RVA = "0xCF3947", Offset = "0xCF3947", VA = "0xCF3947")]
	public void FMHGAIADFHL(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009BF")]
	[Address(RVA = "0xCF3974", Offset = "0xCF3974", VA = "0xCF3974", Slot = "24")]
	public void KHGHKKGIDOE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009C0")]
	[Address(RVA = "0xCF3B60", Offset = "0xCF3B60", VA = "0xCF3B60")]
	public void BEOJAKHAKLB(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009C1")]
	[Address(RVA = "0xCF3B88", Offset = "0xCF3B88", VA = "0xCF3B88")]
	public Vector2 MJNDPBAJOID()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009C2")]
	[Address(RVA = "0xCF3B9C", Offset = "0xCF3B9C", VA = "0xCF3B9C")]
	public bool MKODMECIHMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009C3")]
	[Address(RVA = "0xCF3BA5", Offset = "0xCF3BA5", VA = "0xCF3BA5")]
	public void AICKJJMGKLM(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009C4")]
	[Address(RVA = "0xCF3BD1", Offset = "0xCF3BD1", VA = "0xCF3BD1")]
	public void NOGLOBIGLIH(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009C5")]
	[Address(RVA = "0xCF3BFD", Offset = "0xCF3BFD", VA = "0xCF3BFD")]
	public Vector2 LONGPFHELJD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009C6")]
	[Address(RVA = "0xCF3C11", Offset = "0xCF3C11", VA = "0xCF3C11", Slot = "25")]
	public float FCFINNJNCHH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60009C7")]
	[Address(RVA = "0xCF1DE8", Offset = "0xCF1DE8", VA = "0xCF1DE8")]
	public void GMJHKIKJANM()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x60009C9")]
	[Address(RVA = "0xCF193D", Offset = "0xCF193D", VA = "0xCF193D")]
	public RectTransform HBKPCKMFGIB()
	{
		bool flag = default;
		Transform transform = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
			}
			if ((object)transform != null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60009CA")]
	[Address(RVA = "0xCF3C50", Offset = "0xCF3C50", VA = "0xCF3C50")]
	public RectTransformSnap()
	{
		int num = 0;
	}

	[Token(Token = "0x60009CB")]
	[Address(RVA = "0xCF3CB3", Offset = "0xCF3CB3", VA = "0xCF3CB3")]
	private void Awake()
	{
	}

	[Token(Token = "0x60009CD")]
	[Address(RVA = "0xCF3CDD", Offset = "0xCF3CDD", VA = "0xCF3CDD", Slot = "26")]
	public void JACPGGDOFJB()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num4 = 0;
			int num5 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009CE")]
	[Address(RVA = "0xCF3EEA", Offset = "0xCF3EEA", VA = "0xCF3EEA")]
	public void PJFEANJHAEI(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009CF")]
	[Address(RVA = "0xCF3F12", Offset = "0xCF3F12", VA = "0xCF3F12", Slot = "27")]
	public float LECLMHLEBPI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60009D0")]
	[Address(RVA = "0xCF24D3", Offset = "0xCF24D3", VA = "0xCF24D3", Slot = "13")]
	public void SetLayoutHorizontal()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			int num3 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num4 = 0;
			int num5 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009D1")]
	[Address(RVA = "0xCF3F25", Offset = "0xCF3F25", VA = "0xCF3F25", Slot = "28")]
	public int KNMPGDOKIKL()
	{
		return 0;
	}

	[Token(Token = "0x60009D2")]
	[Address(RVA = "0xCF36E9", Offset = "0xCF36E9", VA = "0xCF36E9", Slot = "29")]
	public void OLPGJCCANKF()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009D3")]
	[Address(RVA = "0xCF3F28", Offset = "0xCF3F28", VA = "0xCF3F28")]
	public void JLNHCDNIEAG(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009D4")]
	[Address(RVA = "0xCF3F54", Offset = "0xCF3F54", VA = "0xCF3F54")]
	public bool DDBMLAIJPEC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60009D5")]
	[Address(RVA = "0xCF3F5D", Offset = "0xCF3F5D", VA = "0xCF3F5D")]
	private void CGJGAHLJPLB()
	{
	}

	[SpecialName]
	[Token(Token = "0x60009D6")]
	[Address(RVA = "0xCF3F7E", Offset = "0xCF3F7E", VA = "0xCF3F7E")]
	public bool ECIKBFLLGAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009D7")]
	[Address(RVA = "0xCF3F87", Offset = "0xCF3F87", VA = "0xCF3F87")]
	public void FBBDIFOJPHG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009D8")]
	[Address(RVA = "0xCF3FAF", Offset = "0xCF3FAF", VA = "0xCF3FAF", Slot = "30")]
	public int GDDKHNEOGGO()
	{
		return 0;
	}

	[SpecialName]
	[Token(Token = "0x60009D9")]
	[Address(RVA = "0xCF3FB2", Offset = "0xCF3FB2", VA = "0xCF3FB2")]
	public void KNFMLOFJNBK(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009DA")]
	[Address(RVA = "0xCF3FDA", Offset = "0xCF3FDA", VA = "0xCF3FDA")]
	private void HJLLNGFFEOC()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			Vector3 vector2 = default;
			Vector2 vector = vector2;
			bool flag2 = default;
			if (flag2)
			{
				DNLIOLKAGLM();
			}
		}
	}

	[Token(Token = "0x60009DB")]
	[Address(RVA = "0xCF43B4", Offset = "0xCF43B4", VA = "0xCF43B4")]
	private void PFDICLDDDLL()
	{
	}

	[SpecialName]
	[Token(Token = "0x60009DC")]
	[Address(RVA = "0xCF43D5", Offset = "0xCF43D5", VA = "0xCF43D5")]
	public void CMNHCEPCJFC(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009DE")]
	[Address(RVA = "0xCF4402", Offset = "0xCF4402", VA = "0xCF4402")]
	public bool OMCEFGHNPOM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60009E0")]
	[Address(RVA = "0xCF441F", Offset = "0xCF441F", VA = "0xCF441F", Slot = "31")]
	public void PCCCKOCECAA()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x60009E1")]
	[Address(RVA = "0xCF45E3", Offset = "0xCF45E3", VA = "0xCF45E3")]
	public void JONHBFGCKMM(Vector2 PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009E2")]
	[Address(RVA = "0xCF2898", Offset = "0xCF2898", VA = "0xCF2898", Slot = "14")]
	public void SetLayoutVertical()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num3 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009E3")]
	[Address(RVA = "0xCF460F", Offset = "0xCF460F", VA = "0xCF460F")]
	public void KBAACOLAIFG(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009E6")]
	[Address(RVA = "0xCF4677", Offset = "0xCF4677", VA = "0xCF4677")]
	public void AMONAMPOEIL(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009E9")]
	[Address(RVA = "0xCF46CC", Offset = "0xCF46CC", VA = "0xCF46CC")]
	private void OnEnable()
	{
	}

	[SpecialName]
	[Token(Token = "0x60009EA")]
	[Address(RVA = "0xCF46ED", Offset = "0xCF46ED", VA = "0xCF46ED")]
	public Vector2 KODNBAJEEJF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009EB")]
	[Address(RVA = "0xCF4701", Offset = "0xCF4701", VA = "0xCF4701")]
	public bool POAMIHHBPBM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009EC")]
	[Address(RVA = "0xCF470A", Offset = "0xCF470A", VA = "0xCF470A", Slot = "32")]
	public float JMNMIIICLCJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009ED")]
	[Address(RVA = "0xCF471D", Offset = "0xCF471D", VA = "0xCF471D", Slot = "33")]
	public float EDHNIGLLLLP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009EF")]
	[Address(RVA = "0xCF473C", Offset = "0xCF473C", VA = "0xCF473C")]
	public void BKHMGMCJHCF(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60009F0")]
	[Address(RVA = "0xCF4764", Offset = "0xCF4764", VA = "0xCF4764", Slot = "34")]
	public float DNNFBOPDJGG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009F2")]
	[Address(RVA = "0xCF47A1", Offset = "0xCF47A1", VA = "0xCF47A1", Slot = "35")]
	public float PIJMABIKKBB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009F3")]
	[Address(RVA = "0xCF47CB", Offset = "0xCF47CB", VA = "0xCF47CB", Slot = "36")]
	public float GELMDNNIHAJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60009F4")]
	[Address(RVA = "0xCF3525", Offset = "0xCF3525", VA = "0xCF3525", Slot = "37")]
	public void MINNPOBOBBP()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x60009F6")]
	[Address(RVA = "0xCF4806", Offset = "0xCF4806", VA = "0xCF4806")]
	public void KIFLBJMBGGN(Vector2 PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009F7")]
	[Address(RVA = "0xCF4832", Offset = "0xCF4832", VA = "0xCF4832", Slot = "38")]
	public void JDKBOJCILGK()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x60009F8")]
	[Address(RVA = "0xCF49F6", Offset = "0xCF49F6", VA = "0xCF49F6")]
	public bool BFLBEPFJILK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009FA")]
	[Address(RVA = "0xCF4A04", Offset = "0xCF4A04", VA = "0xCF4A04")]
	public void FLKGOJKJFKL(RectTransform PIABGLFGICC)
	{
	}

	[Token(Token = "0x60009FB")]
	[Address(RVA = "0xCF4A2C", Offset = "0xCF4A2C", VA = "0xCF4A2C")]
	private void MHOGJHMEIFF()
	{
	}

	[Token(Token = "0x60009FC")]
	[Address(RVA = "0xCF41B9", Offset = "0xCF41B9", VA = "0xCF41B9", Slot = "39")]
	public void DNLIOLKAGLM()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num3 = 0;
			int num4 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num5 = 0;
			int num6 = 0;
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60009FD")]
	[Address(RVA = "0xCF4A62", Offset = "0xCF4A62", VA = "0xCF4A62", Slot = "40")]
	public float GAJFIGGNMLF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009FE")]
	[Address(RVA = "0xCF4A75", Offset = "0xCF4A75", VA = "0xCF4A75", Slot = "41")]
	public float KMOEOIDMJGI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60009FF")]
	[Address(RVA = "0xCF4A88", Offset = "0xCF4A88", VA = "0xCF4A88", Slot = "42")]
	public float JOLNIKIGMHP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A00")]
	[Address(RVA = "0xCF4AB2", Offset = "0xCF4AB2", VA = "0xCF4AB2")]
	public void BELFHAAHBKH(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A01")]
	[Address(RVA = "0xCF4ADA", Offset = "0xCF4ADA", VA = "0xCF4ADA")]
	public bool MEAPKICNLPL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000A02")]
	[Address(RVA = "0xCF4AE3", Offset = "0xCF4AE3", VA = "0xCF4AE3")]
	public void HALMMIHFNFF(Vector2 PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000A03")]
	[Address(RVA = "0xCF4B0F", Offset = "0xCF4B0F", VA = "0xCF4B0F", Slot = "43")]
	public float JLJAIEPOFLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000A04")]
	[Address(RVA = "0xCF4B39", Offset = "0xCF4B39", VA = "0xCF4B39", Slot = "44")]
	public void MCMFHDFPPNB()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6000A05")]
	[Address(RVA = "0xCF4CFD", Offset = "0xCF4CFD", VA = "0xCF4CFD")]
	private void FJEILKOAHOO()
	{
	}

	[Token(Token = "0x6000A06")]
	[Address(RVA = "0xCF1D2D", Offset = "0xCF1D2D", VA = "0xCF1D2D")]
	public void FPNKDFKJKBN()
	{
		int num = 0;
	}
}
