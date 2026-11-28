using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000FB")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
public class VectorImage : Text
{
	[Token(Token = "0x20000FC")]
	public enum KHKKLBFLNNB
	{
		[Token(Token = "0x4000A72")]
		Manual,
		[Token(Token = "0x4000A73")]
		MatchWidth,
		[Token(Token = "0x4000A74")]
		MatchHeight,
		[Token(Token = "0x4000A75")]
		MatchMin,
		[Token(Token = "0x4000A76")]
		MatchMax
	}

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000A68")]
	[SerializeField]
	private float m_Size;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A69")]
	[SerializeField]
	private float m_ScaledSize;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000A6A")]
	[SerializeField]
	private KHKKLBFLNNB m_SizeMode;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A6B")]
	[SerializeField]
	private MaterialUIScaler m_MaterialUiScaler;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000A6C")]
	[SerializeField]
	private VectorImageData m_VectorImageData;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000A6D")]
	private bool BGCGFJHMOJB;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000A6E")]
	private float MEHGOAAEOLM;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000A6F")]
	private readonly UIVertex[] NLJAKIJNOHB;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000A70")]
	private DrivenRectTransformTracker HBNFCKLKFBP;

	[Token(Token = "0x170002E2")]
	public float OCBBDNGGJPP
	{
		[Token(Token = "0x6002714")]
		[Address(RVA = "0xDCBBC6", Offset = "0xDCBBC6", VA = "0xDCBBC6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002722")]
		[Address(RVA = "0xDCC80F", Offset = "0xDCC80F", VA = "0xDCC80F")]
		set
		{
		}
	}

	[Token(Token = "0x170002E3")]
	public float AFDLPLLLHHE
	{
		[Token(Token = "0x600272D")]
		[Address(RVA = "0xDCD6F7", Offset = "0xDCD6F7", VA = "0xDCD6F7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002E4")]
	public KHKKLBFLNNB PHCBKABHPMD
	{
		[Token(Token = "0x600271E")]
		[Address(RVA = "0xDCC6A2", Offset = "0xDCC6A2", VA = "0xDCC6A2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6002727")]
		[Address(RVA = "0xDCC8AE", Offset = "0xDCC8AE", VA = "0xDCC8AE")]
		set
		{
		}
	}

	[Token(Token = "0x170002E5")]
	public MaterialUIScaler GKFOFLNFALP
	{
		[Token(Token = "0x6002732")]
		[Address(RVA = "0xDCC5FB", Offset = "0xDCC5FB", VA = "0xDCC5FB")]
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
			return MaterialUIScaler.GetRootScaler((Transform)num);
		}
	}

	[Token(Token = "0x170002E6")]
	public VectorImageData AEEDLHOPCHK
	{
		[Token(Token = "0x6002713")]
		[Address(RVA = "0xDCBBB3", Offset = "0xDCBBB3", VA = "0xDCBBB3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600271C")]
		[Address(RVA = "0xDCC6AD", Offset = "0xDCC6AD", VA = "0xDCC6AD")]
		set
		{
		}
	}

