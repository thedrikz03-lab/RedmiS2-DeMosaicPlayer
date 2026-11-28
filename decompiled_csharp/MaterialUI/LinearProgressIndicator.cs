using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace MaterialUI;

[Token(Token = "0x20000DB")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
public class LinearProgressIndicator : ProgressIndicator
{
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40005BD")]
	[SerializeField]
	private RectTransform m_BarRectTransform;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005BE")]
	private Image DFJCECMOFAC;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40005BF")]
	[SerializeField]
	private Image m_BackgroundImage;

	[Token(Token = "0x40005C0")]
	private const float MHKHHIJNLDF = 0.65f;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005C1")]
	private int PEEPDMFEMNF;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40005C2")]
	private float EHNENNDDALD;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005C3")]
	private float ALMJPJMFFGG;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40005C4")]
	private bool IHOLHBCHHGA;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005C5")]
	private float KPGFFMHKKDG;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40005C6")]
	private Color AHLJEILAJOF;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40005C7")]
	private Color KAKFGPIACED;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40005C8")]
	private bool FPGNIDOFEBF;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40005C9")]
	private float DLGEOFEHMBK;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40005CA")]
	private float AAFCHPKBMKB;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40005CB")]
	private float LLKMIJGMOAK;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40005CC")]
	private int NOLDLDKAKJE;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40005CD")]
	private float EIMEPKFBDGH;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40005CE")]
	private float HINAOODMCBO;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40005CF")]
	private float GLOKOEDMNOI;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40005D0")]
	private float EJIDCNDPLAB;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40005D1")]
	private float FAOOLEPMCJM;

	[Token(Token = "0x17000235")]
	public RectTransform FCEEDFBMHCN
	{
		[Token(Token = "0x6001F34")]
		[Address(RVA = "0xC5A4FD", Offset = "0xC5A4FD", VA = "0xC5A4FD")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001F53")]
		[Address(RVA = "0xC5CE71", Offset = "0xC5CE71", VA = "0xC5CE71")]
		set
		{
		}
	}

	[Token(Token = "0x17000236")]
	public Image MJGDKEPLEAI
	{
		[Token(Token = "0x6001F6B")]
		[Address(RVA = "0xC5B0EC", Offset = "0xC5B0EC", VA = "0xC5B0EC")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
	}

	[Token(Token = "0x17000237")]
	public Image IHKMIJMPAAF
	{
		[Token(Token = "0x6001F43")]
		[Address(RVA = "0xC5BAAE", Offset = "0xC5BAAE", VA = "0xC5BAAE")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6001F3F")]
		[Address(RVA = "0xC5B882", Offset = "0xC5B882", VA = "0xC5B882")]
		set
		{
		}
	}

	[Token(Token = "0x6001F30")]
	[Address(RVA = "0xC5908A", Offset = "0xC5908A", VA = "0xC5908A")]
	private void JKKFHCBODJE()
	{
		//IL_0018: Invalid comparison between VT and I8
		//IL_001f: Invalid comparison between VT and I8
		//IL_0026: Invalid comparison between VT and I8
		bool flag = default;
		Vector2 vector = default;
		while (true)
		{
			int num = 0;
			if (flag)
			{
				break;
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (vector != (Vector2)(object)3)
			{
				if (vector == (Vector2)(object)2)
				{
					goto IL_007e;
				}
				if (vector != (Vector2)(object)1)
				{
					break;
				}
				int num3 = 0;
				int num4 = 0;
				float num5 = CGNCDIOFOAE.LLNKFLNMCBP(0f, 0f, 0f, 0f);
				int num6 = 0;
			}
			int num7 = 0;
			if (!Application.isPlaying)
			{
				continue;
			}
			int num8 = 0;
			int num9 = 0;
			float num10 = CGNCDIOFOAE.LCKDLLKGPLD(0f, 0f, 0f, 0f);
			int num11 = 0;
			goto IL_007e;
			IL_007e:
			int num12 = 0;
			int num13 = 0;
			int num14 = 0;
			float num15 = CGNCDIOFOAE.AMAFAOJKDAL(0f, 0f, 0f, 0f);
			if (0 == 0)
			{
			}
			int num16 = 0;
			int num17 = 0;
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			int num18 = 0;
			int num19 = 0;
			int num20 = 0;
			float realtimeSinceStartup3 = Time.realtimeSinceStartup;
			break;
		}
	}

	[Token(Token = "0x6001F31")]
	[Address(RVA = "0xC59A30", Offset = "0xC59A30", VA = "0xC59A30", Slot = "50")]
	public virtual void PHAKDBLNFFA(float LMFHNKDEFJG, bool EKGNGKBOAHP = true)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num3 = 0;
				float num4 = Mathf.Clamp(0f, 0f, 0f);
				int num5 = 0;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
			}
		}
	}

	[Token(Token = "0x6001F32")]
	[Address(RVA = "0xC59D0E", Offset = "0xC59D0E", VA = "0xC59D0E")]
	private void MHCFBHPAKED()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)NMDKMCMMPKK() == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F33")]
	[Address(RVA = "0xC5A37D", Offset = "0xC5A37D", VA = "0xC5A37D", Slot = "24")]
	public override void DAOKDEOEJMJ()
	{
		//IL_000d: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		RectTransform rectTransform = default;
		if (!flag && !((Object)0 == rectTransform))
		{
			if ((object)rectTransform == null)
			{
			}
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F35")]
	[Address(RVA = "0xC5A505", Offset = "0xC5A505", VA = "0xC5A505")]
	public Image DHNDNHPLGJD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F36")]
	[Address(RVA = "0xC5A50D", Offset = "0xC5A50D", VA = "0xC5A50D", Slot = "51")]
	public virtual void EIFOOKAMBFG()
	{
		//IL_0007: Expected Obj, but got I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F37")]
	[Address(RVA = "0xC5A5EC", Offset = "0xC5A5EC", VA = "0xC5A5EC", Slot = "52")]
	public virtual void KOMILIIPNCL(Color GIPDFNNJJJA)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Image image = default;
			if ((object)image == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F38")]
	[Address(RVA = "0xC5A6EC", Offset = "0xC5A6EC", VA = "0xC5A6EC")]
	private void IECBPOCAFOG()
	{
		//IL_0015: Invalid comparison between VT and I8
		//IL_001c: Invalid comparison between VT and I8
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Vector2 vector = default;
		if (vector != (Vector2)(object)2)
		{
			if (vector != (Vector2)(object)1)
			{
				return;
			}
			int num3 = 0;
			int num4 = 0;
			float num5 = CGNCDIOFOAE.LLNKFLNMCBP(0f, 0f, 0f, 0f);
			int num6 = 0;
		}
		int num7 = 0;
		int num8 = 0;
		float num9 = CGNCDIOFOAE.AMAFAOJKDAL(0f, 0f, 0f, 0f);
		int num10 = 0;
		int num11 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		int num12 = 0;
		float realtimeSinceStartup3 = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6001F39")]
	[Address(RVA = "0xC5ADE9", Offset = "0xC5ADE9", VA = "0xC5ADE9")]
	private void NAIDHDMIBDK()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)FJDJCDDOEKA() == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F3A")]
	[Address(RVA = "0xC5B1C7", Offset = "0xC5B1C7", VA = "0xC5B1C7", Slot = "53")]
	public virtual void NADCIDFFJBD(float LMFHNKDEFJG, bool EKGNGKBOAHP = true)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num3 = 0;
				float num4 = Mathf.Clamp(0f, 0f, 0f);
				int num5 = 0;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
			}
		}
	}

	[Token(Token = "0x6001F3B")]
	[Address(RVA = "0xC5B4A1", Offset = "0xC5B4A1", VA = "0xC5B4A1", Slot = "23")]
	public override void SetProgress(float LMFHNKDEFJG, bool EKGNGKBOAHP = true)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num3 = 0;
				float num4 = Mathf.Clamp(0f, 0f, 0f);
				int num5 = 0;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				int num6 = 0;
			}
		}
	}

	[Token(Token = "0x6001F3C")]
	[Address(RVA = "0xC5B771", Offset = "0xC5B771", VA = "0xC5B771")]
	public LinearProgressIndicator()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F3D")]
	[Address(RVA = "0xC5B797", Offset = "0xC5B797", VA = "0xC5B797")]
	public void HDOICALDDCD(Image PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001F3E")]
	[Address(RVA = "0xC5B7A3", Offset = "0xC5B7A3", VA = "0xC5B7A3", Slot = "45")]
	public override void EOBFMAMENCN()
	{
		//IL_0007: Expected Obj, but got I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F40")]
	[Address(RVA = "0xC5B88E", Offset = "0xC5B88E", VA = "0xC5B88E", Slot = "54")]
	public virtual void CBPAMKLMMPL(bool PDBGKFKLCMF = true)
	{
		//IL_0007: Expected Obj, but got I4
		//IL_0025: Invalid comparison between VT and I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			int num = 0;
			gameObject.SetActive(value: true);
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Vector3 vector = default;
			if (vector == (Vector3)(object)0)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F41")]
	[Address(RVA = "0xC5B9C3", Offset = "0xC5B9C3", VA = "0xC5B9C3")]
	public void OMEINJPKGFC(Image PIABGLFGICC)
	{
	}

	[Token(Token = "0x6001F42")]
	[Address(RVA = "0xC5B9CF", Offset = "0xC5B9CF", VA = "0xC5B9CF", Slot = "55")]
	public virtual void KFPICBPHHJI()
	{
		//IL_0007: Expected Obj, but got I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F44")]
	[Address(RVA = "0xC5BAB6", Offset = "0xC5BAB6", VA = "0xC5BAB6", Slot = "29")]
	public override void Show(bool PDBGKFKLCMF = true)
	{
		//IL_0007: Expected Obj, but got I4
		//IL_0025: Invalid comparison between VT and I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			int num = 0;
			gameObject.SetActive(value: true);
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Vector3 vector = default;
			if (vector == (Vector3)(object)0)
			{
			}
		}
	}

	[Token(Token = "0x6001F45")]
	[Address(RVA = "0xC5BBEB", Offset = "0xC5BBEB", VA = "0xC5BBEB")]
	private void NAJCNIMCIBC()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)MJGDKEPLEAI == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F46")]
	[Address(RVA = "0xC5C0A4", Offset = "0xC5C0A4", VA = "0xC5C0A4")]
	private void DPKJKPDCFCO()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)NDOHHAEKKCK() == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F47")]
	[Address(RVA = "0xC5C3A7", Offset = "0xC5C3A7", VA = "0xC5C3A7")]
	private void DIEHBIDBLPP()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F48")]
	[Address(RVA = "0xC5A2A2", Offset = "0xC5A2A2", VA = "0xC5A2A2")]
	public Image FJDJCDDOEKA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F49")]
	[Address(RVA = "0xC5C668", Offset = "0xC5C668", VA = "0xC5C668", Slot = "56")]
	public virtual void HLEAKBGPIBM(float LMFHNKDEFJG, bool EKGNGKBOAHP = true)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num3 = 0;
				float num4 = Mathf.Clamp(0f, 0f, 0f);
				int num5 = 0;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
			}
		}
	}

	[Token(Token = "0x6001F4A")]
	[Address(RVA = "0xC5C93E", Offset = "0xC5C93E", VA = "0xC5C93E", Slot = "57")]
	public virtual float LMJHEJOPMCO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F4B")]
	[Address(RVA = "0xC5C951", Offset = "0xC5C951", VA = "0xC5C951", Slot = "58")]
	public virtual float AIOBNBPBHPG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F4C")]
	[Address(RVA = "0xC5C964", Offset = "0xC5C964", VA = "0xC5C964", Slot = "59")]
	public virtual float LFALONELMFB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F4D")]
	[Address(RVA = "0xC5C977", Offset = "0xC5C977", VA = "0xC5C977", Slot = "60")]
	public virtual void KALELJDEPFF()
	{
		//IL_0007: Expected Obj, but got I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F4E")]
	[Address(RVA = "0xC5A1C7", Offset = "0xC5A1C7", VA = "0xC5A1C7")]
	public Image NMDKMCMMPKK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F4F")]
	[Address(RVA = "0xC5CA56", Offset = "0xC5CA56", VA = "0xC5CA56", Slot = "22")]
	public override void StartIndeterminate()
	{
		//IL_000d: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		RectTransform rectTransform = default;
		if (!flag && !((Object)0 == rectTransform))
		{
			if ((object)rectTransform == null)
			{
			}
			if ((object)rectTransform == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F50")]
	[Address(RVA = "0xC5CBCF", Offset = "0xC5CBCF", VA = "0xC5CBCF", Slot = "61")]
	public virtual void MLDNMEJFFHH(Color GIPDFNNJJJA)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Image image = default;
			if ((object)image == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F51")]
	[Address(RVA = "0xC5CCCF", Offset = "0xC5CCCF", VA = "0xC5CCCF", Slot = "33")]
	public override void Hide()
	{
		//IL_0007: Expected Obj, but got I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F52")]
	[Address(RVA = "0xC5CDAA", Offset = "0xC5CDAA", VA = "0xC5CDAA")]
	private void Start()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			int num2 = 0;
			RectTransform rectTransform = default;
			if ((object)rectTransform != null)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F54")]
	[Address(RVA = "0xC5CE7D", Offset = "0xC5CE7D", VA = "0xC5CE7D")]
	public void FMDHDOJEJJL(RectTransform PIABGLFGICC)
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F55")]
	[Address(RVA = "0xC59D06", Offset = "0xC59D06", VA = "0xC59D06")]
	public RectTransform AJHGJDBHPDH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F56")]
	[Address(RVA = "0xC5CE89", Offset = "0xC5CE89", VA = "0xC5CE89")]
	public Image MMOOIBDIGLH()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F57")]
	[Address(RVA = "0xC5CE91", Offset = "0xC5CE91", VA = "0xC5CE91", Slot = "62")]
	public virtual float LGHNBOHDGHA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F58")]
	[Address(RVA = "0xC5CEA4", Offset = "0xC5CEA4", VA = "0xC5CEA4")]
	private void HKHGFAPIBOB()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)image2 == null)
			{
			}
			if ((object)NMDKMCMMPKK() == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F59")]
	[Address(RVA = "0xC5D19D", Offset = "0xC5D19D", VA = "0xC5D19D", Slot = "63")]
	public virtual float LPIENHOGBKJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F5A")]
	[Address(RVA = "0xC5D1B0", Offset = "0xC5D1B0", VA = "0xC5D1B0", Slot = "64")]
	public virtual void NHMCNMMNMJO(Color GIPDFNNJJJA)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Image image = default;
			if ((object)image == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F5B")]
	[Address(RVA = "0xC5D2B0", Offset = "0xC5D2B0", VA = "0xC5D2B0", Slot = "65")]
	public virtual void IOOEIBEAIAK(Color GIPDFNNJJJA)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Image image = default;
			if ((object)image == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F5C")]
	[Address(RVA = "0xC5D3B0", Offset = "0xC5D3B0", VA = "0xC5D3B0")]
	private void LELFLFEMCPI()
	{
		//IL_0015: Invalid comparison between VT and I8
		//IL_001a: Invalid comparison between VT and I4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Vector2 vector = default;
		if (vector != (Vector2)(object)6)
		{
			if (vector != (Vector2)(object)0)
			{
				return;
			}
			int num3 = 0;
			int num4 = 0;
			float num5 = CGNCDIOFOAE.LLNKFLNMCBP(0f, 0f, 0f, 0f);
			int num6 = 0;
		}
		int num7 = 0;
		int num8 = 0;
		float num9 = CGNCDIOFOAE.AMAFAOJKDAL(0f, 0f, 0f, 0f);
		int num10 = 0;
		int num11 = 0;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		int num12 = 0;
		float realtimeSinceStartup3 = Time.realtimeSinceStartup;
	}

	[Token(Token = "0x6001F5D")]
	[Address(RVA = "0xC5DAAC", Offset = "0xC5DAAC", VA = "0xC5DAAC", Slot = "66")]
	public virtual void JHHDPOONJAH(Color GIPDFNNJJJA)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Image image = default;
			if ((object)image == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F5E")]
	[Address(RVA = "0xC5C3DA", Offset = "0xC5C3DA", VA = "0xC5C3DA")]
	private void ABAAAFDOLGN()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((nint)rectTransform > 0)
		{
			int num3 = 0;
			float num4 = CGNCDIOFOAE.LCKDLLKGPLD(0f, 0f, 0f, 0f);
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 != null)
			{
			}
		}
		int num5 = 0;
		int num6 = 0;
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		if ((object)rectTransform3 == null)
		{
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			int num7 = 0;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F5F")]
	[Address(RVA = "0xC5BEEE", Offset = "0xC5BEEE", VA = "0xC5BEEE")]
	public Image OKIDLJMPDLM()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F60")]
	[Address(RVA = "0xC5DBAC", Offset = "0xC5DBAC", VA = "0xC5DBAC")]
	private void KEMCKHMADHE()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)EOGJBHLAOHF() == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F61")]
	[Address(RVA = "0xC5DEAF", Offset = "0xC5DEAF", VA = "0xC5DEAF", Slot = "67")]
	public virtual void PJKMIKGAFFO(float LMFHNKDEFJG, bool EKGNGKBOAHP = true)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (!flag2)
			{
				int num3 = 0;
				float num4 = Mathf.Clamp(0f, 0f, 0f);
				int num5 = 0;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F62")]
	[Address(RVA = "0xC5E182", Offset = "0xC5E182", VA = "0xC5E182")]
	public Image HFPJKKBHMAA()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F63")]
	[Address(RVA = "0xC5E18A", Offset = "0xC5E18A", VA = "0xC5E18A")]
	private void BDDOGFNLEDK()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)FMJDLADADLI() == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F64")]
	[Address(RVA = "0xC5E48D", Offset = "0xC5E48D", VA = "0xC5E48D", Slot = "68")]
	public virtual void BBCPMLJOENH()
	{
		//IL_0007: Expected Obj, but got I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F65")]
	[Address(RVA = "0xC5BFC9", Offset = "0xC5BFC9", VA = "0xC5BFC9")]
	public Image NDOHHAEKKCK()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F66")]
	[Address(RVA = "0xC5E56C", Offset = "0xC5E56C", VA = "0xC5E56C")]
	private void IIJGOHHEBGA()
	{
		int num = 0;
		if (Application.isPlaying)
		{
			int num2 = 0;
			RectTransform rectTransform = default;
			if ((object)rectTransform != null)
			{
			}
		}
	}

	[Token(Token = "0x6001F67")]
	[Address(RVA = "0xC5E636", Offset = "0xC5E636", VA = "0xC5E636")]
	private void MPMFPBCMPOB()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num2 = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		if ((nint)rectTransform > 0)
		{
			int num3 = 0;
			float num4 = CGNCDIOFOAE.LCKDLLKGPLD(0f, 0f, 0f, 0f);
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 != null)
			{
			}
		}
		int num5 = 0;
		int num6 = 0;
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 == null)
		{
		}
		if ((object)rectTransform3 == null)
		{
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			int num7 = 0;
		}
	}

	[Token(Token = "0x6001F68")]
	[Address(RVA = "0xC5E8C5", Offset = "0xC5E8C5", VA = "0xC5E8C5")]
	private void Update()
	{
	}

	[Token(Token = "0x6001F69")]
	[Address(RVA = "0xC5EBF1", Offset = "0xC5EBF1", VA = "0xC5EBF1")]
	private void CEBHMHLBMLL()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)FJDJCDDOEKA() == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F6A")]
	[Address(RVA = "0xC5A4F5", Offset = "0xC5A4F5", VA = "0xC5A4F5")]
	public RectTransform LFGOBCAAJBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F6C")]
	[Address(RVA = "0xC5EEF4", Offset = "0xC5EEF4", VA = "0xC5EEF4", Slot = "69")]
	public virtual void ANOCMPGBOJD()
	{
		//IL_0007: Expected Obj, but got I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			int num = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[SpecialName]
	[Token(Token = "0x6001F6D")]
	[Address(RVA = "0xC5A011", Offset = "0xC5A011", VA = "0xC5A011")]
	public Image FMJDLADADLI()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F6E")]
	[Address(RVA = "0xC5EFD3", Offset = "0xC5EFD3", VA = "0xC5EFD3")]
	public Image PEDAENIKFMG()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F6F")]
	[Address(RVA = "0xC5EFDB", Offset = "0xC5EFDB", VA = "0xC5EFDB")]
	private void IMOHKLLNBOP()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)EOGJBHLAOHF() == null)
			{
			}
			Image image3 = default;
			if ((object)image3 == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F70")]
	[Address(RVA = "0xC5F2DE", Offset = "0xC5F2DE", VA = "0xC5F2DE")]
	private void IGIKGAGMENI()
	{
	}

	[SpecialName]
	[Token(Token = "0x6001F71")]
	[Address(RVA = "0xC5A0EC", Offset = "0xC5A0EC", VA = "0xC5A0EC")]
	public Image EOGJBHLAOHF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F72")]
	[Address(RVA = "0xC5F311", Offset = "0xC5F311", VA = "0xC5F311", Slot = "40")]
	public override float GetMinHeight()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F73")]
	[Address(RVA = "0xC5F324", Offset = "0xC5F324", VA = "0xC5F324", Slot = "34")]
	public override float GetMinWidth()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[SpecialName]
	[Token(Token = "0x6001F74")]
	[Address(RVA = "0xC5F337", Offset = "0xC5F337", VA = "0xC5F337")]
	public Image BJMKOFLLFID()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6001F75")]
	[Address(RVA = "0xC5F33F", Offset = "0xC5F33F", VA = "0xC5F33F", Slot = "30")]
	public override void SetColor(Color GIPDFNNJJJA)
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			Image image = default;
			if ((object)image == null)
			{
			}
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x6001F76")]
	[Address(RVA = "0xC5F43F", Offset = "0xC5F43F", VA = "0xC5F43F", Slot = "70")]
	public virtual void MMFAAHNLMLH(bool PDBGKFKLCMF = true)
	{
		//IL_0007: Expected Obj, but got I4
		//IL_0025: Invalid comparison between VT and I4
		RectTransform rectTransform = default;
		if (!((Object)0 == rectTransform))
		{
			GameObject gameObject = default;
			if ((object)gameObject == null)
			{
			}
			int num = 0;
			gameObject.SetActive(value: true);
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Vector3 vector = default;
			if (vector == (Vector3)(object)0)
			{
			}
		}
	}

	[Token(Token = "0x6001F77")]
	[Address(RVA = "0xC5E8F8", Offset = "0xC5E8F8", VA = "0xC5E8F8")]
	private void GAOFNDNHGCB()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			Image image = default;
			if ((object)image == null)
			{
			}
			Image image2 = default;
			if ((object)image2 == null)
			{
			}
			if (num2 == 0)
			{
			}
			if ((object)image2 == null)
			{
			}
			if ((object)MJGDKEPLEAI == null)
			{
			}
			if (num2 != 0)
			{
			}
		}
	}

	[Token(Token = "0x6001F78")]
	[Address(RVA = "0xC5F574", Offset = "0xC5F574", VA = "0xC5F574")]
	private void PHBKDBEOABO()
	{
		//IL_0021: Expected F4, but got I4
		//IL_0021: Expected F4, but got I4
		//IL_0021: Expected F4, but got I4
		//IL_0021: Expected F4, but got I4
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			int num2 = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			RectTransform rectTransform = default;
			if ((object)rectTransform == null)
			{
			}
			int num3 = 0;
			float num4 = CGNCDIOFOAE.LCKDLLKGPLD(0f, 0f, 0f, 0f);
			RectTransform rectTransform2 = default;
			if ((object)rectTransform2 == null)
			{
			}
			RectTransform rectTransform3 = default;
			if ((object)rectTransform3 == null)
			{
			}
			int num5 = 0;
			int num6 = 0;
			RectTransform rectTransform4 = default;
			if ((object)rectTransform4 == null)
			{
			}
			GameObject gameObject = default;
			if ((object)rectTransform4 == null && (object)gameObject != null)
			{
			}
		}
	}
}
