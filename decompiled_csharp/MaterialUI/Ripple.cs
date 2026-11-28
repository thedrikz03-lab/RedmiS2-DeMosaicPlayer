using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x2000098")]
public class Ripple : Image
{
	[Token(Token = "0x400035E")]
	private static readonly double[] DOCGCCJOMNI;

	[Token(Token = "0x400035F")]
	private static readonly double[] EKMHFBDPMLM;

	[Token(Token = "0x4000360")]
	private static readonly double[] MBNPIGAIDOA;

	[Token(Token = "0x4000361")]
	private static readonly double[] OHKOFAPCNAD;

	[Token(Token = "0x4000362")]
	private static readonly double[] MAGBPIAEJGH;

	[Token(Token = "0x4000363")]
	private static readonly double[] PEEJKLCIOBD;

	[Token(Token = "0x4000364")]
	private static readonly float NNCMIACCMHB;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000365")]
	private int OBNBBNIEDMO;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000366")]
	private RippleData KMGJHKGANAC;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000367")]
	private MaterialUIScaler DCMEIHKCLKD;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000368")]
	private CanvasGroup HNOLNLPLBHI;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000369")]
	private OFEGDOCLPEN HAJMMFKKCPJ;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400036A")]
	private RectTransform NGCPDIOIIDL;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x400036B")]
	private float ANEEDIIFDIJ;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400036C")]
	private float DFAMBGBJFKM;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x400036D")]
	private Vector3 GFOMHKAKDIG;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400036E")]
	private bool EJJLNKNALBJ;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x400036F")]
	private float IJMKGDBMKNJ;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000370")]
	private float KCPINNAJDNO;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000371")]
	private float OFFKIELFAFA;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000372")]
	private int FMCDIKNHHMP;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x4000373")]
	[SerializeField]
	private Material m_RippleMaterial;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000374")]
	[SerializeField]
	private Material m_ShadowedRippleMaterial;

	[Token(Token = "0x4000375")]
	private static Material IAHFJJHMHOK;

	[Token(Token = "0x4000376")]
	private static Material DJFNAHLIJKE;

	[Token(Token = "0x4000377")]
	private static bool CDLKDJLDLPA;

	[Token(Token = "0x4000378")]
	private static List<int> HIFNNNPFEHK;

