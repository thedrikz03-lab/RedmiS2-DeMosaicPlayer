using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x2000102")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class ToastManager : MonoBehaviour
{
	[Token(Token = "0x4000A9C")]
	private static ToastManager BBJJCEINFBN;

	[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000A9D")]
	[SerializeField]
	private bool m_KeepBetweenScenes;

	[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A9E")]
	[SerializeField]
	private Canvas m_ParentCanvas;

	[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000A9F")]
	[SerializeField]
	private int m_MaxQueueSize;

	[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AA0")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	[SerializeField]
	private float m_DefaultDuration;

	[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000AA1")]
	[SerializeField]
	private Color m_DefaultPanelColor;

	[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000AA2")]
	[SerializeField]
	private Color m_DefaultTextColor;

	[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000AA3")]
	[SerializeField]
	private int m_DefaultFontSize;

	[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AA4")]
	private Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> EDFFKKJGKDG;

	[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000AA5")]
	private bool JHLMCEJEANI;

	[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AA6")]
	private ToastAnimator CAGGOMLNPFA;

	[Token(Token = "0x170002F1")]
	private static ToastManager CKCJMDCMBGB
	{
		[Token(Token = "0x6002851")]
		[Address(RVA = "0xF0F4A4", Offset = "0xF0F4A4", VA = "0xF0F4A4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x600280E")]
	[Address(RVA = "0xF0C963", Offset = "0xF0C963", VA = "0xF0C963")]
	public static void OICAAMJACEA(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = OKOOHPMHBPF();
		if ((object)toastManager == null)
		{
		}
		if (toastManager.EDFFKKJGKDG == null)
		{
		}
		if ((object)PDPPKABDAOP() == null)
		{
		}
		int num = 0;
		bool flag = default;
		Canvas canvas = default;
		if (flag)
		{
			int num2 = 0;
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				ToastManager toastManager2 = PDPPKABDAOP();
				if ((object)toastManager2 == null)
				{
				}
				toastManager2.m_ParentCanvas = canvas;
			}
		}
		ToastManager toastManager3 = AMDIAFFCLEO();
		if ((object)toastManager3 == null)
		{
		}
		Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> eDFFKKJGKDG = toastManager3.EDFFKKJGKDG;
		int num4 = 0;
		if ((object)canvas == null)
		{
		}
		if ((object)BBGONFOHDKN() != null)
		{
		}
	}

	[Token(Token = "0x600280F")]
	[Address(RVA = "0xF0D18B", Offset = "0xF0D18B", VA = "0xF0D18B")]
	private void MIEAAEPMNMD()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6002810")]
	[Address(RVA = "0xF0CC04", Offset = "0xF0CC04", VA = "0xF0CC04")]
	private static ToastManager OKOOHPMHBPF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002811")]
	[Address(RVA = "0xF0CE2C", Offset = "0xF0CE2C", VA = "0xF0CE2C")]
	private static ToastManager AMDIAFFCLEO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002812")]
	[Address(RVA = "0xF0D3F8", Offset = "0xF0D3F8", VA = "0xF0D3F8")]
	private void KPMALNGPAHK()
	{
		int num = 0;
		if (num > 0 && num <= 0)
		{
		}
	}

	[Token(Token = "0x6002813")]
	[Address(RVA = "0xF0D6ED", Offset = "0xF0D6ED", VA = "0xF0D6ED")]
	private void HFFOPHOPBOK()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6002814")]
	[Address(RVA = "0xF0D95A", Offset = "0xF0D95A", VA = "0xF0D95A")]
	public static void OPBIFIHJFKC(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)CGDEPLMNPEI() == null)
		{
		}
		if ((object)KJDFFOEBMMC() == null)
		{
		}
		ToastManager toastManager = JALDGBPHBLJ();
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x6002815")]
	[Address(RVA = "0xF0E01E", Offset = "0xF0E01E", VA = "0xF0E01E")]
	private void LAMLECAJPLC()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6002816")]
	[Address(RVA = "0xF0E28B", Offset = "0xF0E28B", VA = "0xF0E28B")]
	private void OGKGGGMGFNM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002817")]
	[Address(RVA = "0xF0E3B6", Offset = "0xF0E3B6", VA = "0xF0E3B6")]
	private static ToastManager DEHJGEDFFKI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002818")]
	[Address(RVA = "0xF0E4CA", Offset = "0xF0E4CA", VA = "0xF0E4CA")]
	private void Awake()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6002819")]
	[Address(RVA = "0xF0E737", Offset = "0xF0E737", VA = "0xF0E737")]
	private void GPFFEKBNGPO()
	{
		int num = 0;
		if (num > 0 && num <= 0)
		{
		}
	}

	[Token(Token = "0x600281A")]
	[Address(RVA = "0xF0EA2C", Offset = "0xF0EA2C", VA = "0xF0EA2C")]
	private void EILKKNLEBCB()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x600281B")]
	[Address(RVA = "0xF0EC99", Offset = "0xF0EC99", VA = "0xF0EC99")]
	public static void CLDPAIHEKOI(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		if ((object)KNFFFMCIEBN() == null)
		{
		}
		ToastManager toastManager = AMDIAFFCLEO();
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x600281C")]
	[Address(RVA = "0xF08D71", Offset = "0xF08D71", VA = "0xF08D71")]
	public static bool BAFFGHGEKIK()
	{
		while (true)
		{
			ToastManager toastManager = AMDIAFFCLEO();
			if ((object)toastManager == null)
			{
			}
			toastManager.JHLMCEJEANI = false;
			if ((object)OKOOHPMHBPF() == null)
			{
			}
			ToastManager toastManager2 = BBGONFOHDKN();
			if ((object)toastManager2 == null)
			{
			}
			if (toastManager2.EDFFKKJGKDG == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x600281D")]
	[Address(RVA = "0xF0F12B", Offset = "0xF0F12B", VA = "0xF0F12B")]
	private void JEAHAKDCFCI()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x600281E")]
	[Address(RVA = "0xF0F398", Offset = "0xF0F398", VA = "0xF0F398")]
	public static void Show(string IODCMGHDMPO, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = CKCJMDCMBGB;
		if ((object)toastManager == null)
		{
		}
		float defaultDuration = toastManager.m_DefaultDuration;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		ToastManager toastManager2 = CKCJMDCMBGB;
		if ((object)toastManager2 == null)
		{
		}
		int defaultFontSize = toastManager2.m_DefaultFontSize;
	}

	[SpecialName]
	[Token(Token = "0x600281F")]
	[Address(RVA = "0xF0DC66", Offset = "0xF0DC66", VA = "0xF0DC66")]
	private static ToastManager JALDGBPHBLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002820")]
	[Address(RVA = "0xF0D2CD", Offset = "0xF0D2CD", VA = "0xF0D2CD")]
	private void BNOFKKDHJDD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002821")]
	[Address(RVA = "0xF0FA18", Offset = "0xF0FA18", VA = "0xF0FA18")]
	public static void Show(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		ToastManager toastManager = CKCJMDCMBGB;
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x6002822")]
	[Address(RVA = "0xF0FAFC", Offset = "0xF0FAFC", VA = "0xF0FAFC")]
	private void NMKGCFGIPCG()
	{
	}

	[Token(Token = "0x6002823")]
	[Address(RVA = "0xF0FB43", Offset = "0xF0FB43", VA = "0xF0FB43")]
	private void PJEOPDCGCDH()
	{
	}

	[Token(Token = "0x6002824")]
	[Address(RVA = "0xF0FB8A", Offset = "0xF0FB8A", VA = "0xF0FB8A")]
	private void PKGENDBPFDL()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6002825")]
	[Address(RVA = "0xF0FDF7", Offset = "0xF0FDF7", VA = "0xF0FDF7")]
	public ToastManager()
	{
		int num = 0;
		Color white = Color.white;
		Color black = Color.black;
	}

	[Token(Token = "0x6002826")]
	[Address(RVA = "0xF08C04", Offset = "0xF08C04", VA = "0xF08C04")]
	public static bool OnToastCompleted()
	{
		while (true)
		{
			ToastManager toastManager = CKCJMDCMBGB;
			if ((object)toastManager == null)
			{
			}
			toastManager.JHLMCEJEANI = false;
			if ((object)CKCJMDCMBGB == null)
			{
			}
			ToastManager toastManager2 = CKCJMDCMBGB;
			if ((object)toastManager2 == null)
			{
			}
			if (toastManager2.EDFFKKJGKDG == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6002827")]
	[Address(RVA = "0xF0ED7D", Offset = "0xF0ED7D", VA = "0xF0ED7D")]
	private static ToastManager KNFFFMCIEBN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002828")]
	[Address(RVA = "0xF0FFC2", Offset = "0xF0FFC2", VA = "0xF0FFC2")]
	public static void EPFOIEPHLNG(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = LDMJMALOLKK();
		if ((object)toastManager == null)
		{
		}
		if (toastManager.EDFFKKJGKDG == null)
		{
		}
		if ((object)JALDGBPHBLJ() == null)
		{
		}
		int num = 0;
		bool flag = default;
		Canvas canvas = default;
		if (flag)
		{
			int num2 = 0;
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				ToastManager toastManager2 = ELCKAFAFHID();
				if ((object)toastManager2 == null)
				{
				}
				toastManager2.m_ParentCanvas = canvas;
			}
		}
		ToastManager toastManager3 = BBGONFOHDKN();
		if ((object)toastManager3 == null)
		{
		}
		Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> eDFFKKJGKDG = toastManager3.EDFFKKJGKDG;
		int num4 = 0;
		if ((object)canvas == null)
		{
		}
		if ((object)CGDEPLMNPEI() != null)
		{
		}
	}

	[Token(Token = "0x6002829")]
	[Address(RVA = "0xF0E160", Offset = "0xF0E160", VA = "0xF0E160")]
	private void NFIHAKOEHEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600282A")]
	[Address(RVA = "0xF10649", Offset = "0xF10649", VA = "0xF10649")]
	private void JOFBGFKFFHJ()
	{
	}

	[SpecialName]
	[Token(Token = "0x600282B")]
	[Address(RVA = "0xF0DB52", Offset = "0xF0DB52", VA = "0xF0DB52")]
	private static ToastManager KJDFFOEBMMC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600282C")]
	[Address(RVA = "0xF10377", Offset = "0xF10377", VA = "0xF10377")]
	private static ToastManager ELCKAFAFHID()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600282D")]
	[Address(RVA = "0xF10263", Offset = "0xF10263", VA = "0xF10263")]
	private static ToastManager LDMJMALOLKK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600282E")]
	[Address(RVA = "0xF10690", Offset = "0xF10690", VA = "0xF10690")]
	public static void LJHGCKHAGGB(string IODCMGHDMPO, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = AMDIAFFCLEO();
		if ((object)toastManager == null)
		{
		}
		float defaultDuration = toastManager.m_DefaultDuration;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)PDPPKABDAOP() == null)
		{
		}
		ToastManager toastManager2 = KJDFFOEBMMC();
		if ((object)toastManager2 == null)
		{
		}
		int defaultFontSize = toastManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x600282F")]
	[Address(RVA = "0xF09B39", Offset = "0xF09B39", VA = "0xF09B39")]
	public static bool PCLLIPNOLHB()
	{
		while (true)
		{
			ToastManager toastManager = JALDGBPHBLJ();
			if ((object)toastManager == null)
			{
			}
			toastManager.JHLMCEJEANI = true;
			if ((object)CKCJMDCMBGB == null)
			{
			}
			ToastManager toastManager2 = CGDEPLMNPEI();
			if ((object)toastManager2 == null)
			{
			}
			if (toastManager2.EDFFKKJGKDG == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6002830")]
	[Address(RVA = "0xF10B78", Offset = "0xF10B78", VA = "0xF10B78")]
	private void GDDCKMFDEPC()
	{
	}

	[Token(Token = "0x6002831")]
	[Address(RVA = "0xF0EE91", Offset = "0xF0EE91", VA = "0xF0EE91")]
	public static void FMKFGGNNLKD(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = CGDEPLMNPEI();
		if ((object)toastManager == null)
		{
		}
		if (toastManager.EDFFKKJGKDG == null)
		{
		}
		if ((object)KJDFFOEBMMC() == null)
		{
		}
		int num = 0;
		bool flag = default;
		Canvas canvas = default;
		if (flag)
		{
			int num2 = 0;
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				ToastManager toastManager2 = KJDFFOEBMMC();
				if ((object)toastManager2 == null)
				{
				}
				toastManager2.m_ParentCanvas = canvas;
			}
		}
		ToastManager toastManager3 = PDPPKABDAOP();
		if ((object)toastManager3 == null)
		{
		}
		Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> eDFFKKJGKDG = toastManager3.EDFFKKJGKDG;
		int num4 = 0;
		if ((object)canvas == null)
		{
		}
		if ((object)COBIFHGHGIO() != null)
		{
		}
	}

	[Token(Token = "0x6002832")]
	[Address(RVA = "0xF10CD3", Offset = "0xF10CD3", VA = "0xF10CD3")]
	private void ACMIIDOPCGO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002833")]
	[Address(RVA = "0xF10FBD", Offset = "0xF10FBD", VA = "0xF10FBD")]
	private void HFFFLGDMJGF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002834")]
	[Address(RVA = "0xF112A6", Offset = "0xF112A6", VA = "0xF112A6")]
	public static void OBGAGKCGKFD(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)PDPPKABDAOP() == null)
		{
		}
		if ((object)OKOOHPMHBPF() == null)
		{
		}
		ToastManager toastManager = DEHJGEDFFKI();
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x6002835")]
	[Address(RVA = "0xF1138A", Offset = "0xF1138A", VA = "0xF1138A")]
	public static void JKKGANPBJHN(string IODCMGHDMPO, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = KJDFFOEBMMC();
		if ((object)toastManager == null)
		{
		}
		float defaultDuration = toastManager.m_DefaultDuration;
		if ((object)COBIFHGHGIO() == null)
		{
		}
		if ((object)KJDFFOEBMMC() == null)
		{
		}
		ToastManager toastManager2 = LDMJMALOLKK();
		if ((object)toastManager2 == null)
		{
		}
		int defaultFontSize = toastManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x6002836")]
	[Address(RVA = "0xF11496", Offset = "0xF11496", VA = "0xF11496")]
	private void NLLADKEFAAO()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6002837")]
	[Address(RVA = "0xF115D8", Offset = "0xF115D8", VA = "0xF115D8")]
	private void HOGFDOMFBEM(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002838")]
	[Address(RVA = "0xF11796", Offset = "0xF11796", VA = "0xF11796")]
	private void DCDCBMMOBGO(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002839")]
	[Address(RVA = "0xF10BBF", Offset = "0xF10BBF", VA = "0xF10BBF")]
	private static ToastManager COBIFHGHGIO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600283A")]
	[Address(RVA = "0xF0F26D", Offset = "0xF0F26D", VA = "0xF0F26D")]
	private void NOLIAOBEPFI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600283B")]
	[Address(RVA = "0xF10DFE", Offset = "0xF10DFE", VA = "0xF10DFE")]
	private void NBDNCGCPPKP(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600283C")]
	[Address(RVA = "0xF11955", Offset = "0xF11955", VA = "0xF11955")]
	private void HIJGJBIGMDJ()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x600283D")]
	[Address(RVA = "0xF11A97", Offset = "0xF11A97", VA = "0xF11A97")]
	public static void MPPDGGIFBIE(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = ELCKAFAFHID();
		if ((object)toastManager == null)
		{
		}
		if (toastManager.EDFFKKJGKDG == null)
		{
		}
		if ((object)ELCKAFAFHID() == null)
		{
		}
		int num = 0;
		bool flag = default;
		Canvas canvas = default;
		if (flag)
		{
			int num2 = 0;
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				ToastManager toastManager2 = CGDEPLMNPEI();
				if ((object)toastManager2 == null)
				{
				}
				toastManager2.m_ParentCanvas = canvas;
			}
		}
		ToastManager toastManager3 = BBGONFOHDKN();
		if ((object)toastManager3 == null)
		{
		}
		Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> eDFFKKJGKDG = toastManager3.EDFFKKJGKDG;
		int num4 = 0;
		if ((object)canvas == null)
		{
		}
		if ((object)COBIFHGHGIO() != null)
		{
		}
	}

	[Token(Token = "0x600283E")]
	[Address(RVA = "0xF11E69", Offset = "0xF11E69", VA = "0xF11E69")]
	private void EFCGCOKLPBA()
	{
	}

	[SpecialName]
	[Token(Token = "0x600283F")]
	[Address(RVA = "0xF0CD18", Offset = "0xF0CD18", VA = "0xF0CD18")]
	private static ToastManager PDPPKABDAOP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002840")]
	[Address(RVA = "0xF11EB0", Offset = "0xF11EB0", VA = "0xF11EB0")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6002841")]
	[Address(RVA = "0xF0FE8B", Offset = "0xF0FE8B", VA = "0xF0FE8B")]
	private void JNDIENMNGIB()
	{
		int num = 0;
		if (num > 0 && num <= 0)
		{
		}
	}

	[Token(Token = "0x6002842")]
	[Address(RVA = "0xF0D054", Offset = "0xF0D054", VA = "0xF0D054")]
	private void LCCCDGPAHEC()
	{
		int num = 0;
		if (num > 0 && num <= 0)
		{
		}
	}

	[Token(Token = "0x6002843")]
	[Address(RVA = "0xF0E60C", Offset = "0xF0E60C", VA = "0xF0E60C")]
	private void OGFEKCEHHMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002844")]
	[Address(RVA = "0xF11EF7", Offset = "0xF11EF7", VA = "0xF11EF7")]
	private void NBCEKFGFLIJ()
	{
	}

	[Token(Token = "0x6002845")]
	[Address(RVA = "0xF0FCCC", Offset = "0xF0FCCC", VA = "0xF0FCCC")]
	private void LBPKMCOOMFG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002846")]
	[Address(RVA = "0xF11F3E", Offset = "0xF11F3E", VA = "0xF11F3E")]
	private void GDDIPENNGML()
	{
	}

	[SpecialName]
	[Token(Token = "0x6002847")]
	[Address(RVA = "0xF0CF40", Offset = "0xF0CF40", VA = "0xF0CF40")]
	private static ToastManager BBGONFOHDKN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002848")]
	[Address(RVA = "0xF11D32", Offset = "0xF11D32", VA = "0xF11D32")]
	private void MBHMAIOOLEI()
	{
		int num = 0;
		if (num > 0 && num <= 0)
		{
		}
	}

	[Token(Token = "0x6002849")]
	[Address(RVA = "0xF0DD7A", Offset = "0xF0DD7A", VA = "0xF0DD7A")]
	public static void MFCEBLKMGKN(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = KNFFFMCIEBN();
		if ((object)toastManager == null)
		{
		}
		if (toastManager.EDFFKKJGKDG == null)
		{
		}
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		int num = 0;
		bool flag = default;
		Canvas canvas = default;
		if (flag)
		{
			int num2 = 0;
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				ToastManager toastManager2 = AMDIAFFCLEO();
				if ((object)toastManager2 == null)
				{
				}
				toastManager2.m_ParentCanvas = canvas;
			}
		}
		ToastManager toastManager3 = KNFFFMCIEBN();
		if ((object)toastManager3 == null)
		{
		}
		Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> eDFFKKJGKDG = toastManager3.EDFFKKJGKDG;
		int num4 = 0;
		if ((object)canvas == null)
		{
		}
		if ((object)OKOOHPMHBPF() != null)
		{
		}
	}

	[Token(Token = "0x600284A")]
	[Address(RVA = "0xF11F85", Offset = "0xF11F85", VA = "0xF11F85")]
	public static void JHGNINDLHMI(string IODCMGHDMPO, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = ELCKAFAFHID();
		if ((object)toastManager == null)
		{
		}
		float defaultDuration = toastManager.m_DefaultDuration;
		if ((object)BBGONFOHDKN() == null)
		{
		}
		if ((object)BBGONFOHDKN() == null)
		{
		}
		ToastManager toastManager2 = DEHJGEDFFKI();
		if ((object)toastManager2 == null)
		{
		}
		int defaultFontSize = toastManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x600284B")]
	[Address(RVA = "0xF0EB6E", Offset = "0xF0EB6E", VA = "0xF0EB6E")]
	private void JJNIPOLAOOJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600284C")]
	[Address(RVA = "0xF12091", Offset = "0xF12091", VA = "0xF12091")]
	public static void LMIBJEMKCOI(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)KJDFFOEBMMC() == null)
		{
		}
		if ((object)CGDEPLMNPEI() == null)
		{
		}
		ToastManager toastManager = OKOOHPMHBPF();
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x600284D")]
	[Address(RVA = "0xF12175", Offset = "0xF12175", VA = "0xF12175")]
	public static void FHGEKPONJHE(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)JALDGBPHBLJ() == null)
		{
		}
		if ((object)ELCKAFAFHID() == null)
		{
		}
		ToastManager toastManager = COBIFHGHGIO();
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x600284E")]
	[Address(RVA = "0xF12259", Offset = "0xF12259", VA = "0xF12259")]
	private void AMHPJCEHEEB()
	{
	}

	[Token(Token = "0x600284F")]
	[Address(RVA = "0xF1048B", Offset = "0xF1048B", VA = "0xF1048B")]
	private void AGFMOFMEAJA(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002850")]
	[Address(RVA = "0xF122A0", Offset = "0xF122A0", VA = "0xF122A0")]
	public static void PFHLOKONBKL(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)AMDIAFFCLEO() == null)
		{
		}
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		ToastManager toastManager = DEHJGEDFFKI();
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x6002852")]
	[Address(RVA = "0xF0D52F", Offset = "0xF0D52F", VA = "0xF0D52F")]
	private void CIPJFCFOHGP(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002853")]
	[Address(RVA = "0xF12384", Offset = "0xF12384", VA = "0xF12384")]
	private void CEPJBAKMPBL()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6002854")]
	[Address(RVA = "0xF0DA3E", Offset = "0xF0DA3E", VA = "0xF0DA3E")]
	private static ToastManager CGDEPLMNPEI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002855")]
	[Address(RVA = "0xF124C6", Offset = "0xF124C6", VA = "0xF124C6")]
	private void BMKEIDKEOBP()
	{
	}

	[Token(Token = "0x6002856")]
	[Address(RVA = "0xF1250D", Offset = "0xF1250D", VA = "0xF1250D")]
	private void KJELCBCIPDD()
	{
		if (0 <= 0)
		{
		}
	}

	[Token(Token = "0x6002857")]
	[Address(RVA = "0xF1079C", Offset = "0xF1079C", VA = "0xF1079C")]
	public static void OJGACNCNPFA(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = AMDIAFFCLEO();
		if ((object)toastManager == null)
		{
		}
		if (toastManager.EDFFKKJGKDG == null)
		{
		}
		if ((object)COBIFHGHGIO() == null)
		{
		}
		int num = 0;
		bool flag = default;
		Canvas canvas = default;
		if (flag)
		{
			int num2 = 0;
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				ToastManager toastManager2 = LDMJMALOLKK();
				if ((object)toastManager2 == null)
				{
				}
				toastManager2.m_ParentCanvas = canvas;
			}
		}
		ToastManager toastManager3 = LDMJMALOLKK();
		if ((object)toastManager3 == null)
		{
		}
		Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> eDFFKKJGKDG = toastManager3.EDFFKKJGKDG;
		int num4 = 0;
		if ((object)canvas == null)
		{
		}
		if ((object)KJDFFOEBMMC() != null)
		{
		}
	}

	[Token(Token = "0x6002858")]
	[Address(RVA = "0xF10A40", Offset = "0xF10A40", VA = "0xF10A40")]
	private void IKDNPMMJDFD()
	{
		if (0 <= 0)
		{
		}
	}

	[Token(Token = "0x6002859")]
	[Address(RVA = "0xF1277D", Offset = "0xF1277D", VA = "0xF1277D")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600285A")]
	[Address(RVA = "0xF127C4", Offset = "0xF127C4", VA = "0xF127C4")]
	private void ENPCJHPKOAK()
	{
	}

	[Token(Token = "0x600285B")]
	[Address(RVA = "0xF0D82F", Offset = "0xF0D82F", VA = "0xF0D82F")]
	private void ENPFBBHOPIA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600285C")]
	[Address(RVA = "0xF1280B", Offset = "0xF1280B", VA = "0xF1280B")]
	public static void ELFEFEKJDEN(string IODCMGHDMPO, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = AMDIAFFCLEO();
		if ((object)toastManager == null)
		{
		}
		float defaultDuration = toastManager.m_DefaultDuration;
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		if ((object)KNFFFMCIEBN() == null)
		{
		}
		ToastManager toastManager2 = ELCKAFAFHID();
		if ((object)toastManager2 == null)
		{
		}
		int defaultFontSize = toastManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x600285D")]
	[Address(RVA = "0xF12917", Offset = "0xF12917", VA = "0xF12917")]
	private void KAKPFLNFHBN()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x600285E")]
	[Address(RVA = "0xF12A59", Offset = "0xF12A59", VA = "0xF12A59")]
	private void MFNKNODPDBD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600285F")]
	[Address(RVA = "0xF12B84", Offset = "0xF12B84", VA = "0xF12B84")]
	public static void NHENMBMOLHD(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)PDPPKABDAOP() == null)
		{
		}
		ToastManager toastManager = CGDEPLMNPEI();
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x6002860")]
	[Address(RVA = "0xF0F5B8", Offset = "0xF0F5B8", VA = "0xF0F5B8")]
	public static void Show(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = CKCJMDCMBGB;
		if ((object)toastManager == null)
		{
		}
		if (toastManager.EDFFKKJGKDG == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		int num = 0;
		bool flag = default;
		Canvas canvas = default;
		if (flag)
		{
			int num2 = 0;
			MaterialUIScaler materialUIScaler = default;
			if ((object)materialUIScaler == null)
			{
			}
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				ToastManager toastManager2 = CKCJMDCMBGB;
				if ((object)toastManager2 == null)
				{
				}
				toastManager2.m_ParentCanvas = canvas;
			}
		}
		ToastManager toastManager3 = CKCJMDCMBGB;
		if ((object)toastManager3 == null)
		{
		}
		Queue<KeyValuePair<LGDMPEOCKGM, Canvas>> eDFFKKJGKDG = toastManager3.EDFFKKJGKDG;
		int num4 = 0;
		if ((object)canvas == null)
		{
		}
		if ((object)CKCJMDCMBGB != null)
		{
		}
	}

	[Token(Token = "0x6002861")]
	[Address(RVA = "0xF12C68", Offset = "0xF12C68", VA = "0xF12C68")]
	public static void HJLIBKKGAEN(string IODCMGHDMPO, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = KJDFFOEBMMC();
		if ((object)toastManager == null)
		{
		}
		float defaultDuration = toastManager.m_DefaultDuration;
		if ((object)OKOOHPMHBPF() == null)
		{
		}
		if ((object)OKOOHPMHBPF() == null)
		{
		}
		ToastManager toastManager2 = OKOOHPMHBPF();
		if ((object)toastManager2 == null)
		{
		}
		int defaultFontSize = toastManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x6002862")]
	[Address(RVA = "0xF0F859", Offset = "0xF0F859", VA = "0xF0F859")]
	private void POLHBGBKIMP(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002863")]
	[Address(RVA = "0xF12D74", Offset = "0xF12D74", VA = "0xF12D74")]
	public static void MFPIOPKJNKM(string IODCMGHDMPO, [Optional] Transform IEPPGOFKLBN)
	{
		ToastManager toastManager = KJDFFOEBMMC();
		if ((object)toastManager == null)
		{
		}
		float defaultDuration = toastManager.m_DefaultDuration;
		if ((object)OKOOHPMHBPF() == null)
		{
		}
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		ToastManager toastManager2 = CKCJMDCMBGB;
		if ((object)toastManager2 == null)
		{
		}
		int defaultFontSize = toastManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x6002864")]
	[Address(RVA = "0xF12E80", Offset = "0xF12E80", VA = "0xF12E80")]
	private void EJKFFMAHGMJ()
	{
	}

	[Token(Token = "0x6002865")]
	[Address(RVA = "0xF12EC7", Offset = "0xF12EC7", VA = "0xF12EC7")]
	private void EMEMLBEKCNC()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x6002866")]
	[Address(RVA = "0xF13009", Offset = "0xF13009", VA = "0xF13009")]
	private void LIPJKIPEBKJ()
	{
	}

	[Token(Token = "0x6002867")]
	[Address(RVA = "0xF12645", Offset = "0xF12645", VA = "0xF12645")]
	private void IAIKBGBCNIH()
	{
		if (0 <= 0)
		{
		}
	}

	[Token(Token = "0x6002868")]
	[Address(RVA = "0xF0E86E", Offset = "0xF0E86E", VA = "0xF0E86E")]
	private void PFGMLCLNDBA(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002869")]
	[Address(RVA = "0xF13050", Offset = "0xF13050", VA = "0xF13050")]
	public static void GPPAMMEAPAO(string IODCMGHDMPO, float HIFDILDAMNE, [Optional] Transform IEPPGOFKLBN)
	{
		if ((object)COBIFHGHGIO() == null)
		{
		}
		if ((object)BBGONFOHDKN() == null)
		{
		}
		ToastManager toastManager = CKCJMDCMBGB;
		if ((object)toastManager == null)
		{
		}
		int defaultFontSize = toastManager.m_DefaultFontSize;
	}

	[Token(Token = "0x600286A")]
	[Address(RVA = "0xF13134", Offset = "0xF13134", VA = "0xF13134")]
	private void BPHOJCPIECC()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x600286B")]
	[Address(RVA = "0xF110E8", Offset = "0xF110E8", VA = "0xF110E8")]
	private void OABGFCNCFAM(Canvas EBEAPKNMFFK)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600286C")]
	[Address(RVA = "0xF13276", Offset = "0xF13276", VA = "0xF13276")]
	private void IEHAFNMEDKD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600286D")]
	[Address(RVA = "0xF133A1", Offset = "0xF133A1", VA = "0xF133A1")]
	private void PECMKONCDFC()
	{
	}

	[Token(Token = "0x600286E")]
	[Address(RVA = "0xF088CB", Offset = "0xF088CB", VA = "0xF088CB")]
	public static bool AINMBLGJCOB()
	{
		while (true)
		{
			ToastManager toastManager = JALDGBPHBLJ();
			if ((object)toastManager == null)
			{
			}
			toastManager.JHLMCEJEANI = true;
			if ((object)COBIFHGHGIO() == null)
			{
			}
			ToastManager toastManager2 = COBIFHGHGIO();
			if ((object)toastManager2 == null)
			{
			}
			if (toastManager2.EDFFKKJGKDG == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x600286F")]
	[Address(RVA = "0xF133E8", Offset = "0xF133E8", VA = "0xF133E8")]
	private void IMCGHMEOEGA()
	{
	}
}
