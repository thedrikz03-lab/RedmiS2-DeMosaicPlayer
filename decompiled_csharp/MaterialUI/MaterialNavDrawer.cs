using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000CC")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class MaterialNavDrawer : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IEventSystemHandler
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000508")]
	[SerializeField]
	private Image m_BackgroundImage;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000509")]
	[SerializeField]
	private Image m_ShadowImage;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400050A")]
	[SerializeField]
	private GameObject m_PanelLayer;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400050B")]
	[SerializeField]
	private bool m_DarkenBackground;

	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x400050C")]
	[SerializeField]
	private bool m_TapBackgroundToClose;

	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x400050D")]
	[SerializeField]
	private bool m_OpenOnStart;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400050E")]
	[SerializeField]
	private float m_AnimationDuration;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400050F")]
	private MaterialUIScaler DCMEIHKCLKD;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000510")]
	private float DKAMKACCOAD;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000511")]
	private float NGMONBMCHCK;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000512")]
	private RectTransform LCCJFBKCPBN;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000513")]
	private GameObject IAMKANLACAP;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000514")]
	private RectTransform JAHGMLBJILO;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000515")]
	private CanvasGroup OCPAEBBMOJC;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000516")]
	private GameObject JDOPOOCJHCN;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000517")]
	private CanvasGroup FOBDFPALBBM;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000518")]
	private byte FEGMFMBCGKJ;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000519")]
	private float KCPINNAJDNO;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400051A")]
	private float OFFKIELFAFA;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400051B")]
	private Vector2 OMFFNKIOAEM;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400051C")]
	private float IDHONAHOKKK;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400051D")]
	private float IAAJOOHIKKJ;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400051E")]
	private Vector2 PJKOHKEHFAJ;

	[Token(Token = "0x170001E0")]
	public Image IHKMIJMPAAF
	{
		[Token(Token = "0x6001A4C")]
		[Address(RVA = "0xB029B1", Offset = "0xB029B1", VA = "0xB029B1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A34")]
		[Address(RVA = "0xB01EF6", Offset = "0xB01EF6", VA = "0xB01EF6")]
		set
		{
		}
	}

	[Token(Token = "0x170001E1")]
	public Image LMKPMDJNKDB
	{
		[Token(Token = "0x6001A73")]
		[Address(RVA = "0xB05074", Offset = "0xB05074", VA = "0xB05074")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A4F")]
		[Address(RVA = "0xB029C9", Offset = "0xB029C9", VA = "0xB029C9")]
		set
		{
		}
	}

	[Token(Token = "0x170001E2")]
	public GameObject JKNAJEEKMFN
	{
		[Token(Token = "0x6001A62")]
		[Address(RVA = "0xB03F55", Offset = "0xB03F55", VA = "0xB03F55")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A44")]
		[Address(RVA = "0xB0274C", Offset = "0xB0274C", VA = "0xB0274C")]
		set
		{
		}
	}

	[Token(Token = "0x170001E3")]
	public bool JEDLGKDNDKH
	{
		[Token(Token = "0x6001A26")]
		[Address(RVA = "0xB008F3", Offset = "0xB008F3", VA = "0xB008F3")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A2E")]
		[Address(RVA = "0xB01DE5", Offset = "0xB01DE5", VA = "0xB01DE5")]
		set
		{
		}
	}

	[Token(Token = "0x170001E4")]
	public bool ODDHFMOBEHP
	{
		[Token(Token = "0x6001A32")]
		[Address(RVA = "0xB01EE1", Offset = "0xB01EE1", VA = "0xB01EE1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A75")]
		[Address(RVA = "0xB051E1", Offset = "0xB051E1", VA = "0xB051E1")]
		set
		{
		}
	}

	[Token(Token = "0x170001E5")]
	public bool DPGLAOCAHLE
	{
		[Token(Token = "0x6001A3C")]
		[Address(RVA = "0xB02105", Offset = "0xB02105", VA = "0xB02105")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A5B")]
		[Address(RVA = "0xB03670", Offset = "0xB03670", VA = "0xB03670")]
		set
		{
		}
	}

	[Token(Token = "0x170001E6")]
	public float EAKPFFJJHKD
	{
		[Token(Token = "0x6001A52")]
		[Address(RVA = "0xB02D51", Offset = "0xB02D51", VA = "0xB02D51")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001A7D")]
		[Address(RVA = "0xB056A7", Offset = "0xB056A7", VA = "0xB056A7")]
		set
		{
		}
	}

	[Token(Token = "0x170001E7")]
	public MaterialUIScaler HPHCIPBEOMM
	{
		[Token(Token = "0x6001A42")]
		[Address(RVA = "0xB00BA0", Offset = "0xB00BA0", VA = "0xB00BA0")]
		get
		{
			//IL_0010: Expected Obj, but got I4
			bool flag = default;
			do
			{
				int num = 0;
			}
			while (!flag);
			Transform transform = default;
			if ((object)transform != null)
			{
			}
			return MaterialUIScaler.GetRootScaler((Transform)0);
		}
	}

	[SpecialName]
	[Token(Token = "0x6001A1F")]
	[Address(RVA = "0xB005DB", Offset = "0xB005DB", VA = "0xB005DB")]
	public GameObject PHBBPOKBGMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A20")]
	[Address(RVA = "0xB005E3", Offset = "0xB005E3", VA = "0xB005E3")]
	public bool BHLDBCBHPHI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A21")]
	[Address(RVA = "0xB005EC", Offset = "0xB005EC", VA = "0xB005EC")]
	public Image KKBKBMEHHAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A22")]
	[Address(RVA = "0xB005F4", Offset = "0xB005F4", VA = "0xB005F4")]
	public void BACAHILDEPM()
	{
	}

	[Token(Token = "0x6001A23")]
	[Address(RVA = "0xB006F7", Offset = "0xB006F7", VA = "0xB006F7")]
	private void Awake()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A24")]
	[Address(RVA = "0xB007E8", Offset = "0xB007E8", VA = "0xB007E8")]
	public float MMNLHBBKILA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A25")]
	[Address(RVA = "0xB007F0", Offset = "0xB007F0", VA = "0xB007F0")]
	public void JOHPOGCPCIM()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A27")]
	[Address(RVA = "0xB008FC", Offset = "0xB008FC", VA = "0xB008FC")]
	public GameObject EIHNNAOFPBM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A28")]
	[Address(RVA = "0xB00904", Offset = "0xB00904", VA = "0xB00904", Slot = "5")]
	public void OnDrag(PointerEventData POHHONDPJEJ)
	{
		//IL_0016: Invalid comparison between VT and I8
		int num = 0;
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler == null)
		{
		}
		if ((object)materialUIScaler == null)
		{
		}
		if (Vector2.downVector != (Vector2)(object)0)
		{
			int num2 = 0;
			if ((object)materialUIScaler != null)
			{
			}
		}
		int num3 = 0;
		if ((object)materialUIScaler != null)
		{
		}
	}

	[Token(Token = "0x6001A29")]
	[Address(RVA = "0xB00C54", Offset = "0xB00C54", VA = "0xB00C54")]
	private void IGIKGAGMENI()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num2 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		if (num2 < 0)
		{
			if (0 == 0)
			{
			}
			int num6 = 0;
			int num7 = 0;
			if (num6 == 0)
			{
			}
			int num8 = 0;
		}
		int num9 = 0;
		int num10 = 0;
		if (num9 == 0)
		{
		}
		int num11 = 0;
		if (num9 == 0)
		{
		}
		int num12 = 0;
	}

	[Token(Token = "0x6001A2A")]
	[Address(RVA = "0xB014F6", Offset = "0xB014F6", VA = "0xB014F6", Slot = "7")]
	public void MMFBGNCMODJ(PointerEventData POHHONDPJEJ)
	{
		//IL_0016: Invalid comparison between VT and I8
		int num = 0;
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler == null)
		{
		}
		if ((object)materialUIScaler == null)
		{
		}
		if (Vector2.downVector != (Vector2)(object)0)
		{
			int num2 = 0;
			if ((object)materialUIScaler != null)
			{
			}
		}
		int num3 = 0;
		if ((object)materialUIScaler != null)
		{
		}
	}

	[Token(Token = "0x6001A2B")]
	[Address(RVA = "0xB01846", Offset = "0xB01846", VA = "0xB01846")]
	private void EALFDBJMOBO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A2C")]
	[Address(RVA = "0xB01937", Offset = "0xB01937", VA = "0xB01937", Slot = "8")]
	public void PFEPDABBNDE(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6001A2D")]
	[Address(RVA = "0xB01C2D", Offset = "0xB01C2D", VA = "0xB01C2D", Slot = "9")]
	public void HGHCOGJEMFD(PointerEventData POHHONDPJEJ)
	{
		int num = 0;
	}

	[Token(Token = "0x6001A2F")]
	[Address(RVA = "0xB01DF1", Offset = "0xB01DF1", VA = "0xB01DF1")]
	public void PFDKKDEKKIF()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A30")]
	[Address(RVA = "0xB01ECD", Offset = "0xB01ECD", VA = "0xB01ECD")]
	public Image MCGAMDIPFJD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A31")]
	[Address(RVA = "0xB01ED5", Offset = "0xB01ED5", VA = "0xB01ED5")]
	public void PCGJGGNFNID(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A33")]
	[Address(RVA = "0xB01EEA", Offset = "0xB01EEA", VA = "0xB01EEA")]
	public void KAHFBBNEICE(Image PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A35")]
	[Address(RVA = "0xB01F02", Offset = "0xB01F02", VA = "0xB01F02")]
	public void BFDFEHBFKAM(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A36")]
	[Address(RVA = "0xB01F0E", Offset = "0xB01F0E", VA = "0xB01F0E")]
	public void EJIPNANDLOC(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A37")]
	[Address(RVA = "0xB01F1A", Offset = "0xB01F1A", VA = "0xB01F1A")]
	public bool EJINIFHNKLG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A38")]
	[Address(RVA = "0xB01F23", Offset = "0xB01F23", VA = "0xB01F23")]
	public void NAAGHJEBGJM(Image PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A39")]
	[Address(RVA = "0xB01F2F", Offset = "0xB01F2F", VA = "0xB01F2F")]
	public void EDGLJCBBHCG(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A3A")]
	[Address(RVA = "0xB01F3B", Offset = "0xB01F3B", VA = "0xB01F3B", Slot = "4")]
	public void OnBeginDrag(PointerEventData POHHONDPJEJ)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A3B")]
	[Address(RVA = "0xB020F9", Offset = "0xB020F9", VA = "0xB020F9")]
	public void GFCPDPEABPK(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A3D")]
	[Address(RVA = "0xB0210E", Offset = "0xB0210E", VA = "0xB0210E")]
	private void CKDFBLPJDDB()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001A3E")]
	[Address(RVA = "0xB0228B", Offset = "0xB0228B", VA = "0xB0228B")]
	public void ELKDOFPIIMH()
	{
		int num = 0;
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6001A3F")]
	[Address(RVA = "0xB023EE", Offset = "0xB023EE", VA = "0xB023EE")]
	public void BOCNACJHHLP()
	{
	}

	[Token(Token = "0x6001A40")]
	[Address(RVA = "0xB02415", Offset = "0xB02415", VA = "0xB02415")]
	public void OIMEHNIHDAI()
	{
		int num = 0;
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A41")]
	[Address(RVA = "0xB02578", Offset = "0xB02578", VA = "0xB02578")]
	public void BADJPHCGIFK(bool PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A43")]
	[Address(RVA = "0xB02584", Offset = "0xB02584", VA = "0xB02584")]
	private void IJJOJHANHHF()
	{
		int num = 0;
		int width = Screen.width;
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler == null)
		{
		}
		if ((object)materialUIScaler == null)
		{
		}
		int num2 = 0;
		if (width != 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001A45")]
	[Address(RVA = "0xB02758", Offset = "0xB02758", VA = "0xB02758")]
	public GameObject GBPJBFFMKJG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A46")]
	[Address(RVA = "0xB02698", Offset = "0xB02698", VA = "0xB02698")]
	public MaterialUIScaler BMAOFGOBPPA()
	{
		//IL_0010: Expected Obj, but got I4
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		Transform transform = default;
		if ((object)transform != null)
		{
		}
		return MaterialUIScaler.GetRootScaler((Transform)0);
	}

	[SpecialName]
	[Token(Token = "0x6001A47")]
	[Address(RVA = "0xB02760", Offset = "0xB02760", VA = "0xB02760")]
	public void BOBPGBEOCMO(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A48")]
	[Address(RVA = "0xB02770", Offset = "0xB02770", VA = "0xB02770")]
	public void FLMNLGDNKBI()
	{
		int num = 0;
		if (num == 0)
		{
		}
		int num2 = 0;
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		if (num == 0)
		{
		}
		int num3 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A49")]
	[Address(RVA = "0xB028C5", Offset = "0xB028C5", VA = "0xB028C5")]
	public Image JAOADFNPCKH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A4A")]
	[Address(RVA = "0xB028CD", Offset = "0xB028CD", VA = "0xB028CD")]
	public void BLGFAGBKBHL()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A4B")]
	[Address(RVA = "0xB029A9", Offset = "0xB029A9", VA = "0xB029A9")]
	public Image IJNNDPELIJM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A4D")]
	[Address(RVA = "0xB029B9", Offset = "0xB029B9", VA = "0xB029B9")]
	public void GBNKNPAEIKO(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A4E")]
	[Address(RVA = "0xB01CD1", Offset = "0xB01CD1", VA = "0xB01CD1")]
	private void ADBDLFGAIIN()
	{
		int num = 0;
		int width = Screen.width;
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler == null)
		{
		}
		if ((object)materialUIScaler == null)
		{
		}
		int num2 = 0;
		if (width != 0)
		{
		}
	}

	[Token(Token = "0x6001A50")]
	[Address(RVA = "0xB029D5", Offset = "0xB029D5", VA = "0xB029D5", Slot = "10")]
	public void HGGAAALPNAC(PointerEventData POHHONDPJEJ)
	{
		int num = 0;
	}

	[Token(Token = "0x6001A51")]
	[Address(RVA = "0xB02A79", Offset = "0xB02A79", VA = "0xB02A79")]
	private void Start()
	{
		int num = 0;
		int num2 = 0;
		if (num2 == 0)
		{
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001A53")]
	[Address(RVA = "0xB02D59", Offset = "0xB02D59", VA = "0xB02D59")]
	public bool CHJBMLMKDMK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A54")]
	[Address(RVA = "0xB02D62", Offset = "0xB02D62", VA = "0xB02D62")]
	public Image PGHECOFIIJJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A55")]
	[Address(RVA = "0xB02D6A", Offset = "0xB02D6A", VA = "0xB02D6A")]
	public void LBACBACHHMD(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A56")]
	[Address(RVA = "0xB02D76", Offset = "0xB02D76", VA = "0xB02D76")]
	public bool DHEAEGJPBPF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A57")]
	[Address(RVA = "0xB02D7F", Offset = "0xB02D7F", VA = "0xB02D7F")]
	private void NANDHOCEBBE()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num2 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		int num4 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		if (num2 < 0)
		{
			if (0 == 0)
			{
			}
			int num5 = 0;
			int num6 = 0;
			if (num5 == 0)
			{
			}
			int num7 = 0;
		}
		int num8 = 0;
		int num9 = 0;
		if (num8 == 0)
		{
		}
		int num10 = 0;
		if (num8 == 0)
		{
		}
		int num11 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001A58")]
	[Address(RVA = "0xB03629", Offset = "0xB03629", VA = "0xB03629")]
	public bool KCFABLIJANL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A59")]
	[Address(RVA = "0xB03632", Offset = "0xB03632", VA = "0xB03632")]
	public GameObject DAJEPAFMICN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A5A")]
	[Address(RVA = "0xB0363A", Offset = "0xB0363A", VA = "0xB0363A")]
	public MaterialNavDrawer()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A5C")]
	[Address(RVA = "0xB0367C", Offset = "0xB0367C", VA = "0xB0367C")]
	public void PIBHODBJKJF(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A5D")]
	[Address(RVA = "0xB01FE5", Offset = "0xB01FE5", VA = "0xB01FE5")]
	private void GJMOKCNNBCC()
	{
		int num = 0;
		int width = Screen.width;
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler == null)
		{
		}
		if ((object)materialUIScaler == null)
		{
		}
		int num2 = 0;
		if (width != 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6001A5E")]
	[Address(RVA = "0xB0368C", Offset = "0xB0368C", VA = "0xB0368C")]
	public void JKMGPGJCJBD(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A5F")]
	[Address(RVA = "0xB03698", Offset = "0xB03698", VA = "0xB03698")]
	public bool CIJPAONNPFH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A60")]
	[Address(RVA = "0xB036A1", Offset = "0xB036A1", VA = "0xB036A1")]
	private void BDKJKNFMMFI()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num2 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num3 = 0;
		if (num2 == 0)
		{
		}
		if (num2 == 0)
		{
		}
		int num4 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		if (num2 < 0)
		{
			if (0 == 0)
			{
			}
			int num5 = 0;
			int num6 = 0;
			if (num5 == 0)
			{
			}
			int num7 = 0;
		}
		int num8 = 0;
		int num9 = 0;
		if (num8 == 0)
		{
		}
		int num10 = 0;
		if (num8 == 0)
		{
		}
		int num11 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001A61")]
	[Address(RVA = "0xB03F4D", Offset = "0xB03F4D", VA = "0xB03F4D")]
	public Image DEABCKNGEKE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A63")]
	[Address(RVA = "0xB02BE8", Offset = "0xB02BE8", VA = "0xB02BE8")]
	public void Open()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A64")]
	[Address(RVA = "0xB03F5D", Offset = "0xB03F5D", VA = "0xB03F5D")]
	public void EPAPLPFGLNE(Image PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A65")]
	[Address(RVA = "0xB01ACA", Offset = "0xB01ACA", VA = "0xB01ACA")]
	public void KEGIKFNKDOA()
	{
		int num = 0;
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A66")]
	[Address(RVA = "0xB03F69", Offset = "0xB03F69", VA = "0xB03F69")]
	public GameObject NOBENMHNIJC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A67")]
	[Address(RVA = "0xB03F71", Offset = "0xB03F71", VA = "0xB03F71")]
	private void BPFMJGHKJLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A68")]
	[Address(RVA = "0xB04062", Offset = "0xB04062", VA = "0xB04062")]
	public MaterialUIScaler DOJFGEFMPHB()
	{
		//IL_0010: Expected Obj, but got I4
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		Transform transform = default;
		if ((object)transform != null)
		{
		}
		return MaterialUIScaler.FLMBGIBGLFM((Transform)0);
	}

	[Token(Token = "0x6001A69")]
	[Address(RVA = "0xB04116", Offset = "0xB04116", VA = "0xB04116")]
	private void PHLIKLLHPDJ()
	{
		int num = 0;
		if (0 == 0)
		{
		}
		int num2 = 0;
	}

	[Token(Token = "0x6001A6A")]
	[Address(RVA = "0xB0428B", Offset = "0xB0428B", VA = "0xB0428B", Slot = "11")]
	public void BFKELBJHKIB(PointerEventData POHHONDPJEJ)
	{
		//IL_0016: Invalid comparison between VT and I8
		int num = 0;
		MaterialUIScaler materialUIScaler = default;
		if ((object)materialUIScaler == null)
		{
		}
		if ((object)materialUIScaler == null)
		{
		}
		if (Vector2.downVector != (Vector2)(object)0)
		{
			int num2 = 0;
			if ((object)materialUIScaler != null)
			{
			}
		}
		int num3 = 0;
		if ((object)materialUIScaler != null)
		{
		}
	}

	[Token(Token = "0x6001A6B")]
	[Address(RVA = "0xB04527", Offset = "0xB04527", VA = "0xB04527")]
	private void Update()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (0 == 0)
		{
		}
		int num2 = 0;
		int num3 = 0;
		if (num3 == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		if (num3 < 0)
		{
			if (0 == 0)
			{
			}
			int num6 = 0;
			int num7 = 0;
			if (num6 == 0)
			{
			}
			int num8 = 0;
		}
		int num9 = 0;
		int num10 = 0;
		if (num9 == 0)
		{
		}
		int num11 = 0;
		if (num9 == 0)
		{
		}
		int num12 = 0;
	}

	[Token(Token = "0x6001A6C")]
	[Address(RVA = "0xB04DB5", Offset = "0xB04DB5", VA = "0xB04DB5", Slot = "6")]
	public void OnEndDrag(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6001A6D")]
	[Address(RVA = "0xB04F48", Offset = "0xB04F48", VA = "0xB04F48")]
	public void BackgroundTap()
	{
	}

	[Token(Token = "0x6001A6E")]
	[Address(RVA = "0xB04F6F", Offset = "0xB04F6F", VA = "0xB04F6F")]
	private void FJJFGANDKEE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001A6F")]
	[Address(RVA = "0xB0061B", Offset = "0xB0061B", VA = "0xB0061B")]
	public void Close()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6001A70")]
	[Address(RVA = "0xB00817", Offset = "0xB00817", VA = "0xB00817")]
	public void FNBEJPCLMBJ()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A71")]
	[Address(RVA = "0xB05060", Offset = "0xB05060", VA = "0xB05060")]
	public Image MIIFHJNEJDH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A72")]
	[Address(RVA = "0xB05068", Offset = "0xB05068", VA = "0xB05068")]
	public void BAPFCLLLEJP(Image PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A74")]
	[Address(RVA = "0xB0507C", Offset = "0xB0507C", VA = "0xB0507C")]
	public void LJEEAPGBDGJ()
	{
		int num = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
	}

	[SpecialName]
	[Token(Token = "0x6001A76")]
	[Address(RVA = "0xB051ED", Offset = "0xB051ED", VA = "0xB051ED")]
	public bool FOEAGDOPAAI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001A77")]
	[Address(RVA = "0xB01792", Offset = "0xB01792", VA = "0xB01792")]
	public MaterialUIScaler GAJJKBOKKNJ()
	{
		//IL_0010: Expected Obj, but got I4
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		Transform transform = default;
		if ((object)transform != null)
		{
		}
		return MaterialUIScaler.FLMBGIBGLFM((Transform)0);
	}

	[SpecialName]
	[Token(Token = "0x6001A78")]
	[Address(RVA = "0xB051F6", Offset = "0xB051F6", VA = "0xB051F6")]
	public void AAEPGBPDEIG(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001A79")]
	[Address(RVA = "0xB05206", Offset = "0xB05206", VA = "0xB05206", Slot = "12")]
	public void HODGNCADKAP(PointerEventData POHHONDPJEJ)
	{
	}

	[Token(Token = "0x6001A7A")]
	[Address(RVA = "0xB053A1", Offset = "0xB053A1", VA = "0xB053A1")]
	private void GOBOFFMFOFB()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[Token(Token = "0x6001A7B")]
	[Address(RVA = "0xB0551E", Offset = "0xB0551E", VA = "0xB0551E")]
	private void IJJHKPNGBDB()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6001A7C")]
	[Address(RVA = "0xB0569B", Offset = "0xB0569B", VA = "0xB0569B")]
	public void JNKKJEIMPKE(GameObject PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A7E")]
	[Address(RVA = "0xB056B7", Offset = "0xB056B7", VA = "0xB056B7")]
	public void HPPFLEKHCCO(bool PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001A7F")]
	[Address(RVA = "0xB056C3", Offset = "0xB056C3", VA = "0xB056C3")]
	public float EMNENLKPOMN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