	[Token(Token = "0x170000C4")]
	public int DBHDLFBECFB
	{
		[Token(Token = "0x6000BF2")]
		[Address(RVA = "0xCFC046", Offset = "0xCFC046", VA = "0xCFC046")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000BE0")]
		[Address(RVA = "0xCF9CE7", Offset = "0xCF9CE7", VA = "0xCF9CE7")]
		set
		{
		}
	}

	[Token(Token = "0x170000C5")]
	public RippleData PECFJIFIFGK
	{
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0xCF61B3", Offset = "0xCF61B3", VA = "0xCF61B3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x170000C6")]
	public MaterialUIScaler HPHCIPBEOMM
	{
		[Token(Token = "0x6000BD7")]
		[Address(RVA = "0xCF7A63", Offset = "0xCF7A63", VA = "0xCF7A63")]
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

	[Token(Token = "0x170000C7")]
	public CanvasGroup HLOOPMOJKDF
	{
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0xCF4E45", Offset = "0xCF4E45", VA = "0xCF4E45")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x6000BC0")]
	[Address(RVA = "0xCF4D1E", Offset = "0xCF4D1E", VA = "0xCF4D1E")]
	public void FHEFIACJHHD()
	{
		int num = 0;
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
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000BC1")]
	[Address(RVA = "0xCF5139", Offset = "0xCF5139", VA = "0xCF5139")]
	public void Contract()
	{
		int num = 0;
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
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000BC2")]
	[Address(RVA = "0xCF5260", Offset = "0xCF5260", VA = "0xCF5260")]
	public void JHPCPPPJFHL()
	{
		//IL_0013: Invalid comparison between VT and I4
		//IL_0018: Invalid comparison between VT and I4
		int num = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		Vector2 vector = default;
		if (vector != (Vector2)(object)0 && vector != (Vector2)(object)0)
		{
			int num3 = 0;
			num3++;
		}
		if ((object)RippleManager.NFOIBFHLHND() != null)
		{
		}
	}

	[Token(Token = "0x6000BC3")]
	[Address(RVA = "0xCF565C", Offset = "0xCF565C", VA = "0xCF565C")]
	public void MKOKCOMHODJ()
	{
		//IL_0013: Invalid comparison between VT and I4
		//IL_0018: Invalid comparison between VT and I4
		int num = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		Vector2 vector = default;
		if (vector != (Vector2)(object)0 && vector != (Vector2)(object)0)
		{
			int num3 = 0;
			num3++;
		}
		if ((object)RippleManager.EGFDIHCDMKN() != null)
		{
		}
	}

	[Token(Token = "0x6000BC4")]
	[Address(RVA = "0xCF5A4D", Offset = "0xCF5A4D", VA = "0xCF5A4D")]
	private void OnApplicationQuit()
	{
		ResetMaterial();
	}

	[Token(Token = "0x6000BC5")]
	[Address(RVA = "0xCF5C69", Offset = "0xCF5C69", VA = "0xCF5C69")]
	public void Expand()
	{
		int num = 0;
		int num2 = 0;
		Vector3 one = Vector3.one;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
			int num3 = 0;
			num3++;
		}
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
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000BC6")]
	[Address(RVA = "0xCF5EA6", Offset = "0xCF5EA6", VA = "0xCF5EA6")]
	private float CNLKMEMELAN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000BC7")]
	[Address(RVA = "0xCF61C9", Offset = "0xCF61C9", VA = "0xCF61C9")]
	public MaterialUIScaler BKLEJPEHEAB()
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

	[SpecialName]
	[Token(Token = "0x6000BC8")]
	[Address(RVA = "0xCF6270", Offset = "0xCF6270", VA = "0xCF6270")]
	public CanvasGroup EEFMFGPFCAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BC9")]
	[Address(RVA = "0xCF627B", Offset = "0xCF627B", VA = "0xCF627B")]
	public static void GJFJMICHFNK()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num2 = 0;
		bool flag2 = default;
		if (!flag2)
		{
		}
	}

	[Token(Token = "0x6000BCA")]
	[Address(RVA = "0xCF643D", Offset = "0xCF643D", VA = "0xCF643D")]
	private static void OENNMGEHMML()
	{
		int num = 0;
		int num2 = 0;
		num2++;
		int num3 = 0;
		int num4 = 0;
		num4++;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		if (num2 >= 0 || num2 >= 0 || num2 >= 0 || num2 >= 0 || num2 >= 0 || num2 < 0)
		{
		}
		int num5 = 0;
		bool flag = float.IsNaN(0f);
		if (num4 == 0)
		{
		}
		if (!flag)
		{
		}
		int num6 = 0;
		bool flag2 = float.IsNaN(0f);
		if (num4 == 0)
		{
		}
		if (flag2)
		{
		}
	}

	[Token(Token = "0x6000BCB")]
	[Address(RVA = "0xCF6DE0", Offset = "0xCF6DE0", VA = "0xCF6DE0")]
	private void HMPFGLPFMFA()
	{
		OENNMGEHMML();
	}

	[Token(Token = "0x6000BCC")]
	[Address(RVA = "0xCF6E88", Offset = "0xCF6E88", VA = "0xCF6E88")]
	private void ICIMNHIFMBC()
	{
		//IL_006a: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num3 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		float num4 = CGNCDIOFOAE.NFIEMDDBCFA(0f, 0f, 0f);
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		if (num2 == 0)
		{
		}
		int num5 = 0;
		float num6 = CGNCDIOFOAE.AMOALDHAKJM(0f, 0f, 0f, 0f);
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		if ((object)rectTransform3 == null)
		{
		}
		int num7 = 0;
		if ((object)rectTransform3 == null)
		{
		}
		Vector3 vector = default;
		if (vector != (Vector3)(object)0)
		{
		}
	}

	[Token(Token = "0x6000BCD")]
	[Address(RVA = "0xCF793C", Offset = "0xCF793C", VA = "0xCF793C")]
	public void DNHMFDAHPOD()
	{
		int num = 0;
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
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000BCE")]
	[Address(RVA = "0xCF4E50", Offset = "0xCF4E50", VA = "0xCF4E50")]
	public void SubmitSizeForSoftening()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			Canvas canvas = default;
			if ((object)canvas == null)
			{
			}
			MaterialUIScaler materialUIScaler2 = default;
			if ((object)materialUIScaler2 == null)
			{
			}
			Canvas canvas2 = default;
			if ((object)canvas2 == null)
			{
			}
			RenderMode renderMode = default;
			if (renderMode == RenderMode.WorldSpace)
			{
				Transform transform = default;
				if ((object)transform == null)
				{
				}
				MaterialUIScaler materialUIScaler3 = default;
				if ((object)materialUIScaler3 != null)
				{
				}
			}
		}
		int num2 = 0;
		int num3 = Mathf.FloorToInt(0f);
		if (num != 0)
		{
		}
	}

	[Token(Token = "0x6000BCF")]
	[Address(RVA = "0xCF7B0A", Offset = "0xCF7B0A", VA = "0xCF7B0A")]
	private float AKNNBPPGBML()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BD0")]
	[Address(RVA = "0xCF7E17", Offset = "0xCF7E17", VA = "0xCF7E17")]
	unsafe static Ripple()
	{
		//IL_0004: Expected native int or pointer, but got VT
		//IL_0010: Expected Obj, but got I4
		//IL_0012: Expected native int or pointer, but got VT
		//IL_001d: Expected native int or pointer, but got VT
		//IL_002b: Expected Obj, but got I4
		//IL_0032: Expected native int or pointer, but got VT
		//IL_0040: Expected Obj, but got I4
		//IL_0047: Expected native int or pointer, but got VT
		//IL_0055: Expected Obj, but got I4
		//IL_005c: Expected native int or pointer, but got VT
		//IL_006a: Expected Obj, but got I4
		//IL_0071: Expected native int or pointer, but got VT
		//IL_007f: Expected Obj, but got I4
		int num = 0;
		RuntimeFieldHandle runtimeFieldHandle = default;
		uint num2 = default;
		((RuntimeFieldHandle*)(nint)runtimeFieldHandle)->value = (IntPtr)(int)num2;
		RuntimeHelpers.InitializeArray((Array)num, runtimeFieldHandle);
		((RuntimeFieldHandle*)(nint)runtimeFieldHandle)->value = (IntPtr)(int)num2;
		int num3 = 0;
		RuntimeFieldHandle runtimeFieldHandle2 = default;
		uint num4 = default;
		((RuntimeFieldHandle*)(nint)runtimeFieldHandle2)->value = (IntPtr)(int)num4;
		RuntimeHelpers.InitializeArray((Array)num3, runtimeFieldHandle2);
		int num5 = 0;
		RuntimeFieldHandle runtimeFieldHandle3 = default;
		uint num6 = default;
		((RuntimeFieldHandle*)(nint)runtimeFieldHandle3)->value = (IntPtr)(int)num6;
		RuntimeHelpers.InitializeArray((Array)num5, runtimeFieldHandle3);
		int num7 = 0;
		RuntimeFieldHandle runtimeFieldHandle4 = default;
		uint num8 = default;
		((RuntimeFieldHandle*)(nint)runtimeFieldHandle4)->value = (IntPtr)(int)num8;
		RuntimeHelpers.InitializeArray((Array)num7, runtimeFieldHandle4);
		int num9 = 0;
		RuntimeFieldHandle runtimeFieldHandle5 = default;
		uint num10 = default;
		((RuntimeFieldHandle*)(nint)runtimeFieldHandle5)->value = (IntPtr)(int)num10;
		RuntimeHelpers.InitializeArray((Array)num9, runtimeFieldHandle5);
		int num11 = 0;
		RuntimeFieldHandle runtimeFieldHandle6 = default;
		uint num12 = default;
		((RuntimeFieldHandle*)(nint)runtimeFieldHandle6)->value = (IntPtr)(int)num12;
		RuntimeHelpers.InitializeArray((Array)num11, runtimeFieldHandle6);
	}

	[Token(Token = "0x6000BD1")]
	[Address(RVA = "0xCF5AA7", Offset = "0xCF5AA7", VA = "0xCF5AA7")]
	public static void ResetMaterial()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num2 = 0;
		bool flag2 = default;
		if (!flag2)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000BD2")]
	[Address(RVA = "0xCF800D", Offset = "0xCF800D", VA = "0xCF800D")]
	public void BGDEDIIBPJJ(int PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000BD4")]
	[Address(RVA = "0xCF801C", Offset = "0xCF801C", VA = "0xCF801C")]
	public void HAJGHGECAHD(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000BD5")]
	[Address(RVA = "0xCF802B", Offset = "0xCF802B", VA = "0xCF802B")]
	public void LHNBOCJBHJP()
	{
	}

	[Token(Token = "0x6000BD6")]
	[Address(RVA = "0xCF803A", Offset = "0xCF803A", VA = "0xCF803A")]
	public void DAMBNOEODHC(RippleData POHHONDPJEJ, Vector2 CKJEADCIAHB, OFEGDOCLPEN PMBILFGLGMK, bool CFEBAFMIPDK = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BD8")]
	[Address(RVA = "0xCF86A1", Offset = "0xCF86A1", VA = "0xCF86A1")]
	private float LCNKBJFCLND()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BD9")]
	[Address(RVA = "0xCF89AE", Offset = "0xCF89AE", VA = "0xCF89AE")]
	private float LPDMBJHIPOD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BDA")]
	[Address(RVA = "0xCF8CBB", Offset = "0xCF8CBB", VA = "0xCF8CBB")]
	private void NACFJAPIOKN()
	{
		OENNMGEHMML();
	}

	[Token(Token = "0x6000BDB")]
	[Address(RVA = "0xCF8D62", Offset = "0xCF8D62", VA = "0xCF8D62", Slot = "44")]
	protected override void OnPopulateMesh(VertexHelper FCMDHCNDMOC)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (num3 + 1 == 0)
		{
		}
		int num4 = 0;
		Vector3 vector2 = default;
		Vector3 vector = vector2 * 0f;
		uint num5 = default;
		if (num5 != 6 && num5 != 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000BDC")]
	[Address(RVA = "0xCF9660", Offset = "0xCF9660", VA = "0xCF9660")]
	public void DDCEHEKJIOP(int PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000BDD")]
	[Address(RVA = "0xCF966F", Offset = "0xCF966F", VA = "0xCF966F")]
	public Ripple()
	{
	}

	[Token(Token = "0x6000BDE")]
	[Address(RVA = "0xCF96DA", Offset = "0xCF96DA", VA = "0xCF96DA")]
	private void FPKAJAOODGF()
	{
		PHOPLKCMPPJ();
	}

	[Token(Token = "0x6000BDF")]
	[Address(RVA = "0xCF98F6", Offset = "0xCF98F6", VA = "0xCF98F6")]
	public void KONGFPNOIJA()
	{
		//IL_0013: Invalid comparison between VT and I4
		//IL_0018: Invalid comparison between VT and I4
		int num = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		Vector2 vector = default;
		if (vector != (Vector2)(object)0 && vector != (Vector2)(object)0)
		{
			int num3 = 0;
			num3++;
		}
		if ((object)RippleManager.CKCJMDCMBGB != null)
		{
		}
	}

	[Token(Token = "0x6000BE1")]
	[Address(RVA = "0xCF9CF6", Offset = "0xCF9CF6", VA = "0xCF9CF6")]
	private void Update()
	{
		//IL_009b: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num3 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		float num4 = CGNCDIOFOAE.NFIEMDDBCFA(0f, 0f, 0f);
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		if ((nint)rectTransform2 < 0)
		{
			int num5 = 0;
			num5++;
			if (num2 == 0)
			{
			}
			int num6 = 0;
			float num7 = CGNCDIOFOAE.AMOALDHAKJM(0f, 0f, 0f, 0f);
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 != null)
			{
			}
		}
		int num8 = 0;
		float num9 = CGNCDIOFOAE.AMOALDHAKJM(0f, 0f, 0f, 0f);
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 == null)
		{
		}
		if ((object)rectTransform4 == null)
		{
		}
		int num10 = 0;
		if ((object)rectTransform4 == null)
		{
		}
		Vector3 vector = default;
		if (vector == (Vector3)(object)0)
		{
		}
		if ((object)RippleManager.CKCJMDCMBGB != null)
		{
		}
	}

	[Token(Token = "0x6000BE2")]
	[Address(RVA = "0xCFA504", Offset = "0xCFA504", VA = "0xCFA504")]
	public void MODGKBOCBMP()
	{
	}

	[Token(Token = "0x6000BE3")]
	[Address(RVA = "0xCFA513", Offset = "0xCFA513", VA = "0xCFA513")]
	public void DMAOHAFOMBD()
	{
		int num = 0;
		int num2 = 0;
		Vector3 one = Vector3.one;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((object)rectTransform != null)
		{
			int num3 = 0;
			num3++;
		}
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
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000BE4")]
	[Address(RVA = "0xCFA750", Offset = "0xCFA750", VA = "0xCFA750")]
	private float AIAAIJBDJLD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000BE5")]
	[Address(RVA = "0xCF53F4", Offset = "0xCF53F4", VA = "0xCF53F4")]
	public CanvasGroup BFDIABJEEFM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000BE6")]
	[Address(RVA = "0xCFAA5D", Offset = "0xCFAA5D", VA = "0xCFAA5D")]
	public MaterialUIScaler IFKKMEPOMIK()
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
	[Token(Token = "0x6000BE8")]
	[Address(RVA = "0xCFAB04", Offset = "0xCFAB04", VA = "0xCFAB04")]
	public MaterialUIScaler EOCJMDGPKAM()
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

	[SpecialName]
	[Token(Token = "0x6000BE9")]
	[Address(RVA = "0xCFABAB", Offset = "0xCFABAB", VA = "0xCFABAB")]
	public int OCGMPDJNGLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BEA")]
	[Address(RVA = "0xCFABB6", Offset = "0xCFABB6", VA = "0xCFABB6", Slot = "87")]
	protected virtual void LHPLECABODK(VertexHelper FCMDHCNDMOC)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 vector2 = default;
		Vector3 vector = vector2 * 0f;
		uint num4 = default;
		if (num4 != 6 && num4 == 0)
		{
			int num5 = 0;
		}
	}

	[Token(Token = "0x6000BEB")]
	[Address(RVA = "0xCFB4F4", Offset = "0xCFB4F4", VA = "0xCFB4F4")]
	private float MNOACIIIDFD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000BEC")]
	[Address(RVA = "0xCF61BE", Offset = "0xCF61BE", VA = "0xCF61BE")]
	public RippleData EOPJHMGHIBK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BED")]
	[Address(RVA = "0xCFB801", Offset = "0xCFB801", VA = "0xCFB801")]
	public void ClearData()
	{
	}

	[Token(Token = "0x6000BEE")]
	[Address(RVA = "0xCFB810", Offset = "0xCFB810", VA = "0xCFB810")]
	private void LateUpdate()
	{
		OENNMGEHMML();
	}

	[Token(Token = "0x6000BEF")]
	[Address(RVA = "0xCFB8B7", Offset = "0xCFB8B7", VA = "0xCFB8B7")]
	public void Setup(RippleData POHHONDPJEJ, Vector2 CKJEADCIAHB, OFEGDOCLPEN PMBILFGLGMK, bool CFEBAFMIPDK = false)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BF0")]
	[Address(RVA = "0xCF73D2", Offset = "0xCF73D2", VA = "0xCF73D2")]
	private float LEOBBEJGPNL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BF1")]
	[Address(RVA = "0xCFBF23", Offset = "0xCFBF23", VA = "0xCFBF23")]
	public void EIOKKNBDAHF()
	{
		int num = 0;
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
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6000BF3")]
	[Address(RVA = "0xCF9734", Offset = "0xCF9734", VA = "0xCF9734")]
	public static void PHOPLKCMPPJ()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		int num2 = 0;
		bool flag2 = default;
		if (!flag2)
		{
		}
	}

	[Token(Token = "0x6000BF4")]
	[Address(RVA = "0xCFC051", Offset = "0xCFC051", VA = "0xCFC051")]
	public void InstantContract()
	{
		//IL_0012: Invalid comparison between VT and I4
		//IL_0017: Invalid comparison between VT and I4
		int num = 0;
		Vector2 zero = Vector2.zero;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		int num2 = 0;
		Vector2 vector = default;
		if (vector != (Vector2)(object)0 && vector != (Vector2)(object)0)
		{
			int num3 = 0;
			num3++;
		}
		if ((object)RippleManager.CKCJMDCMBGB != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000BF5")]
	[Address(RVA = "0xCF73C7", Offset = "0xCF73C7", VA = "0xCF73C7")]
	public CanvasGroup OJFICOBBKDP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BF6")]
	[Address(RVA = "0xCFC1E1", Offset = "0xCFC1E1", VA = "0xCFC1E1")]
	private void MBDEPFGBOCF()
	{
		GJFJMICHFNK();
	}

	[Token(Token = "0x6000BF7")]
	[Address(RVA = "0xCFC23B", Offset = "0xCFC23B", VA = "0xCFC23B")]
	private void CECNADMDHPF()
	{
		//IL_00ad: Invalid comparison between VT and I4
		int num = 0;
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		RectTransform rectTransform = default;
		if (num2 != 0)
		{
			if (num2 == 4)
			{
				goto IL_0039;
			}
			if (num2 != 1)
			{
				return;
			}
			if (num2 >= 1)
			{
				goto IL_0057;
			}
			int num3 = 0;
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			if ((object)rectTransform != null)
			{
			}
		}
		if ((nint)rectTransform < 0)
		{
			int num4 = 0;
			num4++;
			goto IL_0039;
		}
		goto IL_007a;
		IL_0057:
		int num5 = 0;
		float num6 = CGNCDIOFOAE.AMOALDHAKJM(0f, 0f, 0f, 0f);
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 != null)
		{
		}
		goto IL_007a;
		IL_007a:
		int num7 = 0;
		float num8 = CGNCDIOFOAE.AMOALDHAKJM(0f, 0f, 0f, 0f);
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		if ((object)rectTransform3 == null)
		{
		}
		int num9 = 0;
		if ((object)rectTransform3 == null)
		{
		}
		Vector3 vector = default;
		if (vector == (Vector3)(object)0)
		{
		}
		if ((object)RippleManager.EJFJHNMDCCM() != null)
		{
		}
		return;
		IL_0039:
		int num10 = 0;
		float num11 = CGNCDIOFOAE.NFIEMDDBCFA(0f, 0f, 0f);
		RectTransform rectTransform4 = default;
		if ((object)rectTransform4 != null)
		{
		}
		goto IL_0057;
	}

	[Token(Token = "0x6000BF8")]
	[Address(RVA = "0xCFCBFC", Offset = "0xCFCBFC", VA = "0xCFCBFC")]
	public void Create(int DBHDLFBECFB, VectorImageData BIMAGFHOCCP)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BF9")]
	[Address(RVA = "0xCFCDB3", Offset = "0xCFCDB3", VA = "0xCFCDB3")]
	private float EGIBOCCKDEB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000BFA")]
	[Address(RVA = "0xCF6BDB", Offset = "0xCF6BDB", VA = "0xCF6BDB")]
	private static float KDFACEBPJFL(float CAHFJAMOOKA, double[] PKJDPCHAJLA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000BFB")]
	[Address(RVA = "0xCFD0C0", Offset = "0xCFD0C0", VA = "0xCFD0C0")]
	private static float JFJPPHKAHIE(float CAHFJAMOOKA, double[] PKJDPCHAJLA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x6000BFC")]
	[Address(RVA = "0xCFD2F6", Offset = "0xCFD2F6", VA = "0xCFD2F6")]
	public void LHCBIKHHJNH(int PIABGLFGICC)
	{
	}
}
