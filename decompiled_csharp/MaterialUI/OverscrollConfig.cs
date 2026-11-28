using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000D4")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class OverscrollConfig : MonoBehaviour, IInitializePotentialDragHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400056D")]
	[SerializeField]
	private Color m_OverscrollColor;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400056E")]
	[SerializeField]
	private float m_OverscrollScale;

	[Token(Token = "0x400056F")]
	private static Sprite ANPAGOKHDLK;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000570")]
	private readonly GameObject[] HAPIMGEIIIO;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000571")]
	private readonly RectTransform[] JDEHPONLHNE;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000572")]
	private readonly Image[] NNKCMGBDLCP;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000573")]
	private RectTransform LCCJFBKCPBN;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000574")]
	private ScrollRect GMCIIENBAIK;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000575")]
	private readonly bool[] IOJNFILDDHE;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000576")]
	private Vector2 AFKFGPIHELA;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000577")]
	private Vector2 MHHFEOPKFDF;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000578")]
	private Vector2 CLEFDNLHPMN;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000579")]
	private bool ABJNBDPMACE;

	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x400057A")]
	private bool PKDFGBNGMIL;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400057B")]
	private readonly int[] ECACFLDPEHG;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400057C")]
	private readonly float[] ABFACPONBKD;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400057D")]
	private readonly float[] KKIPJPMGNOM;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400057E")]
	private readonly float[] LBKKKMBDGOF;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400057F")]
	private readonly float[] CEGLGPHFNOL;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000580")]
	private float FGHGPKAMFDM;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000581")]
	private readonly float[] DCKDGHNNIBN;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000582")]
	private readonly float[] PBKNOEMFDCD;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000583")]
	private Vector2 PIOKFNHGKKJ;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000584")]
	private readonly float[] LOEHFLIJDJE;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000585")]
	private int EOLEIHBKOCJ;

	[Token(Token = "0x17000220")]
	public Color HJPDJHJKOOI
	{
		[Token(Token = "0x6001CFE")]
		[Address(RVA = "0xA20BF7", Offset = "0xA20BF7", VA = "0xA20BF7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001CF4")]
		[Address(RVA = "0xA1CA0E", Offset = "0xA1CA0E", VA = "0xA1CA0E")]
		set
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000221")]
	public float AFFINMMJIAN
	{
		[Token(Token = "0x6001CF9")]
		[Address(RVA = "0xA1E3E1", Offset = "0xA1E3E1", VA = "0xA1E3E1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001CFC")]
		[Address(RVA = "0xA208E6", Offset = "0xA208E6", VA = "0xA208E6")]
		set
		{
		}
	}

	[Token(Token = "0x6001CF5")]
	[Address(RVA = "0xA1CC5B", Offset = "0xA1CC5B", VA = "0xA1CC5B")]
	public void Setup()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001CF6")]
	[Address(RVA = "0xA1DD66", Offset = "0xA1DD66", VA = "0xA1DD66")]
	private void BHMAKHNOPLA(int OIOIHMBDAGE)
	{
		//IL_0006: Invalid comparison between VT and I4
		int num = 0;
		Vector2 vector = default;
		uint num2 = default;
		if (vector == (Vector2)(object)num2)
		{
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		float num6 = Mathf.Lerp(0f, 0f, 0f);
		int num7 = 0;
		int num8 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num9 = 0;
		int num10 = 0;
	}

	[Token(Token = "0x6001CF7")]
	[Address(RVA = "0xA1E3C0", Offset = "0xA1E3C0", VA = "0xA1E3C0")]
	private void CLPIINOGFDM()
	{
	}

	[Token(Token = "0x6001CF8")]
	[Address(RVA = "0xA1E06D", Offset = "0xA1E06D", VA = "0xA1E06D")]
	private void KEBIBEGOPPJ(int OIOIHMBDAGE)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Vector3 vector2 = default;
		Vector2 vector = vector2;
		if (num3 == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Vector3 vector4 = default;
		Vector2 vector3 = vector4;
		int num9 = 0;
		int num10 = 0;
	}

	[Token(Token = "0x6001CFA")]
	[Address(RVA = "0xA1E3E9", Offset = "0xA1E3E9", VA = "0xA1E3E9")]
	private void Update()
	{
		//IL_00be: Invalid comparison between VT and I8
		bool flag = default;
		uint num10 = default;
		int num13 = default;
		int num14 = default;
		int num18 = default;
		Vector3 vector = default;
		uint num24 = default;
		uint num25 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			if (flag)
			{
				if (flag || flag)
				{
					int num3 = 0;
					int num4 = 0;
					if (flag)
					{
						if (0 == 0)
						{
						}
						int num5 = 0;
						int num6 = 0;
						int num7 = 0;
						float realtimeSinceStartup = Time.realtimeSinceStartup;
						int num8 = 0;
						int num9 = 0;
					}
				}
				num10++;
				while (num10 != 20)
				{
				}
				int num11 = 0;
				int num12 = 0;
				num11++;
				num13 = 0;
				num14 = 0;
				num14++;
				while (num14 != 4)
				{
				}
				int num15 = 0;
			}
			if (76 != 0 || 76 != 0)
			{
				int num16 = 0;
				if (num14 == 0)
				{
				}
				int num17 = 0;
				if (76 != 0)
				{
					if (num13 <= 1)
					{
						continue;
					}
					if (num17 != 0)
					{
					}
					num18 = 0;
					Vector3 mousePosition = Input.mousePosition;
					if (num14 != 0)
					{
					}
				}
				if (num18 == 0)
				{
				}
				if (false)
				{
				}
				int num19 = 0;
				Vector3 mousePosition2 = Input.mousePosition;
				if (num13 == 0)
				{
				}
				if (vector > (object)1)
				{
					Vector3 mousePosition3 = Input.mousePosition;
					int height = Screen.height;
				}
				Vector3 mousePosition4 = Input.mousePosition;
				int width = Screen.width;
				int num20 = 0;
				if (num13 == 0)
				{
					int num21 = 0;
				}
				float deltaTime = Time.deltaTime;
				if (num13 != 0)
				{
					continue;
				}
				if (0 == 0)
				{
				}
				int num22 = 0;
				int num23 = 0;
			}
			num24++;
			while (num24 != 20)
			{
			}
			num25++;
			int num26 = 0;
			int num27 = 0;
			int num28 = 0;
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			if (num25 == 0)
			{
			}
			int num29 = 0;
			int num30 = 0;
			int num31 = 0;
			int num32 = 0;
			int num33 = 0;
			int num34 = 0;
			int num35 = 0;
			if (num25 == 0)
			{
			}
			int num36 = 0;
			int num37 = 0;
			float realtimeSinceStartup3 = Time.realtimeSinceStartup;
			if (num25 == 0)
			{
			}
			int num38 = 0;
			if (num25 == 0)
			{
			}
			int num39 = 0;
			if (num25 == 0)
			{
			}
			int num40 = 0;
			if (num25 == 0)
			{
			}
			int num41 = 0;
			if (num25 == 0)
			{
			}
			int num42 = 0;
			if (num25 == 0)
			{
			}
			int num43 = 0;
			int num44 = 0;
			if (num43 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6001CFB")]
	[Address(RVA = "0xA1D054", Offset = "0xA1D054", VA = "0xA1D054")]
	private void BOCFPEHKAKK(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001CFD")]
	[Address(RVA = "0xA208F6", Offset = "0xA208F6", VA = "0xA208F6")]
	private void DCBJABECDBC(int OIOIHMBDAGE)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		float num5 = Mathf.Lerp(0f, 0f, 0f);
		int num6 = 0;
		int num7 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num8 = 0;
		int num9 = 0;
	}

	[Token(Token = "0x6001CFF")]
	[Address(RVA = "0xA20C15", Offset = "0xA20C15", VA = "0xA20C15", Slot = "4")]
	public void OnInitializePotentialDrag(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6001D00")]
	[Address(RVA = "0xA20FAC", Offset = "0xA20FAC", VA = "0xA20FAC", Slot = "5")]
	public void CMGDONJOBAI(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6001D01")]
	[Address(RVA = "0xA20FDE", Offset = "0xA20FDE", VA = "0xA20FDE")]
	private void FHHHJADNFHP(bool EKBOJPKBCKD)
	{
		uint num = num + 1;
		bool flag = default;
		bool flag2 = default;
		while (flag != flag2)
		{
		}
		if (0 == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num5 = 0;
		int num6 = 0;
	}

	[Token(Token = "0x6001D02")]
	[Address(RVA = "0xA211AC", Offset = "0xA211AC", VA = "0xA211AC")]
	private void JMHKILLKBJE(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001D03")]
	[Address(RVA = "0xA21F10", Offset = "0xA21F10", VA = "0xA21F10", Slot = "6")]
	public void PPOHLNJOPPO(PointerEventData NAKODJHDHML)
	{
	}

	[Token(Token = "0x6001D04")]
	[Address(RVA = "0xA21F42", Offset = "0xA21F42", VA = "0xA21F42")]
	public OverscrollConfig()
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6001D05")]
	[Address(RVA = "0xA220DA", Offset = "0xA220DA", VA = "0xA220DA")]
	private void Start()
	{
	}

	[Token(Token = "0x6001D06")]
	[Address(RVA = "0xA220FB", Offset = "0xA220FB", VA = "0xA220FB")]
	private void MLBMEMNHDLG(bool EKBOJPKBCKD)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num5 = 0;
		int num6 = 0;
	}

	[Token(Token = "0x6001D07")]
	[Address(RVA = "0xA20464", Offset = "0xA20464", VA = "0xA20464")]
	private void LOODAGDKECI(int OIOIHMBDAGE)
	{
		//IL_0007: Invalid comparison between VT and I8
		int num = 0;
		Vector2 vector = default;
		if (vector < (object)2)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		float num5 = Mathf.Lerp(0f, 0f, 0f);
		int num6 = 0;
		int num7 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num8 = 0;
		int num9 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001D08")]
	[Address(RVA = "0xA2228E", Offset = "0xA2228E", VA = "0xA2228E")]
	public void BLPPMMDDMLG(Color PIABGLFGICC)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001D09")]
	[Address(RVA = "0xA224DB", Offset = "0xA224DB", VA = "0xA224DB")]
	private IEnumerator IIAHCCHOMIK()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001D0A")]
	[Address(RVA = "0xA22574", Offset = "0xA22574", VA = "0xA22574")]
	private void IJJHKPNGBDB()
	{
	}

	[Token(Token = "0x6001D0B")]
	[Address(RVA = "0xA2075C", Offset = "0xA2075C", VA = "0xA2075C")]
	private void KFGKCHEADGK(bool EKBOJPKBCKD)
	{
		int num = 0;
		num++;
		bool flag = num < 2;
		while (num != 2)
		{
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num6 = 0;
		int num7 = 0;
	}

	[Token(Token = "0x6001D0C")]
	[Address(RVA = "0xA22595", Offset = "0xA22595", VA = "0xA22595")]
	private void HGCKNCPHGFA(bool EKBOJPKBCKD)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001D0D")]
	[Address(RVA = "0xA225CB", Offset = "0xA225CB", VA = "0xA225CB")]
	public void CCIBLEPOCPI(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001D0E")]
	[Address(RVA = "0xA1CFE1", Offset = "0xA1CFE1", VA = "0xA1CFE1")]
	[DebuggerHidden]
	private IEnumerator LADGDILINNP()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001D0F")]
	[Address(RVA = "0xA20C53", Offset = "0xA20C53", VA = "0xA20C53")]
	private void JCPFFFHIJBP(int OIOIHMBDAGE)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector3 mousePosition = Input.mousePosition;
		Vector3 vector2 = default;
		Vector2 vector = vector2;
		int num4 = 0;
		if (num3 == 0)
		{
		}
		int num5 = 0;
		int num6 = 0;
		num6++;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		Vector3 mousePosition2 = Input.mousePosition;
		Vector3 vector4 = default;
		Vector2 vector3 = vector4;
		int num10 = 0;
		int num11 = 0;
	}

	[Token(Token = "0x6001D10")]
	[Address(RVA = "0xA225DB", Offset = "0xA225DB", VA = "0xA225DB")]
	private IEnumerator HFHMHILCOBH()
	{
		int num = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6001D11")]
	[Address(RVA = "0xA2264E", Offset = "0xA2264E", VA = "0xA2264E")]
	private void HFNFINIGPNK(int OIOIHMBDAGE)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		float num5 = Mathf.Lerp(0f, 0f, 0f);
		int num6 = 0;
		int num7 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num8 = 0;
		int num9 = 0;
	}

	[Token(Token = "0x6001D12")]
	[Address(RVA = "0xA22951", Offset = "0xA22951", VA = "0xA22951")]
	private void KJEEJODNEBA(int KCIHEMIHHGN)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
