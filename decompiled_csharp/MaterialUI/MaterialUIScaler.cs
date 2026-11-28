using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MaterialUI;

[Serializable]
[Token(Token = "0x200008D")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
public class MaterialUIScaler : UIBehaviour
{
	[Token(Token = "0x200008E")]
	public enum PNAKKFJPOMO
	{
		[Token(Token = "0x400031C")]
		Vertical,
		[Token(Token = "0x400031D")]
		Horizontal
	}

	[Token(Token = "0x200008F")]
	public enum PBCFGPHOIKK
	{
		[Token(Token = "0x400031F")]
		ConstantPhysicalSize,
		[Token(Token = "0x4000320")]
		CopyOtherScaler,
		[Token(Token = "0x4000321")]
		DontChangeScale
	}

	[Serializable]
	[Token(Token = "0x2000090")]
	public class CanvasAreaChangedEvent : UnityEvent<bool, bool>
	{
		[Token(Token = "0x6000984")]
		[Address(RVA = "0xA19FC6", Offset = "0xA19FC6", VA = "0xA19FC6")]
		public CanvasAreaChangedEvent()
		{
		}
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000307")]
	[SerializeField]
	private Canvas m_Canvas;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000308")]
	[SerializeField]
	private PBCFGPHOIKK m_ScalerMode;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000309")]
	[SerializeField]
	private float m_ScaleFactor;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400030A")]
	[SerializeField]
	private float m_ReferencePixelsPerUnit;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400030B")]
	[SerializeField]
	private float m_DynamicPixelsPerUnit;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400030C")]
	[SerializeField]
	private float m_BaseDpi;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400030D")]
	[SerializeField]
	private float m_FallbackDpi;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400030E")]
	[SerializeField]
	private float m_ScaleModifier;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400030F")]
	[SerializeField]
	private int m_ScaleSnapLevel;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000310")]
	[SerializeField]
	private MaterialUIScaler m_TargetScaler;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000311")]
	[SerializeField]
	private CanvasScaler m_TargetCanvasScaler;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000312")]
	private PNAKKFJPOMO m_Orientation;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000313")]
	[SerializeField]
	private CanvasAreaChangedEvent m_OnCanvasAreaChanged;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000314")]
	private float m_PrevScaleFactor;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000315")]
	private float m_PrevReferencePixelsPerUnit;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000316")]
	private PNAKKFJPOMO m_PrevOrientation;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000317")]
	private int m_ScreenWidth;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000318")]
	private int m_ScreenHeight;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000319")]
	private float m_Dpi;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400031A")]
	private float m_ScreenSizeDiagonal;

	[Token(Token = "0x1700008B")]
	public Canvas canvas
	{
		[Token(Token = "0x600092F")]
		[Address(RVA = "0xA0B220", Offset = "0xA0B220", VA = "0xA0B220")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700008C")]
	public PBCFGPHOIKK scalerMode
	{
		[Token(Token = "0x6000928")]
		[Address(RVA = "0xA1A016", Offset = "0xA1A016", VA = "0xA1A016")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600095B")]
		[Address(RVA = "0xA1BB84", Offset = "0xA1BB84", VA = "0xA1BB84")]
		set
		{
		}
	}

	[Token(Token = "0x1700008D")]
	public float scaleFactor
	{
		[Token(Token = "0x6000900")]
		[Address(RVA = "0xA197C1", Offset = "0xA197C1", VA = "0xA197C1")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x1700008E")]
	public float referencePixelsPerUnit
	{
		[Token(Token = "0x6000930")]
		[Address(RVA = "0xA1B244", Offset = "0xA1B244", VA = "0xA1B244")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000970")]
		[Address(RVA = "0xA1BE60", Offset = "0xA1BE60", VA = "0xA1BE60")]
		set
		{
		}
	}

	[Token(Token = "0x1700008F")]
	public float dynamicPixelsPerUnit
	{
		[Token(Token = "0x60008EB")]
		[Address(RVA = "0xA18BB4", Offset = "0xA18BB4", VA = "0xA18BB4")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000961")]
		[Address(RVA = "0xA1BBE9", Offset = "0xA1BBE9", VA = "0xA1BBE9")]
		set
		{
		}
	}

	[Token(Token = "0x17000090")]
	public float baseDpi
	{
		[Token(Token = "0x60008F0")]
		[Address(RVA = "0xA18E7D", Offset = "0xA18E7D", VA = "0xA18E7D")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000937")]
		[Address(RVA = "0xA1B366", Offset = "0xA1B366", VA = "0xA1B366")]
		set
		{
		}
	}

	[Token(Token = "0x17000091")]
	public float fallbackDpi
	{
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0xA185C8", Offset = "0xA185C8", VA = "0xA185C8")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600090E")]
		[Address(RVA = "0xA19EA1", Offset = "0xA19EA1", VA = "0xA19EA1")]
		set
		{
		}
	}

	[Token(Token = "0x17000092")]
	public float scaleModifier
	{
		[Token(Token = "0x6000904")]
		[Address(RVA = "0xA19DA5", Offset = "0xA19DA5", VA = "0xA19DA5")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600093D")]
		[Address(RVA = "0xA1B4B9", Offset = "0xA1B4B9", VA = "0xA1B4B9")]
		set
		{
		}
	}

	[Token(Token = "0x17000093")]
	public int scaleSnapLevel
	{
		[Token(Token = "0x60008FB")]
		[Address(RVA = "0xA196B7", Offset = "0xA196B7", VA = "0xA196B7")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600094B")]
		[Address(RVA = "0xA1B711", Offset = "0xA1B711", VA = "0xA1B711")]
		set
		{
			int num = 0;
		}
	}

	[Token(Token = "0x17000094")]
	public MaterialUIScaler targetScaler
	{
		[Token(Token = "0x6000966")]
		[Address(RVA = "0xA1AB43", Offset = "0xA1AB43", VA = "0xA1AB43")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600093E")]
		[Address(RVA = "0xA1B4E5", Offset = "0xA1B4E5", VA = "0xA1B4E5")]
		set
		{
		}
	}

	[Token(Token = "0x17000095")]
	public CanvasScaler targetCanvasScaler
	{
		[Token(Token = "0x60008E3")]
		[Address(RVA = "0xA18393", Offset = "0xA18393", VA = "0xA18393")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000096")]
	public PNAKKFJPOMO orientation
	{
		[Token(Token = "0x60008F2")]
		[Address(RVA = "0xA18F78", Offset = "0xA18F78", VA = "0xA18F78")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000097")]
	public CanvasAreaChangedEvent onCanvasAreaChanged
	{
		[Token(Token = "0x60008FD")]
		[Address(RVA = "0xA09B16", Offset = "0xA09B16", VA = "0xA09B16")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600097B")]
		[Address(RVA = "0xA1C03F", Offset = "0xA1C03F", VA = "0xA1C03F")]
		set
		{
		}
	}

	[Token(Token = "0x17000098")]
	public int screenWidth
	{
		[Token(Token = "0x6000964")]
		[Address(RVA = "0xA188C3", Offset = "0xA188C3", VA = "0xA188C3")]
		get
		{
			Canvas canvas = default;
			int num3 = default;
			while (true)
			{
				if ((object)canvas == null)
				{
				}
				int num = 0;
				int num2 = 0;
				if (num3 == 0)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x17000099")]
	public int screenHeight
	{
		[Token(Token = "0x600096E")]
		[Address(RVA = "0xA189B1", Offset = "0xA189B1", VA = "0xA189B1")]
		get
		{
			Canvas canvas = default;
			int num3 = default;
			while (true)
			{
				if ((object)canvas == null)
				{
				}
				int num = 0;
				int num2 = 0;
				if (num3 == 0)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x1700009A")]
	public float dpi
	{
		[Token(Token = "0x6000972")]
		[Address(RVA = "0xA195D0", Offset = "0xA195D0", VA = "0xA195D0")]
		get
		{
			int num = 0;
			return Screen.dpi;
		}
	}

	[Token(Token = "0x1700009B")]
	public float screenSizeDigonal
	{
		[Token(Token = "0x6000938")]
		[Address(RVA = "0xA18A9F", Offset = "0xA18A9F", VA = "0xA18A9F")]
		get
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			float result = Screen.dpi;
			int num4 = 0;
			return result;
		}
	}

	[SpecialName]
	[Token(Token = "0x60008E2")]
	[Address(RVA = "0xA18216", Offset = "0xA18216", VA = "0xA18216")]
	public int CLILMOANMDH()
	{
		Canvas canvas = default;
		int num3 = default;
		while (true)
		{
			if ((object)canvas == null)
			{
			}
			int num = 0;
			int num2 = 0;
			if (num3 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60008E4")]
	[Address(RVA = "0xA18443", Offset = "0xA18443", VA = "0xA18443")]
	public float DFLFDHCEKIF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008E5")]
	[Address(RVA = "0xA18304", Offset = "0xA18304", VA = "0xA18304")]
	public Canvas DEOFLLPFBEH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008E6")]
	[Address(RVA = "0xA1844B", Offset = "0xA1844B", VA = "0xA1844B")]
	public int JJPBOMCKFNK()
	{
		Canvas canvas = default;
		int num3 = default;
		while (true)
		{
			if ((object)canvas == null)
			{
			}
			int num = 0;
			int num2 = 0;
			if (num3 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60008E8")]
	[Address(RVA = "0xA185D0", Offset = "0xA185D0", VA = "0xA185D0")]
	public CanvasAreaChangedEvent OAOJHCJELLN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0xA0B12E", Offset = "0xA0B12E", VA = "0xA0B12E")]
	public static MaterialUIScaler GetRootScaler(Transform OJLKHOBCEJG)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0016: Expected Obj, but got I4
		//IL_002f: Expected Obj, but got I4
		//IL_0031: Expected VT, but got Obj
		bool flag = default;
		Canvas canvas;
		while (true)
		{
			int num = 0;
			if (!flag)
			{
				int num2 = 0;
				canvas = ((Transform)num2).LOFPLAEMIAG();
				if (!((UnityEngine.Object)num2 == canvas))
				{
					break;
				}
			}
		}
		if ((object)canvas == null)
		{
		}
		int num3 = 0;
		GameObject gameObject = canvas.gameObject;
		_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num3);
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60008EA")]
	[Address(RVA = "0xA185D8", Offset = "0xA185D8", VA = "0xA185D8")]
	private void JMMCHFKDNAF(float IJFOIIMNFBH, float BCHHCHBLPFC, bool GLEFOBGBFMH)
	{
		int num = 0;
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		int num2 = 0;
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		Canvas canvas3 = default;
		if ((object)canvas3 == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode != RenderMode.WorldSpace)
		{
		}
		Canvas canvas4 = default;
		if (renderMode == RenderMode.ScreenSpaceOverlay || (object)canvas4 == null)
		{
		}
		if ((object)canvas4 == null)
		{
		}
		Canvas canvas5 = default;
		if ((object)canvas4 == null || (object)canvas5 == null)
		{
		}
		ulong num3 = default;
		int num4 = default;
		if (num3 != 0 && num4 == 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60008EC")]
	[Address(RVA = "0xA18BBC", Offset = "0xA18BBC", VA = "0xA18BBC")]
	public int PAIDHGKIAML()
	{
		Canvas canvas = default;
		int num3 = default;
		while (true)
		{
			if ((object)canvas == null)
			{
			}
			int num = 0;
			int num2 = 0;
			if (num3 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60008ED")]
	[Address(RVA = "0xA18D39", Offset = "0xA18D39", VA = "0xA18D39")]
	public void FBGDBPJDINB(CanvasAreaChangedEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008EE")]
	[Address(RVA = "0xA18D45", Offset = "0xA18D45", VA = "0xA18D45")]
	public void NBDMKGHLDCB(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008EF")]
	[Address(RVA = "0xA18DCD", Offset = "0xA18DCD", VA = "0xA18DCD")]
	public CanvasScaler MGLOPGAMMJK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60008F1")]
	[Address(RVA = "0xA18E85", Offset = "0xA18E85", VA = "0xA18E85", Slot = "17")]
	protected virtual void MEJGNMKKNDA()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x60008F3")]
	[Address(RVA = "0xA18F80", Offset = "0xA18F80", VA = "0xA18F80")]
	public void BKDJHFGHFFP(CanvasAreaChangedEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x60008F4")]
	[Address(RVA = "0xA18F8C", Offset = "0xA18F8C", VA = "0xA18F8C", Slot = "18")]
	protected virtual void MOBMMGIGMAH()
	{
		//IL_0007: Expected Obj, but got I4
		//IL_001e: Expected Obj, but got I4
		CanvasScaler canvasScaler = default;
		CanvasScaler canvasScaler2 = default;
		if ((UnityEngine.Object)0 != canvasScaler)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			if (!canvasScaler2.enabled)
			{
			}
		}
		if ((UnityEngine.Object)0 != canvasScaler2)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			float prevScaleFactor = canvasScaler2.m_PrevScaleFactor;
		}
	}

	[SpecialName]
	[Token(Token = "0x60008F5")]
	[Address(RVA = "0xA191C3", Offset = "0xA191C3", VA = "0xA191C3")]
	public float LCKBBPFCNCK()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		return Screen.dpi;
	}

	[SpecialName]
	[Token(Token = "0x60008F6")]
	[Address(RVA = "0xA19368", Offset = "0xA19368", VA = "0xA19368")]
	public float DACAFMCHFBP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008F7")]
	[Address(RVA = "0xA19370", Offset = "0xA19370", VA = "0xA19370")]
	public void ADCNMMFANAF(MaterialUIScaler PIABGLFGICC)
	{
	}

	[Token(Token = "0x60008F8")]
	[Address(RVA = "0xA193F4", Offset = "0xA193F4", VA = "0xA193F4")]
	private void CCBKLANPJCI()
	{
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode == RenderMode.WorldSpace)
		{
		}
		int num = 0;
		float num2 = Screen.dpi;
		if (renderMode == RenderMode.WorldSpace)
		{
		}
		int num3 = 0;
		float num4 = Screen.dpi;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		num7++;
		num7++;
	}

	[SpecialName]
	[Token(Token = "0x60008F9")]
	[Address(RVA = "0xA19627", Offset = "0xA19627", VA = "0xA19627")]
	public void OBCFGFNODEE(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008FA")]
	[Address(RVA = "0xA196AF", Offset = "0xA196AF", VA = "0xA196AF")]
	public float AHALOOGGEOM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x60008FC")]
	[Address(RVA = "0xA196BF", Offset = "0xA196BF", VA = "0xA196BF")]
	public void NNEMIJANMAB(PBCFGPHOIKK PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x60008FE")]
	[Address(RVA = "0xA196CB", Offset = "0xA196CB", VA = "0xA196CB")]
	public int IIIKPFNNJDL()
	{
		Canvas canvas = default;
		int num3 = default;
		while (true)
		{
			if ((object)canvas == null)
			{
			}
			int num = 0;
			int num2 = 0;
			if (num3 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x60008FF")]
	[Address(RVA = "0xA197B9", Offset = "0xA197B9", VA = "0xA197B9")]
	public float IDADKFMLPEF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000901")]
	[Address(RVA = "0xA18D71", Offset = "0xA18D71", VA = "0xA18D71")]
	public void CBEHMGENIHP()
	{
		bool flag = default;
		if (flag && !flag)
		{
			switch (flag)
			{
			}
		}
	}

	[Token(Token = "0x6000902")]
	[Address(RVA = "0xA19BBC", Offset = "0xA19BBC", VA = "0xA19BBC")]
	private void ANCFOPNJBLK()
	{
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode == (RenderMode)3)
		{
		}
		int num = 0;
		float num2 = Screen.dpi;
		if (renderMode == (RenderMode)3)
		{
		}
		int num3 = 0;
		float num4 = Screen.dpi;
		int num5 = 0;
		int num6 = 0;
		num6++;
		num6++;
	}

	[SpecialName]
	[Token(Token = "0x6000903")]
	[Address(RVA = "0xA19D9D", Offset = "0xA19D9D", VA = "0xA19D9D")]
	public float EIPCHLBKKJK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000905")]
	[Address(RVA = "0xA19DAD", Offset = "0xA19DAD", VA = "0xA19DAD")]
	public float BJIAJCODLEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000906")]
	[Address(RVA = "0xA19DB5", Offset = "0xA19DB5", VA = "0xA19DB5")]
	public void ENPAMAFIGIG(CanvasAreaChangedEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000907")]
	[Address(RVA = "0xA19DC1", Offset = "0xA19DC1", VA = "0xA19DC1", Slot = "19")]
	protected virtual void OHIAICNEGAE()
	{
	}

	[Token(Token = "0x6000908")]
	[Address(RVA = "0xA19DE2", Offset = "0xA19DE2", VA = "0xA19DE2")]
	private void PPPMGJMCLAG(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[Token(Token = "0x6000909")]
	[Address(RVA = "0xA19E03", Offset = "0xA19E03", VA = "0xA19E03", Slot = "20")]
	protected virtual void JMJELMJDEPD()
	{
	}

	[Token(Token = "0x600090A")]
	[Address(RVA = "0xA19E24", Offset = "0xA19E24", VA = "0xA19E24")]
	private void GIEKMOOBHHC(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[SpecialName]
	[Token(Token = "0x600090B")]
	[Address(RVA = "0xA19E45", Offset = "0xA19E45", VA = "0xA19E45")]
	public float NHDHPOIKJAO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600090C")]
	[Address(RVA = "0xA19E4D", Offset = "0xA19E4D", VA = "0xA19E4D")]
	public void AFJNPCNLIIB(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600090D")]
	[Address(RVA = "0xA19E79", Offset = "0xA19E79", VA = "0xA19E79")]
	public void NMMHEIBBNKF(MaterialUIScaler PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600090F")]
	[Address(RVA = "0xA19ECD", Offset = "0xA19ECD", VA = "0xA19ECD")]
	public void FOKIFJLLJOH(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000910")]
	[Address(RVA = "0xA19EF9", Offset = "0xA19EF9", VA = "0xA19EF9")]
	[CompilerGenerated]
	private void JAHPOPKLINE(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[Token(Token = "0x6000911")]
	[Address(RVA = "0xA19F1A", Offset = "0xA19F1A", VA = "0xA19F1A")]
	private void NNGCKCLIEMJ(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[Token(Token = "0x6000912")]
	[Address(RVA = "0xA19F3B", Offset = "0xA19F3B", VA = "0xA19F3B")]
	public MaterialUIScaler()
	{
	}

	[Token(Token = "0x6000913")]
	[Address(RVA = "0xA19398", Offset = "0xA19398", VA = "0xA19398")]
	public void Handle()
	{
		bool flag = default;
		if (flag && !flag)
		{
			switch (flag)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000914")]
	[Address(RVA = "0xA1A265", Offset = "0xA1A265", VA = "0xA1A265")]
	public CanvasScaler FMPEGAPHPOK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000915")]
	[Address(RVA = "0xA1A315", Offset = "0xA1A315", VA = "0xA1A315")]
	public void PCPCOLIMOAH(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000916")]
	[Address(RVA = "0xA1A341", Offset = "0xA1A341", VA = "0xA1A341")]
	public MaterialUIScaler NIHLMOFONAG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000917")]
	[Address(RVA = "0xA1A349", Offset = "0xA1A349", VA = "0xA1A349", Slot = "5")]
	protected override void OnEnable()
	{
		//IL_0007: Expected Obj, but got I4
		//IL_001e: Expected Obj, but got I4
		CanvasScaler canvasScaler = default;
		CanvasScaler canvasScaler2 = default;
		if ((UnityEngine.Object)0 != canvasScaler)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			if (!canvasScaler2.enabled)
			{
			}
		}
		if ((UnityEngine.Object)0 != canvasScaler2)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			float prevScaleFactor = canvasScaler2.m_PrevScaleFactor;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000918")]
	[Address(RVA = "0xA1A4C0", Offset = "0xA1A4C0", VA = "0xA1A4C0")]
	public void GNBFDOOCJFE(PBCFGPHOIKK PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000919")]
	[Address(RVA = "0xA1A4CC", Offset = "0xA1A4CC", VA = "0xA1A4CC")]
	public float OGAJEDLNEKF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600091A")]
	[Address(RVA = "0xA1A4D4", Offset = "0xA1A4D4", VA = "0xA1A4D4")]
	private void BBIMCFAJHDE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode == (RenderMode)5)
		{
			RenderMode renderMode2 = default;
			if (renderMode2 == RenderMode.ScreenSpaceOverlay)
			{
			}
			Canvas canvas3 = default;
			if ((object)canvas3 == null)
			{
			}
			if ((object)canvas3 == null)
			{
			}
			Canvas canvas4 = default;
			if ((object)canvas4 != null)
			{
			}
		}
	}

	[Token(Token = "0x600091B")]
	[Address(RVA = "0xA1A976", Offset = "0xA1A976", VA = "0xA1A976", Slot = "21")]
	protected virtual void GNHHBGKEALN()
	{
	}

	[SpecialName]
	[Token(Token = "0x600091C")]
	[Address(RVA = "0xA1A997", Offset = "0xA1A997", VA = "0xA1A997")]
	public PNAKKFJPOMO OONNBFEFLKG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600091D")]
	[Address(RVA = "0xA1A99F", Offset = "0xA1A99F", VA = "0xA1A99F")]
	private void CHCJHHJJHGE()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		RenderMode renderMode = default;
		uint num2 = default;
		if (renderMode == (RenderMode)num2)
		{
			RenderMode renderMode2 = default;
			if (renderMode2 == RenderMode.ScreenSpaceOverlay)
			{
			}
			Canvas canvas3 = default;
			if ((object)canvas3 == null)
			{
			}
			if ((object)canvas3 == null)
			{
			}
			Canvas canvas4 = default;
			if ((object)canvas4 == null)
			{
			}
			int num3 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x600091E")]
	[Address(RVA = "0xA1AE22", Offset = "0xA1AE22", VA = "0xA1AE22")]
	public PNAKKFJPOMO BEEBPLDNJEF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600091F")]
	[Address(RVA = "0xA19B1B", Offset = "0xA19B1B", VA = "0xA19B1B")]
	private void FPNGGHKJIPJ()
	{
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000920")]
	[Address(RVA = "0xA1AE2A", Offset = "0xA1AE2A", VA = "0xA1AE2A")]
	public float NIOPCPCLOGC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000921")]
	[Address(RVA = "0xA1AE32", Offset = "0xA1AE32", VA = "0xA1AE32")]
	public float CAMONFCPJKD()
	{
		int num = 0;
		return Screen.dpi;
	}

	[SpecialName]
	[Token(Token = "0x6000922")]
	[Address(RVA = "0xA1AE8A", Offset = "0xA1AE8A", VA = "0xA1AE8A")]
	public void KBDOANGBEON(PBCFGPHOIKK PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000923")]
	[Address(RVA = "0xA19310", Offset = "0xA19310", VA = "0xA19310")]
	public float CFMIPIPIMMI()
	{
		int num = 0;
		return Screen.dpi;
	}

	[SpecialName]
	[Token(Token = "0x6000924")]
	[Address(RVA = "0xA1AE96", Offset = "0xA1AE96", VA = "0xA1AE96")]
	public void FFEIMKHFDOJ(int PIABGLFGICC)
	{
		int num = 0;
		num++;
	}

	[Token(Token = "0x6000925")]
	[Address(RVA = "0xA1AED6", Offset = "0xA1AED6", VA = "0xA1AED6")]
	private void CCFDABALNAJ()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000926")]
	[Address(RVA = "0xA1AEF7", Offset = "0xA1AEF7", VA = "0xA1AEF7")]
	public CanvasScaler HCMLLBJHDCL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000927")]
	[Address(RVA = "0xA1AFA7", Offset = "0xA1AFA7", VA = "0xA1AFA7")]
	public float IINJBCHFBIH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000929")]
	[Address(RVA = "0xA1AFAF", Offset = "0xA1AFAF", VA = "0xA1AFAF")]
	public float DLEOCBNEMKF()
	{
		int num = 0;
		return Screen.dpi;
	}

	[SpecialName]
	[Token(Token = "0x600092A")]
	[Address(RVA = "0xA1B007", Offset = "0xA1B007", VA = "0xA1B007")]
	public int GBJBJHCJOAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600092B")]
	[Address(RVA = "0xA1B00F", Offset = "0xA1B00F", VA = "0xA1B00F", Slot = "7")]
	protected override void OnDisable()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[Token(Token = "0x600092C")]
	[Address(RVA = "0xA1B0FA", Offset = "0xA1B0FA", VA = "0xA1B0FA")]
	public static MaterialUIScaler FLMBGIBGLFM(Transform OJLKHOBCEJG)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0016: Expected Obj, but got I4
		//IL_002f: Expected Obj, but got I4
		//IL_0031: Expected VT, but got Obj
		bool flag = default;
		Canvas canvas;
		while (true)
		{
			int num = 0;
			if (!flag)
			{
				int num2 = 0;
				canvas = ((Transform)num2).LOFPLAEMIAG();
				if (!((UnityEngine.Object)num2 == canvas))
				{
					break;
				}
			}
		}
		if ((object)canvas == null)
		{
		}
		int num3 = 0;
		GameObject gameObject = canvas.gameObject;
		_0021_00210 val = (_0021_00210)FBOJMMGKPJM.CGLNHPKJJIC<T>((GameObject)num3);
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	[Token(Token = "0x600092D")]
	[Address(RVA = "0xA1B1EC", Offset = "0xA1B1EC", VA = "0xA1B1EC")]
	public void FLKEEIPKAAD(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600092E")]
	[Address(RVA = "0xA1B218", Offset = "0xA1B218", VA = "0xA1B218")]
	public void ILGJEOKCLPG(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000931")]
	[Address(RVA = "0xA1B24C", Offset = "0xA1B24C", VA = "0xA1B24C")]
	public void BCLJBFOIDCI(int PIABGLFGICC)
	{
		int num = 0;
		num++;
	}

	[SpecialName]
	[Token(Token = "0x6000932")]
	[Address(RVA = "0xA1B28C", Offset = "0xA1B28C", VA = "0xA1B28C")]
	public int EBNMFDJEEFL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000933")]
	[Address(RVA = "0xA1B294", Offset = "0xA1B294", VA = "0xA1B294")]
	private void EOFFKFJDHCK()
	{
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 != null)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000934")]
	[Address(RVA = "0xA1B335", Offset = "0xA1B335", VA = "0xA1B335")]
	public float MEDGDGAKLGM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000935")]
	[Address(RVA = "0xA1B33D", Offset = "0xA1B33D", VA = "0xA1B33D")]
	public int PDOLJOMOJGK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000936")]
	[Address(RVA = "0xA1B345", Offset = "0xA1B345", VA = "0xA1B345")]
	[CompilerGenerated]
	private void EJJDANHNBPB(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[Token(Token = "0x6000939")]
	[Address(RVA = "0xA1B392", Offset = "0xA1B392", VA = "0xA1B392", Slot = "22")]
	protected virtual void ODLADENLHNL()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600093A")]
	[Address(RVA = "0xA1B47D", Offset = "0xA1B47D", VA = "0xA1B47D")]
	public void GNEECDPCKIC(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600093B")]
	[Address(RVA = "0xA1B4A9", Offset = "0xA1B4A9", VA = "0xA1B4A9")]
	public float AEDJDPIMEMB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600093C")]
	[Address(RVA = "0xA1B4B1", Offset = "0xA1B4B1", VA = "0xA1B4B1")]
	public float EEODBONJFIO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600093F")]
	[Address(RVA = "0xA1B50D", Offset = "0xA1B50D", VA = "0xA1B50D")]
	public CanvasAreaChangedEvent OKGHPAIDHMF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000940")]
	[Address(RVA = "0xA1B515", Offset = "0xA1B515", VA = "0xA1B515")]
	public void POHANDHDLIK(int PIABGLFGICC)
	{
		int num = 0;
		num++;
	}

	[SpecialName]
	[Token(Token = "0x6000941")]
	[Address(RVA = "0xA1B555", Offset = "0xA1B555", VA = "0xA1B555")]
	public float AIILMMGAEMB()
	{
		int num = 0;
		return Screen.dpi;
	}

	[Token(Token = "0x6000942")]
	[Address(RVA = "0xA1B5AD", Offset = "0xA1B5AD", VA = "0xA1B5AD", Slot = "4")]
	protected override void Awake()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000943")]
	[Address(RVA = "0xA18CAA", Offset = "0xA18CAA", VA = "0xA18CAA")]
	public Canvas CJILJGKMLDM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000944")]
	[Address(RVA = "0xA1B5CE", Offset = "0xA1B5CE", VA = "0xA1B5CE")]
	public void KFPHOCGCBFP(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000945")]
	[Address(RVA = "0xA1B5FA", Offset = "0xA1B5FA", VA = "0xA1B5FA")]
	public int EKHIPIBDHED()
	{
		Canvas canvas = default;
		int num3 = default;
		while (true)
		{
			if ((object)canvas == null)
			{
			}
			int num = 0;
			int num2 = 0;
			if (num3 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6000946")]
	[Address(RVA = "0xA18539", Offset = "0xA18539", VA = "0xA18539")]
	public Canvas ONKENCPPECN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000947")]
	[Address(RVA = "0xA1B6E8", Offset = "0xA1B6E8", VA = "0xA1B6E8")]
	private void FEKJMNLKLPO(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000948")]
	[Address(RVA = "0xA1B709", Offset = "0xA1B709", VA = "0xA1B709")]
	public float JGLFPECBKAP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000949")]
	[Address(RVA = "0xA1AB4B", Offset = "0xA1AB4B", VA = "0xA1AB4B")]
	private void ACPGNMKDJNJ(float IJFOIIMNFBH, float BCHHCHBLPFC, bool GLEFOBGBFMH)
	{
		int num = 0;
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		int num2 = 0;
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		Canvas canvas3 = default;
		if ((object)canvas3 == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode != (RenderMode)5)
		{
		}
		Canvas canvas4 = default;
		if (renderMode == RenderMode.ScreenSpaceOverlay || (object)canvas4 == null)
		{
		}
		if ((object)canvas4 == null)
		{
		}
		Canvas canvas5 = default;
		if ((object)canvas4 == null || (object)canvas5 == null)
		{
		}
		ulong num3 = default;
		int num4 = default;
		if (num3 != 0 && num4 == 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x600094A")]
	[Address(RVA = "0xA18F70", Offset = "0xA18F70", VA = "0xA18F70")]
	public CanvasAreaChangedEvent NKGAJMAHJDC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600094C")]
	[Address(RVA = "0xA1B74F", Offset = "0xA1B74F", VA = "0xA1B74F")]
	public PBCFGPHOIKK GEOPBJOGAOI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600094D")]
	[Address(RVA = "0xA1B757", Offset = "0xA1B757", VA = "0xA1B757")]
	public CanvasAreaChangedEvent DJJECBCBFPG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600094E")]
	[Address(RVA = "0xA1B75F", Offset = "0xA1B75F", VA = "0xA1B75F")]
	public CanvasAreaChangedEvent NJFOBGNBAOM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600094F")]
	[Address(RVA = "0xA1A1C8", Offset = "0xA1A1C8", VA = "0xA1A1C8")]
	private void CFPAKOFCEDK()
	{
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		int num = 0;
	}

	[Token(Token = "0x6000950")]
	[Address(RVA = "0xA1B767", Offset = "0xA1B767", VA = "0xA1B767")]
	private void HKMGOEPBMGI(float IJFOIIMNFBH, float BCHHCHBLPFC, bool GLEFOBGBFMH)
	{
		int num = 0;
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		int num2 = 0;
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		Canvas canvas3 = default;
		if ((object)canvas3 == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode != (RenderMode)3)
		{
		}
		Canvas canvas4 = default;
		if (renderMode == RenderMode.ScreenSpaceOverlay || (object)canvas4 == null)
		{
		}
		if ((object)canvas4 == null)
		{
		}
		Canvas canvas5 = default;
		if ((object)canvas4 == null || (object)canvas5 == null)
		{
		}
		int num3 = 0;
		num3++;
		int num4 = default;
		if (num4 == 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000951")]
	[Address(RVA = "0xA1BA42", Offset = "0xA1BA42", VA = "0xA1BA42")]
	public float EFJHPMKPHDN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000952")]
	[Address(RVA = "0xA1BA4A", Offset = "0xA1BA4A", VA = "0xA1BA4A")]
	public void LJAIBOIPCDJ(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000953")]
	[Address(RVA = "0xA1BA76", Offset = "0xA1BA76", VA = "0xA1BA76")]
	public void FDPFDAFJMGE(CanvasAreaChangedEvent PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000954")]
	[Address(RVA = "0xA197C9", Offset = "0xA197C9", VA = "0xA197C9")]
	private void FBLCPGMDFLC()
	{
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode == (RenderMode)7)
		{
		}
		int num = 0;
		float num2 = Screen.dpi;
		if (renderMode == (RenderMode)7)
		{
		}
		int num3 = 0;
		float num4 = Screen.dpi;
		int num5 = 0;
	}

	[SpecialName]
	[Token(Token = "0x6000955")]
	[Address(RVA = "0xA191BB", Offset = "0xA191BB", VA = "0xA191BB")]
	public CanvasAreaChangedEvent DFNCJEFAMMH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000956")]
	[Address(RVA = "0xA191B3", Offset = "0xA191B3", VA = "0xA191B3")]
	public PBCFGPHOIKK CHMOJHPMHHM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000957")]
	[Address(RVA = "0xA1997A", Offset = "0xA1997A", VA = "0xA1997A")]
	private void GFABCONBFPG()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode == (RenderMode)5)
		{
			RenderMode renderMode2 = default;
			if (renderMode2 == RenderMode.ScreenSpaceOverlay)
			{
			}
			Canvas canvas3 = default;
			if ((object)canvas3 == null)
			{
			}
			if ((object)canvas3 == null)
			{
			}
			Canvas canvas4 = default;
			if ((object)canvas4 == null)
			{
			}
			int num2 = 0;
		}
	}

	[Token(Token = "0x6000958")]
	[Address(RVA = "0xA1A683", Offset = "0xA1A683", VA = "0xA1A683")]
	private void OMFICMNODHF(float IJFOIIMNFBH, float BCHHCHBLPFC, bool GLEFOBGBFMH)
	{
		int num = 0;
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		int num2 = 0;
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		Canvas canvas3 = default;
		if ((object)canvas3 == null)
		{
		}
		RenderMode renderMode = default;
		if (renderMode != (RenderMode)5)
		{
		}
		Canvas canvas4 = default;
		if (renderMode == RenderMode.ScreenSpaceOverlay || (object)canvas4 == null)
		{
		}
		if ((object)canvas4 == null)
		{
		}
		Canvas canvas5 = default;
		if ((object)canvas4 == null || (object)canvas5 == null)
		{
		}
		int num3;
		if (false && num3 == 0)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000959")]
	[Address(RVA = "0xA1BB70", Offset = "0xA1BB70", VA = "0xA1BB70")]
	public void PBDHGAGLDIE(CanvasAreaChangedEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600095A")]
	[Address(RVA = "0xA1BB7C", Offset = "0xA1BB7C", VA = "0xA1BB7C")]
	public int ABGEIPFEFCA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600095C")]
	[Address(RVA = "0xA1BB90", Offset = "0xA1BB90", VA = "0xA1BB90")]
	public void MNIFFDPGBDF(MaterialUIScaler PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600095D")]
	[Address(RVA = "0xA1A67B", Offset = "0xA1A67B", VA = "0xA1A67B")]
	public MaterialUIScaler NOMHLOCMFEA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600095E")]
	[Address(RVA = "0xA1BBB8", Offset = "0xA1BBB8", VA = "0xA1BBB8")]
	private void JCHFJCCKKPI(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[SpecialName]
	[Token(Token = "0x600095F")]
	[Address(RVA = "0xA1BBD9", Offset = "0xA1BBD9", VA = "0xA1BBD9")]
	public float PJEBINPKHEG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000960")]
	[Address(RVA = "0xA1BBE1", Offset = "0xA1BBE1", VA = "0xA1BBE1")]
	public float AIHHBGLANDE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000962")]
	[Address(RVA = "0xA1BC15", Offset = "0xA1BC15", VA = "0xA1BC15", Slot = "23")]
	protected virtual void INDOOLEBJPD()
	{
		//IL_0007: Expected Obj, but got I4
		//IL_001e: Expected Obj, but got I4
		CanvasScaler canvasScaler = default;
		CanvasScaler canvasScaler2 = default;
		if ((UnityEngine.Object)0 != canvasScaler)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			if (!canvasScaler2.enabled)
			{
			}
		}
		if ((UnityEngine.Object)0 != canvasScaler2)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			float prevScaleFactor = canvasScaler2.m_PrevScaleFactor;
		}
	}

	[SpecialName]
	[Token(Token = "0x6000963")]
	[Address(RVA = "0xA1BD8C", Offset = "0xA1BD8C", VA = "0xA1BD8C")]
	public float OALLICBOIJN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000965")]
	[Address(RVA = "0xA1A01E", Offset = "0xA1A01E", VA = "0xA1A01E")]
	private void BPEEGILINBK()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		Canvas canvas = default;
		if ((object)canvas == null)
		{
		}
		Canvas canvas2 = default;
		if ((object)canvas2 == null)
		{
		}
		RenderMode renderMode = default;
		uint num2 = default;
		if (renderMode == (RenderMode)num2)
		{
			RenderMode renderMode2 = default;
			if (renderMode2 == RenderMode.ScreenSpaceOverlay)
			{
			}
			Canvas canvas3 = default;
			if ((object)canvas3 == null)
			{
			}
			if ((object)canvas3 == null)
			{
			}
			Canvas canvas4 = default;
			if ((object)canvas4 != null)
			{
			}
		}
	}

	[Token(Token = "0x6000967")]
	[Address(RVA = "0xA19653", Offset = "0xA19653", VA = "0xA19653")]
	public void MCKDMDFLPEF()
	{
		bool flag = default;
		if (flag && !flag)
		{
			switch (flag)
			{
			}
		}
	}

	[Token(Token = "0x6000968")]
	[Address(RVA = "0xA1BD94", Offset = "0xA1BD94", VA = "0xA1BD94")]
	private void Update()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000969")]
	[Address(RVA = "0xA1BDB5", Offset = "0xA1BDB5", VA = "0xA1BDB5")]
	public void IMDOCFCHCLM(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600096A")]
	[Address(RVA = "0xA1BDE1", Offset = "0xA1BDE1", VA = "0xA1BDE1")]
	public void BJDJBOOAOGC(int PIABGLFGICC)
	{
		int num = 0;
	}

	[SpecialName]
	[Token(Token = "0x600096B")]
	[Address(RVA = "0xA1BE20", Offset = "0xA1BE20", VA = "0xA1BE20")]
	public void IGILMJKHCOP(CanvasAreaChangedEvent PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600096C")]
	[Address(RVA = "0xA1BE2C", Offset = "0xA1BE2C", VA = "0xA1BE2C")]
	public void ODILGKHNAJA(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x600096D")]
	[Address(RVA = "0xA1BA82", Offset = "0xA1BA82", VA = "0xA1BA82")]
	public int BEAOOCEBIPF()
	{
		Canvas canvas = default;
		int num3 = default;
		while (true)
		{
			if ((object)canvas == null)
			{
			}
			int num = 0;
			int num2 = 0;
			if (num3 == 0)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x600096F")]
	[Address(RVA = "0xA1BE58", Offset = "0xA1BE58", VA = "0xA1BE58")]
	public PNAKKFJPOMO FJAEGMJFDHD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000971")]
	[Address(RVA = "0xA1BE8C", Offset = "0xA1BE8C", VA = "0xA1BE8C")]
	private void HFJCFPHJCPP(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[Token(Token = "0x6000973")]
	[Address(RVA = "0xA1BEAD", Offset = "0xA1BEAD", VA = "0xA1BEAD", Slot = "24")]
	protected virtual void LAKPDKGJIIJ()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000974")]
	[Address(RVA = "0xA1BF98", Offset = "0xA1BF98", VA = "0xA1BF98")]
	public void AGANCOIOHLB(float PIABGLFGICC)
	{
	}

	[Token(Token = "0x6000975")]
	[Address(RVA = "0xA1BFC4", Offset = "0xA1BFC4", VA = "0xA1BFC4", Slot = "25")]
	protected virtual void MAEJGIOLFKN()
	{
	}

	[SpecialName]
	[Token(Token = "0x6000976")]
	[Address(RVA = "0xA1BFE5", Offset = "0xA1BFE5", VA = "0xA1BFE5")]
	public PNAKKFJPOMO GIKHIMMOPIH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000977")]
	[Address(RVA = "0xA1BFED", Offset = "0xA1BFED", VA = "0xA1BFED")]
	public float NFJOADAKHCD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6000978")]
	[Address(RVA = "0xA1BFF5", Offset = "0xA1BFF5", VA = "0xA1BFF5")]
	public float ELDBDONBCFE()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000979")]
	[Address(RVA = "0xA1BFFD", Offset = "0xA1BFFD", VA = "0xA1BFFD", Slot = "10")]
	protected override void OnRectTransformDimensionsChange()
	{
	}

	[Token(Token = "0x600097A")]
	[Address(RVA = "0xA1C01E", Offset = "0xA1C01E", VA = "0xA1C01E")]
	private void CNKJIGPMADM(bool LGAPMBKJAJO, bool DGJNOPJNKAO)
	{
	}

	[SpecialName]
	[Token(Token = "0x600097C")]
	[Address(RVA = "0xA1C04B", Offset = "0xA1C04B", VA = "0xA1C04B")]
	public PNAKKFJPOMO HLFFCHGMDJD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600097D")]
	[Address(RVA = "0xA1C053", Offset = "0xA1C053", VA = "0xA1C053")]
	public float KDKGEOGHBNK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600097E")]
	[Address(RVA = "0xA1C05B", Offset = "0xA1C05B", VA = "0xA1C05B")]
	public int JHOKLMGDNJL()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x600097F")]
	[Address(RVA = "0xA1C063", Offset = "0xA1C063", VA = "0xA1C063")]
	public float IDKIAFBDLCB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000980")]
	[Address(RVA = "0xA1C06B", Offset = "0xA1C06B", VA = "0xA1C06B", Slot = "26")]
	protected virtual void KPOMDLLLODP()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
		}
	}

	[SpecialName]
	[Token(Token = "0x6000981")]
	[Address(RVA = "0xA1C156", Offset = "0xA1C156", VA = "0xA1C156")]
	public void FCCEDBDEMOM(float PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6000982")]
	[Address(RVA = "0xA19103", Offset = "0xA19103", VA = "0xA19103")]
	public CanvasScaler MKHMKJGKCJJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000983")]
	[Address(RVA = "0xA1C182", Offset = "0xA1C182", VA = "0xA1C182", Slot = "27")]
	protected virtual void MMFDKAHAHOI()
	{
		//IL_0007: Expected Obj, but got I4
		//IL_001e: Expected Obj, but got I4
		CanvasScaler canvasScaler = default;
		CanvasScaler canvasScaler2 = default;
		if ((UnityEngine.Object)0 != canvasScaler)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			if (!canvasScaler2.enabled)
			{
			}
		}
		if ((UnityEngine.Object)0 != canvasScaler2)
		{
			if ((object)canvasScaler2 == null)
			{
			}
			float prevScaleFactor = canvasScaler2.m_PrevScaleFactor;
		}
	}
}