	[Token(Token = "0x170002E7")]
	public override float KBNMBCAFGDO
	{
		[Token(Token = "0x600271A")]
		[Address(RVA = "0xDCC5F3", Offset = "0xDCC5F3", VA = "0xDCC5F3", Slot = "77")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002E8")]
	public override float OIBANHBLLBM
	{
		[Token(Token = "0x6002724")]
		[Address(RVA = "0xDCC840", Offset = "0xDCC840", VA = "0xDCC840", Slot = "76")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002E9")]
	public override float EEKLFALBKOG
	{
		[Token(Token = "0x6002737")]
		[Address(RVA = "0xDCD8D3", Offset = "0xDCD8D3", VA = "0xDCD8D3", Slot = "78")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002EA")]
	public override float IBGMCGPECGG
	{
		[Token(Token = "0x6002734")]
		[Address(RVA = "0xDCD81C", Offset = "0xDCD81C", VA = "0xDCD81C", Slot = "80")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002EB")]
	public override float KPMCBLPJCAG
	{
		[Token(Token = "0x6002716")]
		[Address(RVA = "0xDCC51E", Offset = "0xDCC51E", VA = "0xDCC51E", Slot = "79")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170002EC")]
	public override float KEJHBKBIAND
	{
		[Token(Token = "0x6002723")]
		[Address(RVA = "0xDCC83B", Offset = "0xDCC83B", VA = "0xDCC83B", Slot = "81")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6002710")]
	[Address(RVA = "0xDCB9BD", Offset = "0xDCB9BD", VA = "0xDCB9BD")]
	public VectorImage()
	{
	}

	[Token(Token = "0x6002711")]
	[Address(RVA = "0xDCBAEF", Offset = "0xDCBAEF", VA = "0xDCBAEF", Slot = "27")]
	public override void SetLayoutDirty()
	{
	}

	[Token(Token = "0x6002712")]
	[Address(RVA = "0xDCBB1F", Offset = "0xDCBB1F", VA = "0xDCBB1F")]
	private void KMNAJNFFNJB()
	{
	}

	[Token(Token = "0x6002715")]
	[Address(RVA = "0xDCBBCE", Offset = "0xDCBBCE", VA = "0xDCBBCE", Slot = "10")]
	protected override void OnRectTransformDimensionsChange()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002717")]
	[Address(RVA = "0xDCC523", Offset = "0xDCC523", VA = "0xDCC523")]
	public MaterialUIScaler GIIBNJGMOPK()
	{
		//IL_000c: Expected Obj, but got I4
		int num;
		bool flag = default;
		do
		{
			num = 0;
		}
		while (!flag);
		return MaterialUIScaler.GetRootScaler((Transform)num);
	}

	[Token(Token = "0x6002718")]
	[Address(RVA = "0xDCC5CA", Offset = "0xDCC5CA", VA = "0xDCC5CA", Slot = "74")]
	public override void CalculateLayoutInputHorizontal()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002719")]
	[Address(RVA = "0xDCC5EB", Offset = "0xDCC5EB", VA = "0xDCC5EB", Slot = "83")]
	public virtual float OOEDIFNHNJJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600271B")]
	[Address(RVA = "0xDCBC01", Offset = "0xDCBC01", VA = "0xDCBC01")]
	private void LKNOAHEFPNN()
	{
		int num = 0;
		bool flag = default;
		bool flag2 = default;
		if (!flag && flag2)
		{
			if (!flag2 && !flag2)
			{
				int num2 = 0;
			}
			MaterialUIScaler materialUIScaler = default;
			if ((flag2 ? 1 : 0) > (true ? 1 : 0) || (object)materialUIScaler == null)
			{
			}
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num3 = 0;
			MaterialUIScaler materialUIScaler2 = default;
			if ((object)materialUIScaler2 == null)
			{
			}
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num4 = 0;
			MaterialUIScaler materialUIScaler3 = default;
			if ((object)materialUIScaler3 == null)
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
			float num7 = Mathf.Min(0f, 0f);
			MaterialUIScaler materialUIScaler4 = default;
			if ((object)materialUIScaler4 == null)
			{
			}
			RectTransform rectTransform5 = default;
			if ((object)rectTransform5 == null)
			{
			}
			int num8 = 0;
			RectTransform rectTransform6 = default;
			if ((object)rectTransform6 == null)
			{
			}
			int num9 = 0;
			float num10 = Mathf.Max(0f, 0f);
			MaterialUIScaler materialUIScaler5 = default;
			if ((object)materialUIScaler5 == null)
			{
			}
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			RectTransform rectTransform7 = default;
			if ((object)rectTransform7 == null)
			{
			}
			int num14 = 0;
			bool flag3 = default;
			RectTransform rectTransform8 = default;
			if (flag3 && (object)rectTransform8 != null)
			{
			}
		}
	}

	[Token(Token = "0x600271D")]
	[Address(RVA = "0xDCC763", Offset = "0xDCC763", VA = "0xDCC763", Slot = "84")]
	public virtual void IDLMCDHADNN()
	{
	}

	[Token(Token = "0x600271F")]
	[Address(RVA = "0xDCC793", Offset = "0xDCC793", VA = "0xDCC793", Slot = "28")]
	public override void SetVerticesDirty()
	{
	}

	[Token(Token = "0x6002720")]
	[Address(RVA = "0xDCC7C3", Offset = "0xDCC7C3", VA = "0xDCC7C3", Slot = "85")]
	public virtual void MHMACAABNHJ()
	{
	}

	[Token(Token = "0x6002721")]
	[Address(RVA = "0xDCC7E4", Offset = "0xDCC7E4", VA = "0xDCC7E4")]
	public void Refresh()
	{
	}

	[Token(Token = "0x6002725")]
	[Address(RVA = "0xDCC845", Offset = "0xDCC845", VA = "0xDCC845", Slot = "86")]
	protected virtual void FIPNNCBLINF()
	{
		int num = 0;
	}

	[Token(Token = "0x6002726")]
	[Address(RVA = "0xDCC87E", Offset = "0xDCC87E", VA = "0xDCC87E", Slot = "29")]
	public override void SetMaterialDirty()
	{
	}

	[Token(Token = "0x6002728")]
	[Address(RVA = "0xDCC906", Offset = "0xDCC906", VA = "0xDCC906", Slot = "5")]
	protected override void OnEnable()
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[Token(Token = "0x6002729")]
	[Address(RVA = "0xDCC983", Offset = "0xDCC983", VA = "0xDCC983", Slot = "44")]
	protected override void OnPopulateMesh(VertexHelper HGAHPGJNMMK)
	{
		//IL_001c: Invalid comparison between VT and I4
		//IL_00b1: Invalid comparison between VT and I4
		//IL_0033: Expected I4, but got F4
		//IL_008a: Expected I8, but got I4
		//IL_00cf: Invalid comparison between VT and I4
		//IL_00a0: Invalid comparison between VT and I4
		//IL_00ac: Invalid comparison between I4 and VT
		//IL_00db: Invalid comparison between I4 and VT
		int num = 0;
		int num2 = default;
		if (num2 != 0)
		{
			int num3 = 0;
			bool flag = default;
			if (!flag)
			{
				return;
			}
			int num4 = 0;
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			TextGenerationSettings textGenerationSettings = default;
			if (textGenerationSettings == (TextGenerationSettings)(object)0)
			{
			}
			int num5 = 0;
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num6 = 0;
			Vector2 textAnchorPivot = Text.GetTextAnchorPivot(TextAnchor.UpperLeft);
			Vector2 zero = Vector2.zero;
		}
		int num7 = 0;
		int num8 = 0;
		TextGenerator textGenerator = default;
		if (textGenerator == null)
		{
		}
		float num9 = pixelsPerUnit;
		IList<UIVertex> list = default;
		if (list == null)
		{
		}
		if (num8 != 0)
		{
			int num10 = 0;
			num10++;
		}
		int num11 = 0;
		Vector2 zero2 = Vector2.zero;
		bool flag2 = default;
		Vector3 vector = default;
		if (flag2)
		{
			if (num11 == 0)
			{
			}
			int num12 = 0;
			num12++;
			int num13 = 0;
			long num14 = num12 * 76;
			if (16 == 0)
			{
			}
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			if (num12 != 3 || vector == (Vector3)(object)0)
			{
			}
			num17++;
			while ((object)num17 != (object)vector)
			{
			}
		}
		if (vector > (object)0)
		{
			if (16 == 0)
			{
			}
			int num18 = 0;
			num18++;
			int num19 = 0;
			if (16 == 0)
			{
			}
			int num20 = 0;
			Vector3 vector2 = default;
			if (vector2 == (Vector3)(object)0)
			{
			}
			num20++;
			while ((object)num20 != (object)vector2)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x600272A")]
	[Address(RVA = "0xDCD692", Offset = "0xDCD692", VA = "0xDCD692")]
	public void BDIGNBDGHNH(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x600272B")]
	[Address(RVA = "0xDCD6BE", Offset = "0xDCD6BE", VA = "0xDCD6BE", Slot = "87")]
	protected virtual void LIHHAFJPIGF()
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x600272C")]
	[Address(RVA = "0xDCBBA0", Offset = "0xDCBBA0", VA = "0xDCBBA0")]
	public VectorImageData OBKLIFCDIDF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600272E")]
	[Address(RVA = "0xDCD702", Offset = "0xDCD702", VA = "0xDCD702", Slot = "6")]
	protected override void Start()
	{
		int num = 0;
		int num2 = 0;
		num2++;
	}

	[SpecialName]
	[Token(Token = "0x600272F")]
	[Address(RVA = "0xDCD79C", Offset = "0xDCD79C", VA = "0xDCD79C")]
	public void DFBLCBCJPGI(VectorImageData PIABGLFGICC)
	{
	}

	[Token(Token = "0x6002730")]
	[Address(RVA = "0xDCD7D1", Offset = "0xDCD7D1", VA = "0xDCD7D1", Slot = "88")]
	protected virtual void ILMAFDLFPAK()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002731")]
	[Address(RVA = "0xDCD804", Offset = "0xDCD804", VA = "0xDCD804")]
	public float CNDLDGDPFEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002733")]
	[Address(RVA = "0xDCC6E2", Offset = "0xDCC6E2", VA = "0xDCC6E2")]
	private void ICLKLJNKPDK()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002735")]
	[Address(RVA = "0xDCD824", Offset = "0xDCD824", VA = "0xDCD824")]
	public MaterialUIScaler BCKGIEIOGEE()
	{
		//IL_000c: Expected Obj, but got I4
		int num;
		bool flag = default;
		do
		{
			num = 0;
		}
		while (!flag);
		return MaterialUIScaler.FLMBGIBGLFM((Transform)num);
	}

	[SpecialName]
	[Token(Token = "0x6002736")]
	[Address(RVA = "0xDCD8CB", Offset = "0xDCD8CB", VA = "0xDCD8CB", Slot = "89")]
	public virtual float OALPEACJJCL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002738")]
	[Address(RVA = "0xDCD8D8", Offset = "0xDCD8D8", VA = "0xDCD8D8", Slot = "7")]
	protected override void OnDisable()
	{
		int num = 0;
	}

	[Token(Token = "0x6002739")]
	[Address(RVA = "0xDCD911", Offset = "0xDCD911", VA = "0xDCD911", Slot = "75")]
	public override void CalculateLayoutInputVertical()
	{
	}
}
