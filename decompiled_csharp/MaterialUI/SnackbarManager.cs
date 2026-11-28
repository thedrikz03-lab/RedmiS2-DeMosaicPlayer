using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MaterialUI;

[Token(Token = "0x2000101")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class SnackbarManager : MonoBehaviour
{
	[Token(Token = "0x4000A90")]
	private static SnackbarManager BBJJCEINFBN;

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000A91")]
	[SerializeField]
	private bool m_KeepBetweenScenes;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A92")]
	[SerializeField]
	private Canvas m_ParentCanvas;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000A93")]
	[SerializeField]
	private int m_MaxQueueSize;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A94")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	private float m_DefaultDuration;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000A95")]
	[SerializeField]
	private Color m_DefaultPanelColor;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000A96")]
	[SerializeField]
	private Color m_DefaultTextColor;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000A97")]
	[SerializeField]
	private int m_DefaultFontSize;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A98")]
	private Queue<GDBPCBMOGFF> JCBFKCIBKEJ;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000A99")]
	private bool JHLMCEJEANI;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A9A")]
	private SnackbarAnimator CAGGOMLNPFA;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000A9B")]
	private bool JDBJCABHCBP;

	[Token(Token = "0x170002F0")]
	private static SnackbarManager CKCJMDCMBGB
	{
		[Token(Token = "0x60027D8")]
		[Address(RVA = "0xE68595", Offset = "0xE68595", VA = "0xE68595")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x60027A3")]
	[Address(RVA = "0xE6836D", Offset = "0xE6836D", VA = "0xE6836D")]
	private void HJAODNOFOEL()
	{
	}

	[Token(Token = "0x60027A4")]
	[Address(RVA = "0xE683B4", Offset = "0xE683B4", VA = "0xE683B4")]
	public static void Show(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = CKCJMDCMBGB;
		if ((object)snackbarManager == null)
		{
		}
		if (snackbarManager.JDBJCABHCBP || (object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager2 = CKCJMDCMBGB;
		if ((object)snackbarManager2 == null)
		{
		}
		if (snackbarManager2.JCBFKCIBKEJ == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager3 = CKCJMDCMBGB;
		if ((object)snackbarManager3 == null)
		{
		}
		Queue<GDBPCBMOGFF> jCBFKCIBKEJ = snackbarManager3.JCBFKCIBKEJ;
		int num = 0;
		if (jCBFKCIBKEJ == null)
		{
		}
		if ((object)CKCJMDCMBGB != null)
		{
		}
	}

	[Token(Token = "0x60027A5")]
	[Address(RVA = "0xE68AE4", Offset = "0xE68AE4", VA = "0xE68AE4")]
	private void NEGCAIEKFPE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x60027A6")]
	[Address(RVA = "0xE68C1E", Offset = "0xE68C1E", VA = "0xE68C1E")]
	private void CBKJPJIBJKA()
	{
	}

	[Token(Token = "0x60027A7")]
	[Address(RVA = "0xE68C65", Offset = "0xE68C65", VA = "0xE68C65")]
	public static void OICAAMJACEA(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = DEHJGEDFFKI();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)JALDGBPHBLJ() == null)
		{
		}
		if ((object)HILKPALHCKP() == null)
		{
		}
		SnackbarManager snackbarManager2 = KJICIDJANAF();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027A8")]
	[Address(RVA = "0xE698F5", Offset = "0xE698F5", VA = "0xE698F5")]
	private void PPAOMMHJDCF()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x60027A9")]
	[Address(RVA = "0xE69A2F", Offset = "0xE69A2F", VA = "0xE69A2F")]
	private void CKKECHKBPBA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027AA")]
	[Address(RVA = "0xE69AF5", Offset = "0xE69AF5", VA = "0xE69AF5")]
	public static void JKKGANPBJHN(string IODCMGHDMPO, float HIFDILDAMNE, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		if ((object)PMOECDKNJHC() == null)
		{
		}
		if ((object)KJICIDJANAF() == null)
		{
		}
		SnackbarManager snackbarManager = JAJMMLBMECC();
		if ((object)snackbarManager == null)
		{
		}
		int defaultFontSize = snackbarManager.m_DefaultFontSize;
	}

	[Token(Token = "0x60027AB")]
	[Address(RVA = "0xE6A29D", Offset = "0xE6A29D", VA = "0xE6A29D")]
	public static void IEAIPGKBFAH(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = DEHJGEDFFKI();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)JAJMMLBMECC() == null)
		{
		}
		if ((object)PMOECDKNJHC() == null)
		{
		}
		SnackbarManager snackbarManager2 = OBBBGOBMBHA();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027AC")]
	[Address(RVA = "0xE6A7FE", Offset = "0xE6A7FE", VA = "0xE6A7FE")]
	public static void BPDGMDFHDFN(string IODCMGHDMPO, float HIFDILDAMNE, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		if ((object)JAJMMLBMECC() == null)
		{
		}
		if ((object)CGDEPLMNPEI() == null)
		{
		}
		SnackbarManager snackbarManager = JALDGBPHBLJ();
		if ((object)snackbarManager == null)
		{
		}
		int defaultFontSize = snackbarManager.m_DefaultFontSize;
	}

	[Token(Token = "0x60027AD")]
	[Address(RVA = "0xE6AB5C", Offset = "0xE6AB5C", VA = "0xE6AB5C")]
	private void ANNGKKBHMDD()
	{
	}

	[SpecialName]
	[Token(Token = "0x60027AE")]
	[Address(RVA = "0xE69248", Offset = "0xE69248", VA = "0xE69248")]
	private static SnackbarManager HILKPALHCKP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027AF")]
	[Address(RVA = "0xE6ABA3", Offset = "0xE6ABA3", VA = "0xE6ABA3")]
	private void ELEBBLCMLGH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027B0")]
	[Address(RVA = "0xE6AC68", Offset = "0xE6AC68", VA = "0xE6AC68")]
	private void CGIPOFMMBMM()
	{
	}

	[Token(Token = "0x60027B1")]
	[Address(RVA = "0xE6ACAF", Offset = "0xE6ACAF", VA = "0xE6ACAF")]
	public static bool AHJKCPONJEC()
	{
		while (true)
		{
			SnackbarManager snackbarManager = HILKPALHCKP();
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = false;
			if ((object)JAJMMLBMECC() == null)
			{
			}
			SnackbarManager snackbarManager2 = KJICIDJANAF();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027B2")]
	[Address(RVA = "0xE6AE2D", Offset = "0xE6AE2D", VA = "0xE6AE2D")]
	public static void OBGAGKCGKFD(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = JAJMMLBMECC();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)PMOECDKNJHC() == null)
		{
		}
		SnackbarManager snackbarManager2 = PMOECDKNJHC();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027B3")]
	[Address(RVA = "0xE6AD67", Offset = "0xE6AD67", VA = "0xE6AD67")]
	private void OMCFFBDLGJO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027B4")]
	[Address(RVA = "0xE6AF44", Offset = "0xE6AF44", VA = "0xE6AF44")]
	private void IANAOHLMLNJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027B5")]
	[Address(RVA = "0xE69714", Offset = "0xE69714", VA = "0xE69714")]
	public static void JFIPFNKALBF(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = CKCJMDCMBGB;
		if ((object)snackbarManager == null)
		{
		}
		if (snackbarManager.JDBJCABHCBP || (object)KJICIDJANAF() == null)
		{
		}
		SnackbarManager snackbarManager2 = OBBBGOBMBHA();
		if ((object)snackbarManager2 == null)
		{
		}
		if (snackbarManager2.JCBFKCIBKEJ == null)
		{
		}
		if ((object)OBBBGOBMBHA() == null)
		{
		}
		SnackbarManager snackbarManager3 = HILKPALHCKP();
		if ((object)snackbarManager3 == null)
		{
		}
		Queue<GDBPCBMOGFF> jCBFKCIBKEJ = snackbarManager3.JCBFKCIBKEJ;
		int num = 0;
		if (jCBFKCIBKEJ == null)
		{
		}
		if ((object)OBBBGOBMBHA() != null)
		{
		}
	}

	[Token(Token = "0x60027B6")]
	[Address(RVA = "0xE6A0B9", Offset = "0xE6A0B9", VA = "0xE6A0B9")]
	public static void ACPMNBPIMID(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = KJICIDJANAF();
		if ((object)snackbarManager == null)
		{
		}
		if (snackbarManager.JDBJCABHCBP || (object)PMOECDKNJHC() == null)
		{
		}
		SnackbarManager snackbarManager2 = CGDEPLMNPEI();
		if ((object)snackbarManager2 == null)
		{
		}
		if (snackbarManager2.JCBFKCIBKEJ == null)
		{
		}
		if ((object)HILKPALHCKP() == null)
		{
		}
		SnackbarManager snackbarManager3 = PMOECDKNJHC();
		if ((object)snackbarManager3 == null)
		{
		}
		Queue<GDBPCBMOGFF> jCBFKCIBKEJ = snackbarManager3.JCBFKCIBKEJ;
		int num = 0;
		if (jCBFKCIBKEJ == null)
		{
		}
		if ((object)CGDEPLMNPEI() != null)
		{
		}
	}

	[Token(Token = "0x60027B7")]
	[Address(RVA = "0xE6B456", Offset = "0xE6B456", VA = "0xE6B456")]
	public static void Show(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = CKCJMDCMBGB;
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager2 = CKCJMDCMBGB;
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027B8")]
	[Address(RVA = "0xE6B56D", Offset = "0xE6B56D", VA = "0xE6B56D")]
	public static bool OnSnackbarCompleted()
	{
		while (true)
		{
			SnackbarManager snackbarManager = CKCJMDCMBGB;
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = false;
			if ((object)CKCJMDCMBGB == null)
			{
			}
			SnackbarManager snackbarManager2 = CKCJMDCMBGB;
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027B9")]
	[Address(RVA = "0xE6B625", Offset = "0xE6B625", VA = "0xE6B625")]
	private void MMJCJKEHLIB()
	{
	}

	[Token(Token = "0x60027BA")]
	[Address(RVA = "0xE6B66C", Offset = "0xE6B66C", VA = "0xE6B66C")]
	public static void IMAJNINHKCD(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027BB")]
	[Address(RVA = "0xE6B7DC", Offset = "0xE6B7DC", VA = "0xE6B7DC")]
	public static bool OKKAOJGIKJM()
	{
		while (true)
		{
			SnackbarManager snackbarManager = HILKPALHCKP();
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = true;
			if ((object)KJICIDJANAF() == null)
			{
			}
			SnackbarManager snackbarManager2 = KJICIDJANAF();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027BC")]
	[Address(RVA = "0xE6B894", Offset = "0xE6B894", VA = "0xE6B894")]
	public static bool EOACAIAGIOK()
	{
		while (true)
		{
			SnackbarManager snackbarManager = CKCJMDCMBGB;
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = false;
			if ((object)KJICIDJANAF() == null)
			{
			}
			SnackbarManager snackbarManager2 = HILKPALHCKP();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027BD")]
	[Address(RVA = "0xE6BA11", Offset = "0xE6BA11", VA = "0xE6BA11")]
	private void BAKPPJNOJAA()
	{
	}

	[Token(Token = "0x60027BE")]
	[Address(RVA = "0xE6BA58", Offset = "0xE6BA58", VA = "0xE6BA58")]
	public static void OODODFHLELM(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027BF")]
	[Address(RVA = "0xE6BAB1", Offset = "0xE6BAB1", VA = "0xE6BAB1")]
	public SnackbarManager()
	{
		int num = 0;
		Color color = CMAFGEEMMGP.POABHIMHPEJ;
	}

	[Token(Token = "0x60027C0")]
	[Address(RVA = "0xE6B00A", Offset = "0xE6B00A", VA = "0xE6B00A")]
	private void CMEGPOGOHAE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027C1")]
	[Address(RVA = "0xE6B94C", Offset = "0xE6B94C", VA = "0xE6B94C")]
	private void OHJPPPGMGMI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60027C2")]
	[Address(RVA = "0xE694AE", Offset = "0xE694AE", VA = "0xE694AE")]
	private static SnackbarManager KJICIDJANAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027C3")]
	[Address(RVA = "0xE6BBA3", Offset = "0xE6BBA3", VA = "0xE6BBA3")]
	private void PCKLLPJLGPG()
	{
	}

	[Token(Token = "0x60027C4")]
	[Address(RVA = "0xE68A1F", Offset = "0xE68A1F", VA = "0xE68A1F")]
	private void JNDIENMNGIB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027C5")]
	[Address(RVA = "0xE6BBEA", Offset = "0xE6BBEA", VA = "0xE6BBEA")]
	private void DBBIAFBAFAI()
	{
	}

	[Token(Token = "0x60027C6")]
	[Address(RVA = "0xE6BC31", Offset = "0xE6BC31", VA = "0xE6BC31")]
	private void IGNBHJKHALM()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x60027C7")]
	[Address(RVA = "0xE6BD6B", Offset = "0xE6BD6B", VA = "0xE6BD6B")]
	public static void BFGICCGOGKH(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027C8")]
	[Address(RVA = "0xE6BEDB", Offset = "0xE6BEDB", VA = "0xE6BEDB")]
	private void APDIEEGNOEH()
	{
	}

	[Token(Token = "0x60027C9")]
	[Address(RVA = "0xE6B6C5", Offset = "0xE6B6C5", VA = "0xE6B6C5")]
	public static void BIAEHAAHMHI(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = CKCJMDCMBGB;
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)JALDGBPHBLJ() == null)
		{
		}
		if ((object)CGDEPLMNPEI() == null)
		{
		}
		SnackbarManager snackbarManager2 = DEHJGEDFFKI();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027CA")]
	[Address(RVA = "0xE6C106", Offset = "0xE6C106", VA = "0xE6C106")]
	private void EOFAEJMOHGL()
	{
	}

	[Token(Token = "0x60027CB")]
	[Address(RVA = "0xE6C14D", Offset = "0xE6C14D", VA = "0xE6C14D")]
	public static void EDMDDEFIJDN(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = CGDEPLMNPEI();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		if ((object)KJICIDJANAF() == null)
		{
		}
		SnackbarManager snackbarManager2 = DEHJGEDFFKI();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027CC")]
	[Address(RVA = "0xE687FB", Offset = "0xE687FB", VA = "0xE687FB")]
	private void OGFEKCEHHMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027CD")]
	[Address(RVA = "0xE6C264", Offset = "0xE6C264", VA = "0xE6C264")]
	public static void CBPAMKLMMPL(string IODCMGHDMPO)
	{
	}

	[SpecialName]
	[Token(Token = "0x60027CE")]
	[Address(RVA = "0xE6A3B4", Offset = "0xE6A3B4", VA = "0xE6A3B4")]
	private static SnackbarManager OBBBGOBMBHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027CF")]
	[Address(RVA = "0xE6C2BD", Offset = "0xE6C2BD", VA = "0xE6C2BD")]
	private void BMKEIDKEOBP()
	{
	}

	[Token(Token = "0x60027D0")]
	[Address(RVA = "0xE6C304", Offset = "0xE6C304", VA = "0xE6C304")]
	private void OMGFKJHOAHE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027D1")]
	[Address(RVA = "0xE6C3CA", Offset = "0xE6C3CA", VA = "0xE6C3CA")]
	private void MFEHPGLCMPN()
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
	[Token(Token = "0x60027D2")]
	[Address(RVA = "0xE68FE2", Offset = "0xE68FE2", VA = "0xE68FE2")]
	private static SnackbarManager JALDGBPHBLJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027D3")]
	[Address(RVA = "0xE6C504", Offset = "0xE6C504", VA = "0xE6C504")]
	private void IBFGENEAPJF()
	{
	}

	[Token(Token = "0x60027D4")]
	[Address(RVA = "0xE6C54B", Offset = "0xE6C54B", VA = "0xE6C54B")]
	private void GPFFEKBNGPO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027D5")]
	[Address(RVA = "0xE6C610", Offset = "0xE6C610", VA = "0xE6C610")]
	private void ICACECFPHNB()
	{
	}

	[Token(Token = "0x60027D6")]
	[Address(RVA = "0xE6C657", Offset = "0xE6C657", VA = "0xE6C657")]
	private void NIDIOHOLACC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027D7")]
	[Address(RVA = "0xE6C87B", Offset = "0xE6C87B", VA = "0xE6C87B")]
	private void BCKHOKOLGAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027D9")]
	[Address(RVA = "0xE6CA9F", Offset = "0xE6CA9F", VA = "0xE6CA9F")]
	private void DJAAIEMHIJO()
	{
	}

	[Token(Token = "0x60027DA")]
	[Address(RVA = "0xE6CAE6", Offset = "0xE6CAE6", VA = "0xE6CAE6")]
	public static void CGENEBNHLHJ(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027DB")]
	[Address(RVA = "0xE6CC56", Offset = "0xE6CC56", VA = "0xE6CC56")]
	public static void DLICNAGNAHC(string IODCMGHDMPO, float HIFDILDAMNE, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		if ((object)PMOECDKNJHC() == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager = JAJMMLBMECC();
		if ((object)snackbarManager == null)
		{
		}
		int defaultFontSize = snackbarManager.m_DefaultFontSize;
	}

	[Token(Token = "0x60027DC")]
	[Address(RVA = "0xE6CF32", Offset = "0xE6CF32", VA = "0xE6CF32")]
	public static bool JAEAAHPBAFF()
	{
		while (true)
		{
			SnackbarManager snackbarManager = OBBBGOBMBHA();
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = false;
			if ((object)PMOECDKNJHC() == null)
			{
			}
			SnackbarManager snackbarManager2 = OBBBGOBMBHA();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027DD")]
	[Address(RVA = "0xE6A61A", Offset = "0xE6A61A", VA = "0xE6A61A")]
	public static void DNHMFGNGHPB(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = OBBBGOBMBHA();
		if ((object)snackbarManager == null)
		{
		}
		if (snackbarManager.JDBJCABHCBP || (object)CGDEPLMNPEI() == null)
		{
		}
		SnackbarManager snackbarManager2 = OBBBGOBMBHA();
		if ((object)snackbarManager2 == null)
		{
		}
		if (snackbarManager2.JCBFKCIBKEJ == null)
		{
		}
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		SnackbarManager snackbarManager3 = JALDGBPHBLJ();
		if ((object)snackbarManager3 == null)
		{
		}
		Queue<GDBPCBMOGFF> jCBFKCIBKEJ = snackbarManager3.JCBFKCIBKEJ;
		int num = 0;
		if (jCBFKCIBKEJ == null)
		{
		}
		if ((object)DEHJGEDFFKI() != null)
		{
		}
	}

	[Token(Token = "0x60027DE")]
	[Address(RVA = "0xE6CFEA", Offset = "0xE6CFEA", VA = "0xE6CFEA")]
	public static void IHDCMCPEHKK(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027DF")]
	[Address(RVA = "0xE6D043", Offset = "0xE6D043", VA = "0xE6D043")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60027E0")]
	[Address(RVA = "0xE6D08A", Offset = "0xE6D08A", VA = "0xE6D08A")]
	public static void PFCHKCBNKLM(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = JALDGBPHBLJ();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)JAJMMLBMECC() == null)
		{
		}
		SnackbarManager snackbarManager2 = CGDEPLMNPEI();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027E1")]
	[Address(RVA = "0xE6D1A1", Offset = "0xE6D1A1", VA = "0xE6D1A1")]
	public static void PCMKLMKGCJA(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = KJICIDJANAF();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		if ((object)DEHJGEDFFKI() == null)
		{
		}
		SnackbarManager snackbarManager2 = JALDGBPHBLJ();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027E2")]
	[Address(RVA = "0xE6D2B8", Offset = "0xE6D2B8", VA = "0xE6D2B8")]
	public static bool DHGEEMNGNLJ()
	{
		while (true)
		{
			SnackbarManager snackbarManager = CKCJMDCMBGB;
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = false;
			if ((object)HILKPALHCKP() == null)
			{
			}
			SnackbarManager snackbarManager2 = CGDEPLMNPEI();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027E3")]
	[Address(RVA = "0xE6D370", Offset = "0xE6D370", VA = "0xE6D370")]
	private void NNAEGLNCIGC()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x60027E4")]
	[Address(RVA = "0xE6D4AA", Offset = "0xE6D4AA", VA = "0xE6D4AA")]
	private void KLMCKIJMNOM()
	{
	}

	[Token(Token = "0x60027E5")]
	[Address(RVA = "0xE6D4F1", Offset = "0xE6D4F1", VA = "0xE6D4F1")]
	public static bool IIEONKCMELN()
	{
		while (true)
		{
			SnackbarManager snackbarManager = DEHJGEDFFKI();
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = true;
			if ((object)JAJMMLBMECC() == null)
			{
			}
			SnackbarManager snackbarManager2 = HILKPALHCKP();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027E6")]
	[Address(RVA = "0xE6D66F", Offset = "0xE6D66F", VA = "0xE6D66F")]
	private void CNOBDPGEGNB()
	{
	}

	[Token(Token = "0x60027E7")]
	[Address(RVA = "0xE6D6B6", Offset = "0xE6D6B6", VA = "0xE6D6B6")]
	private void EFDJJEJHEHC()
	{
	}

	[Token(Token = "0x60027E8")]
	[Address(RVA = "0xE6D6FD", Offset = "0xE6D6FD", VA = "0xE6D6FD")]
	public static void ALNJFKBFEHG(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027E9")]
	[Address(RVA = "0xE6D86D", Offset = "0xE6D86D", VA = "0xE6D86D")]
	public static void ADGPONFJLKM(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = DEHJGEDFFKI();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)JAJMMLBMECC() == null)
		{
		}
		if ((object)JAJMMLBMECC() == null)
		{
		}
		SnackbarManager snackbarManager2 = JALDGBPHBLJ();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027EA")]
	[Address(RVA = "0xE6BF22", Offset = "0xE6BF22", VA = "0xE6BF22")]
	public static void HNPKIJLLGLE(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = JALDGBPHBLJ();
		if ((object)snackbarManager == null)
		{
		}
		if (snackbarManager.JDBJCABHCBP || (object)JAJMMLBMECC() == null)
		{
		}
		SnackbarManager snackbarManager2 = JALDGBPHBLJ();
		if ((object)snackbarManager2 == null)
		{
		}
		if (snackbarManager2.JCBFKCIBKEJ == null)
		{
		}
		if ((object)KJICIDJANAF() == null)
		{
		}
		SnackbarManager snackbarManager3 = OBBBGOBMBHA();
		if ((object)snackbarManager3 == null)
		{
		}
		Queue<GDBPCBMOGFF> jCBFKCIBKEJ = snackbarManager3.JCBFKCIBKEJ;
		int num = 0;
		if (jCBFKCIBKEJ == null)
		{
		}
		if ((object)JAJMMLBMECC() != null)
		{
		}
	}

	[Token(Token = "0x60027EB")]
	[Address(RVA = "0xE6D984", Offset = "0xE6D984", VA = "0xE6D984")]
	public static bool LIJGBMNKFBD()
	{
		while (true)
		{
			SnackbarManager snackbarManager = JAJMMLBMECC();
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = true;
			if ((object)OBBBGOBMBHA() == null)
			{
			}
			SnackbarManager snackbarManager2 = OBBBGOBMBHA();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027EC")]
	[Address(RVA = "0xE6D756", Offset = "0xE6D756", VA = "0xE6D756")]
	public static void CHGDGIJPPML(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = KJICIDJANAF();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)CGDEPLMNPEI() == null)
		{
		}
		if ((object)HILKPALHCKP() == null)
		{
		}
		SnackbarManager snackbarManager2 = CGDEPLMNPEI();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x60027ED")]
	[Address(RVA = "0xE6DC20", Offset = "0xE6DC20", VA = "0xE6DC20")]
	private void CNPMADIFPNM()
	{
	}

	[Token(Token = "0x60027EE")]
	[Address(RVA = "0xE6DC67", Offset = "0xE6DC67", VA = "0xE6DC67")]
	private void JDAPJACMIEF()
	{
	}

	[SpecialName]
	[Token(Token = "0x60027EF")]
	[Address(RVA = "0xE6A8F6", Offset = "0xE6A8F6", VA = "0xE6A8F6")]
	private static SnackbarManager CGDEPLMNPEI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027F0")]
	[Address(RVA = "0xE6DCAE", Offset = "0xE6DCAE", VA = "0xE6DCAE")]
	public static void PPFLLOFFPKL(string IODCMGHDMPO, float HIFDILDAMNE, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		if ((object)JALDGBPHBLJ() == null)
		{
		}
		if ((object)JAJMMLBMECC() == null)
		{
		}
		SnackbarManager snackbarManager = DEHJGEDFFKI();
		if ((object)snackbarManager == null)
		{
		}
		int defaultFontSize = snackbarManager.m_DefaultFontSize;
	}

	[Token(Token = "0x60027F1")]
	[Address(RVA = "0xE6DDA6", Offset = "0xE6DDA6", VA = "0xE6DDA6")]
	private void FKHPDACCGMH()
	{
	}

	[Token(Token = "0x60027F2")]
	[Address(RVA = "0xE6DDED", Offset = "0xE6DDED", VA = "0xE6DDED")]
	public static void JHGNINDLHMI(string IODCMGHDMPO, float HIFDILDAMNE, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		if ((object)CGDEPLMNPEI() == null)
		{
		}
		if ((object)PMOECDKNJHC() == null)
		{
		}
		SnackbarManager snackbarManager = CKCJMDCMBGB;
		if ((object)snackbarManager == null)
		{
		}
		int defaultFontSize = snackbarManager.m_DefaultFontSize;
	}

	[Token(Token = "0x60027F3")]
	[Address(RVA = "0xE6DEE5", Offset = "0xE6DEE5", VA = "0xE6DEE5")]
	public static void Show(string IODCMGHDMPO, float HIFDILDAMNE, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager = CKCJMDCMBGB;
		if ((object)snackbarManager == null)
		{
		}
		int defaultFontSize = snackbarManager.m_DefaultFontSize;
	}

	[Token(Token = "0x60027F4")]
	[Address(RVA = "0xE6DFDD", Offset = "0xE6DFDD", VA = "0xE6DFDD")]
	private void LIFEHDHDFCH()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x60027F5")]
	[Address(RVA = "0xE6D5A9", Offset = "0xE6D5A9", VA = "0xE6D5A9")]
	private void FNMBEFMDLMG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027F6")]
	[Address(RVA = "0xE6E117", Offset = "0xE6E117", VA = "0xE6E117")]
	public static void Show(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027F7")]
	[Address(RVA = "0xE6E170", Offset = "0xE6E170", VA = "0xE6E170")]
	private void LCMJBPJMIGD()
	{
	}

	[Token(Token = "0x60027F8")]
	[Address(RVA = "0xE6E1B7", Offset = "0xE6E1B7", VA = "0xE6E1B7")]
	public static void CGAJPMOKBLK(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x60027F9")]
	[Address(RVA = "0xE6E210", Offset = "0xE6E210", VA = "0xE6E210")]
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

	[Token(Token = "0x60027FA")]
	[Address(RVA = "0xE6DA3C", Offset = "0xE6DA3C", VA = "0xE6DA3C")]
	public static void BAIHPGFGPHG(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = KJICIDJANAF();
		if ((object)snackbarManager == null)
		{
		}
		if (snackbarManager.JDBJCABHCBP || (object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager2 = HILKPALHCKP();
		if ((object)snackbarManager2 == null)
		{
		}
		if (snackbarManager2.JCBFKCIBKEJ == null)
		{
		}
		if ((object)KJICIDJANAF() == null)
		{
		}
		SnackbarManager snackbarManager3 = HILKPALHCKP();
		if ((object)snackbarManager3 == null)
		{
		}
		Queue<GDBPCBMOGFF> jCBFKCIBKEJ = snackbarManager3.JCBFKCIBKEJ;
		int num = 0;
		if (jCBFKCIBKEJ == null)
		{
		}
		if ((object)JALDGBPHBLJ() != null)
		{
		}
	}

	[Token(Token = "0x60027FB")]
	[Address(RVA = "0xE6E34A", Offset = "0xE6E34A", VA = "0xE6E34A")]
	public static bool JNKAMLFMDJO()
	{
		while (true)
		{
			SnackbarManager snackbarManager = KJICIDJANAF();
			if ((object)snackbarManager == null)
			{
			}
			snackbarManager.JHLMCEJEANI = false;
			if ((object)DEHJGEDFFKI() == null)
			{
			}
			SnackbarManager snackbarManager2 = CGDEPLMNPEI();
			if ((object)snackbarManager2 == null)
			{
			}
			if (snackbarManager2.JCBFKCIBKEJ == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x60027FC")]
	[Address(RVA = "0xE6B22E", Offset = "0xE6B22E", VA = "0xE6B22E")]
	private void MBKCJOBEPFJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60027FD")]
	[Address(RVA = "0xE6CD4E", Offset = "0xE6CD4E", VA = "0xE6CD4E")]
	public static void EPFOIEPHLNG(string IODCMGHDMPO, float HIFDILDAMNE, Color NJANKNDACJM, Color EAEJNIGKCGN, int HIFOGABACML, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = OBBBGOBMBHA();
		if ((object)snackbarManager == null)
		{
		}
		if (snackbarManager.JDBJCABHCBP || (object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager2 = OBBBGOBMBHA();
		if ((object)snackbarManager2 == null)
		{
		}
		if (snackbarManager2.JCBFKCIBKEJ == null)
		{
		}
		if ((object)KJICIDJANAF() == null)
		{
		}
		SnackbarManager snackbarManager3 = PMOECDKNJHC();
		if ((object)snackbarManager3 == null)
		{
		}
		Queue<GDBPCBMOGFF> jCBFKCIBKEJ = snackbarManager3.JCBFKCIBKEJ;
		int num = 0;
		if (jCBFKCIBKEJ == null)
		{
		}
		if ((object)DEHJGEDFFKI() != null)
		{
		}
	}

	[Token(Token = "0x60027FE")]
	[Address(RVA = "0xE6E402", Offset = "0xE6E402", VA = "0xE6E402")]
	public static void LDOKKPINPEC(string IODCMGHDMPO, float HIFDILDAMNE, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		if ((object)KJICIDJANAF() == null)
		{
		}
		if ((object)HILKPALHCKP() == null)
		{
		}
		SnackbarManager snackbarManager = KJICIDJANAF();
		if ((object)snackbarManager == null)
		{
		}
		int defaultFontSize = snackbarManager.m_DefaultFontSize;
	}

	[SpecialName]
	[Token(Token = "0x60027FF")]
	[Address(RVA = "0xE69E53", Offset = "0xE69E53", VA = "0xE69E53")]
	private static SnackbarManager JAJMMLBMECC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002800")]
	[Address(RVA = "0xE6CB3F", Offset = "0xE6CB3F", VA = "0xE6CB3F")]
	public static void POLGLOPHICH(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = CKCJMDCMBGB;
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)JALDGBPHBLJ() == null)
		{
		}
		if ((object)KJICIDJANAF() == null)
		{
		}
		SnackbarManager snackbarManager2 = CKCJMDCMBGB;
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x6002801")]
	[Address(RVA = "0xE6E4FA", Offset = "0xE6E4FA", VA = "0xE6E4FA")]
	private void JLJHMOJAMEK()
	{
	}

	[Token(Token = "0x6002802")]
	[Address(RVA = "0xE6E541", Offset = "0xE6E541", VA = "0xE6E541")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6002803")]
	[Address(RVA = "0xE6E588", Offset = "0xE6E588", VA = "0xE6E588")]
	public static void EOBPJANIJFP(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x6002804")]
	[Address(RVA = "0xE6E5E1", Offset = "0xE6E5E1", VA = "0xE6E5E1")]
	public static void ICIFAAGPNAL(string IODCMGHDMPO)
	{
	}

	[Token(Token = "0x6002805")]
	[Address(RVA = "0xE6E751", Offset = "0xE6E751", VA = "0xE6E751")]
	private void CNMKFMHIILJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002806")]
	[Address(RVA = "0xE69BED", Offset = "0xE69BED", VA = "0xE69BED")]
	private static SnackbarManager PMOECDKNJHC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6002807")]
	[Address(RVA = "0xE68D7C", Offset = "0xE68D7C", VA = "0xE68D7C")]
	private static SnackbarManager DEHJGEDFFKI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6002808")]
	[Address(RVA = "0xE6E63A", Offset = "0xE6E63A", VA = "0xE6E63A")]
	public static void OHNOMEOMCAP(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = HILKPALHCKP();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)CKCJMDCMBGB == null)
		{
		}
		if ((object)CKCJMDCMBGB == null)
		{
		}
		SnackbarManager snackbarManager2 = CKCJMDCMBGB;
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x6002809")]
	[Address(RVA = "0xE6BDC4", Offset = "0xE6BDC4", VA = "0xE6BDC4")]
	public static void JBEIJGLJNED(string IODCMGHDMPO, string CJKMPLAMPOC, Action AKBMJDCGJJC)
	{
		SnackbarManager snackbarManager = KJICIDJANAF();
		if ((object)snackbarManager == null)
		{
		}
		float defaultDuration = snackbarManager.m_DefaultDuration;
		if ((object)KJICIDJANAF() == null)
		{
		}
		if ((object)HILKPALHCKP() == null)
		{
		}
		SnackbarManager snackbarManager2 = JAJMMLBMECC();
		if ((object)snackbarManager2 == null)
		{
		}
		int defaultFontSize = snackbarManager2.m_DefaultFontSize;
	}

	[Token(Token = "0x600280A")]
	[Address(RVA = "0xE6E979", Offset = "0xE6E979", VA = "0xE6E979")]
	private void OGDNDPLACIF()
	{
	}

	[Token(Token = "0x600280B")]
	[Address(RVA = "0xE6E9C0", Offset = "0xE6E9C0", VA = "0xE6E9C0")]
	private void NFGKPMNECJK()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
		}
		int num3 = 0;
	}

	[Token(Token = "0x600280C")]
	[Address(RVA = "0xE6EAFA", Offset = "0xE6EAFA", VA = "0xE6EAFA")]
	private void JJGOHFOMFND()
	{
	}

	[Token(Token = "0x600280D")]
	[Address(RVA = "0xE6EB41", Offset = "0xE6EB41", VA = "0xE6EB41")]
	public static void OHJJOOPAPJG(string IODCMGHDMPO)
	{
	}
}
