using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x2000158")]
[ExecuteInEditMode]
[ImageEffectAllowedInSceneView]
public class Effect : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000C3C")]
	public int renderID;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C3D")]
	public int cancelState;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C3E")]
	public GameObject logObj;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C3F")]
	public AvproVideoPlayer avp;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000C40")]
	public UniversalPlayer ump;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C41")]
	public Texture whiteTex;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000C42")]
	public Texture blackTex;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C43")]
	private Texture2D GHBEHPNFNEH;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000C44")]
	private Texture2D KHGADDCBGEK;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C45")]
	[SerializeField]
	private GameObject imageObj;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000C46")]
	[SerializeField]
	private Material _mtrEdge1;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C47")]
	[SerializeField]
	private Material _mtrEdge2;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000C48")]
	[SerializeField]
	private Material _mtrGrid;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C49")]
	[SerializeField]
	private Material _mtrGridVR;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000C4A")]
	[SerializeField]
	private Material _mtrComp;

	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C4B")]
	[SerializeField]
	private Material _mtrBlur1;

	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000C4C")]
	[SerializeField]
	private Material _mtrBlur2;

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C4D")]
	[SerializeField]
	private Material _mtrBlur3;

	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000C4E")]
	[SerializeField]
	private Material _mtrMask;

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C4F")]
	[SerializeField]
	private Material _mtrShift;

	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000C50")]
	[SerializeField]
	private Material _mtrFilt;

	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C51")]
	[SerializeField]
	private Material _mtrYUV;

	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000C52")]
	[SerializeField]
	private Material _mtrVflip;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C53")]
	[SerializeField]
	private Material _mtrVkeep;

	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000C54")]
	[SerializeField]
	private Material _mtrPaint;

	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C55")]
	[SerializeField]
	private Material _mtrDiff;

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000C56")]
	[SerializeField]
	private Material _mtrLine;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C57")]
	[SerializeField]
	private Material _mtrBasic;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000C58")]
	[SerializeField]
	private Material _mtrCopy;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C59")]
	[SerializeField]
	private Material _mtrBlack;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000C5A")]
	[SerializeField]
	private Material _mtrTex;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C5B")]
	[SerializeField]
	private Material _mtrExt;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000C5C")]
	[SerializeField]
	private Material _mtrConv;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000C5D")]
	public EachData eachData;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000C5E")]
	public float blurInt;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000C5F")]
	public uint tmpMargin;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000C60")]
	public bool reqMargin;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000C61")]
	private int[] OLOGLPOBFII;

	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000C62")]
	private int[] KNNKAEJJMBJ;

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000C63")]
	private int GJOGIFHNHDJ;

	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000C64")]
	private float GJCNLJGGDON;

	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000C65")]
	private float KFMANGOMFKG;

	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000C66")]
	private float IGKMIKNHOPP;

	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000C67")]
	public int cellSizeDelay;

	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000C68")]
	public int dispCellSize;

	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000C69")]
	private RenderTexture HDMDAFMNCEB;

	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x4000C6A")]
	private RenderTexture OPAAGGEFLGO;

	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000C6B")]
	private RenderTexture MKPCGMPKEMJ;

	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x4000C6C")]
	private int MEOCMHJJHMG;

	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000C6D")]
	private int BHJENOLDMHK;

	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000C6E")]
	private uint ABHPDGGNPEL;

	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000C6F")]
	public bool reqDebugLog;

	[FieldOffset(Offset = "0xD9")]
	[Token(Token = "0x4000C70")]
	private bool AGGDGPPFPEM;

	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x4000C71")]
	public int checkCount;

	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000C72")]
	public float reserve;

	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x4000C73")]
	public Color spuit;

	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x4000C74")]
	public float aspect;

	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000C75")]
	private readonly Vector3 HLOHGPIGLIE;

	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x4000C76")]
	public int vrID;

	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000C77")]
	private int FLECEAHGOBG;

	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x4000C78")]
	public int skipID;

	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000C79")]
	private int[] HNILPEBGBDN;

	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x4000C7A")]
	private int[] BAGNNAEGDAK;

	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000C7B")]
	private Material EAOHHGPCPBE;

	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x4000C7C")]
	private Camera HJLONBEDANL;

	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000C7D")]
	private bool NGBMKHAHPOC;

	[Token(Token = "0x60035FB")]
	[Address(RVA = "0x8492C9", Offset = "0x8492C9", VA = "0x8492C9")]
	private void DPIOLGIKGNC()
	{
	}

	[Token(Token = "0x60035FC")]
	[Address(RVA = "0x8492D8", Offset = "0x8492D8", VA = "0x8492D8")]
	private void LECDFDLDGCC()
	{
	}

	[Token(Token = "0x60035FD")]
	[Address(RVA = "0x8492E4", Offset = "0x8492E4", VA = "0x8492E4")]
	private Vector3 DBLCEDOIHGH()
	{
		int num = 0;
		int width = Screen.width;
		int height = Screen.height;
		int num2 = 0;
		int height2 = Screen.height;
		int num3 = 0;
		int width2 = Screen.width;
		int num4 = 0;
		int height3 = Screen.height;
		int height4 = Screen.height;
		int num5 = 0;
		int height5 = Screen.height;
		int num6 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60035FE")]
	[Address(RVA = "0x849474", Offset = "0x849474", VA = "0x849474")]
	private void LDENDGBOGPB()
	{
		int num = 0;
		if (!Application.isEditor)
		{
		}
	}

	[Token(Token = "0x60035FF")]
	[Address(RVA = "0x8496A9", Offset = "0x8496A9", VA = "0x8496A9")]
	private Color CMLOBJAPEHI(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		num4++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003600")]
	[Address(RVA = "0x8498A7", Offset = "0x8498A7", VA = "0x8498A7")]
	public void HDLACFNFHMH(float CEFLMGNDPIJ)
	{
	}

	[Token(Token = "0x6003601")]
	[Address(RVA = "0x8498FA", Offset = "0x8498FA", VA = "0x8498FA")]
	private void IBFKAHELBMP(RenderTexture CLOBNDKKALF)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_0013: Expected Obj, but got I4
		//IL_001a: Expected Obj, but got I4
		//IL_001a: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0023: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_0070: Expected Obj, but got I4
		//IL_0070: Expected Obj, but got I4
		//IL_0077: Expected Obj, but got I4
		//IL_0089: Expected Obj, but got I4
		int num = 0;
		RenderTextureFormat format = default;
		RenderTexture temporary = RenderTexture.GetTemporary(num, 0, num, format);
		Graphics.Blit((Texture)0, (RenderTexture)num);
		if ((Object)0 != (Object)num)
		{
			RenderTexture.ReleaseTemporary((RenderTexture)0);
		}
		int num6 = default;
		int num4 = default;
		if (!((Object)0 == (Object)num))
		{
			if (num == 0)
			{
			}
			if (num == 0)
			{
			}
			int num2 = 0;
			if (num2 == 0)
			{
			}
			int num3 = 0;
			Graphics.Blit((Texture)num3, (RenderTexture)num2);
			RenderTexture.ReleaseTemporary((RenderTexture)num3);
			if ((object)temporary != null)
			{
				if (num4 == 0)
				{
				}
				int num5 = 0;
				Graphics.Blit((Texture)num5, (RenderTexture)num6);
				RenderTexture.ReleaseTemporary((RenderTexture)num5);
				RenderTexture renderTexture = default;
				while ((object)renderTexture != null)
				{
				}
				while ((long)renderTexture != 1)
				{
				}
				RenderTexture.ReleaseTemporary((RenderTexture)0);
				/*Error: End of method reached without returning.*/;
			}
		}
		num6 = 0;
		Object.Destroy((Object)num6);
		num4 = 0;
	}

	[Token(Token = "0x6003602")]
	[Address(RVA = "0x849EBB", Offset = "0x849EBB", VA = "0x849EBB")]
	private void DEKDMNENBGJ(Material GGFILLBNILF, string DBELFMLGKPM, float OAJKAKDGFIF)
	{
	}

	[Token(Token = "0x6003603")]
	[Address(RVA = "0x849F12", Offset = "0x849F12", VA = "0x849F12")]
	private void KEHOPOFNGAC()
	{
	}

	[Token(Token = "0x6003604")]
	[Address(RVA = "0x849F1E", Offset = "0x849F1E", VA = "0x849F1E")]
	public void MLNJDLIGEDF(float CEFLMGNDPIJ)
	{
	}

	[Token(Token = "0x6003605")]
	[Address(RVA = "0x849F71", Offset = "0x849F71", VA = "0x849F71")]
	private RenderTexture HGOGCLNHPLD(RenderTexture NCPEDEEBIHD, bool HNCHIANEAOP, bool HFGJJANJJNN, int LDPFOGHAPMO)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001a: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		int num = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(num, 0, 0, (RenderTextureFormat)num);
		Graphics.Blit((Texture)0, temporary);
		bool flag = (Object)0 != temporary;
		if (flag)
		{
			RenderTexture.ReleaseTemporary((RenderTexture)0);
		}
		while (flag)
		{
		}
		return temporary;
	}

	[Token(Token = "0x6003606")]
	[Address(RVA = "0x84A120", Offset = "0x84A120", VA = "0x84A120")]
	private void HENLGPEGAPJ(Material GGFILLBNILF, string DBELFMLGKPM, Texture IDJALJKKCDO)
	{
	}

	[Token(Token = "0x6003607")]
	[Address(RVA = "0x84A165", Offset = "0x84A165", VA = "0x84A165")]
	private void CHNFJHALMDD()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003608")]
	[Address(RVA = "0x84A1EA", Offset = "0x84A1EA", VA = "0x84A1EA")]
	private void KDGFIKDJDMA(Material GGFILLBNILF, string DBELFMLGKPM, float OAJKAKDGFIF)
	{
	}

	[Token(Token = "0x6003609")]
	[Address(RVA = "0x84A241", Offset = "0x84A241", VA = "0x84A241")]
	private void ODBJOAFDHOF()
	{
		int num = 0;
		bool isEditor = Application.isEditor;
		if (isEditor)
		{
			if (!isEditor)
			{
			}
			if (!isEditor)
			{
			}
			int num2 = 0;
		}
	}

	[Token(Token = "0x600360A")]
	[Address(RVA = "0x84A440", Offset = "0x84A440", VA = "0x84A440")]
	private void FJMAACIDKKM(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN, int AAAEJACABIA, int CHGICJAEDAK, out int AFDEDKOMBDP, out int LDPPEDJAAAI)
	{
		Color[] array = default;
		int length2 = default;
		int num10 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			num5++;
			int num6 = 0;
			num6++;
			if (array == null)
			{
			}
			int length = array.Length;
			length += length;
			int num7 = 0;
			num7++;
			if (array.Length <= num7)
			{
				int num8 = 0;
				if (array.Length <= num7)
				{
					int num9 = 0;
					length2 = array.Length;
				}
				if (length2 <= num7)
				{
					num10 = 0;
				}
				if (length2 <= num7)
				{
					num7++;
				}
				num10++;
				if (array == null)
				{
				}
				if (array.Length <= num10)
				{
					break;
				}
			}
		}
		int num11 = 0;
		int length3 = default;
		if (array.Length <= num10)
		{
			int num12 = 0;
			length3 = array.Length;
		}
		if (length3 <= num10)
		{
			int num13 = 0;
		}
		while (length3 <= num10)
		{
		}
	}

	[Token(Token = "0x600360B")]
	[Address(RVA = "0x84A7A8", Offset = "0x84A7A8", VA = "0x84A7A8")]
	private void OOBHOHKKCAF()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600360C")]
	[Address(RVA = "0x84A82B", Offset = "0x84A82B", VA = "0x84A82B")]
	private void LBFEICIBCEJ()
	{
		int num = 0;
		bool isEditor = Application.isEditor;
		if (isEditor)
		{
			int num2 = 0;
			if (!isEditor)
			{
			}
			int num3 = 0;
		}
	}

	[Token(Token = "0x600360D")]
	[Address(RVA = "0x84AA58", Offset = "0x84AA58", VA = "0x84AA58")]
	private void OGEJAFKJKLN(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x600360E")]
	[Address(RVA = "0x84AB38", Offset = "0x84AB38", VA = "0x84AB38")]
	private void MBMOJJKAOMN(Color32[] KPKEHNFOBMA, int NDPHKGMGCLB, int EHJNFCLIALA, int EJMLAIFBFIO, int MNIKLLJMLAD, int KNGGIMOLFIK)
	{
		//IL_0019: Expected I8, but got I4
		//IL_0068: Expected Obj, but got I4
		//IL_00b9: Expected Obj, but got I4
		//IL_010f: Expected Obj, but got I4
		//IL_015c: Expected Obj, but got I4
		//IL_015c: Expected Obj, but got I4
		//IL_0164: Expected Obj, but got I4
		int num = 0;
		num++;
		int num2 = 0;
		int num3 = 0;
		if (num != 0)
		{
			num += num2;
			long num4 = num * -5;
			if (num2 == 0)
			{
			}
			int num5 = 0;
			if (num2 == 0)
			{
			}
			int num6 = 0;
			if (num2 == 0)
			{
			}
			int num7 = 0;
			if (num2 == 0)
			{
			}
			int num8 = 0;
			if (num2 == 0)
			{
			}
			int num9 = 0;
		}
		num2++;
		int num10 = 0;
		if (num2 == 0)
		{
		}
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		Debug.Log(0);
		int num20 = 0;
		num20++;
		if (num20 == 0)
		{
		}
		if (num20 != 0 && num20 == 0)
		{
			int num21 = 0;
		}
		int num22 = 0;
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
		if (num20 == 0)
		{
		}
		int num28 = 0;
		int num29 = 0;
		int num30 = 0;
		int num31 = 0;
		int num32 = 0;
		int num33 = 0;
		int num34 = 0;
		int num35 = 0;
		Debug.Log(num35);
		string text = default;
		if (text == null)
		{
		}
		if (text.start_char <= num35)
		{
			int num36 = 0;
		}
		if (num35 == 0)
		{
		}
		int num37 = 0;
		int num38 = 0;
		int num39 = 0;
		int num40 = 0;
		int num41 = 0;
		int num42 = 0;
		if (num35 == 0)
		{
		}
		int num43 = 0;
		if (num35 == 0)
		{
		}
		int num44 = 0;
		int num45 = 0;
		int num46 = 0;
		int num47 = 0;
		int num48 = 0;
		int num49 = 0;
		int num50 = 0;
		int num51 = 0;
		Debug.Log(num51);
		string text2 = default;
		if (text2 == null)
		{
		}
		if (text2.start_char <= num51)
		{
			int num52 = 0;
		}
		if (text2 == null)
		{
		}
		if (text2.start_char <= num51)
		{
			int num53 = 0;
		}
		if (text2 == null)
		{
		}
		if (text2.start_char <= num51)
		{
			int num54 = 0;
		}
		num51++;
		if (num51 < 85)
		{
			string text3 = string.Concat(0, num51);
			Debug.Log(0);
			int num55 = 0;
			num55++;
		}
	}

	[Token(Token = "0x600360F")]
	[Address(RVA = "0x84B86F", Offset = "0x84B86F", VA = "0x84B86F")]
	private void ECNFNPAMECD()
	{
		int num = 0;
		if (!Application.isEditor)
		{
		}
	}

	[Token(Token = "0x6003610")]
	[Address(RVA = "0x84BA82", Offset = "0x84BA82", VA = "0x84BA82")]
	private uint EHKOFDKCDAK(int NNICBBBKIOP, int JDHJHGHMMAN)
	{
		return 122u;
	}

	[Token(Token = "0x6003611")]
	[Address(RVA = "0x84BA9B", Offset = "0x84BA9B", VA = "0x84BA9B")]
	private void CKBJINKAOIL(RenderTexture MKGCKNBLFMJ, RenderTexture AFCEPKLMGPD)
	{
		//IL_00ac: Expected VT, but got I4
		//IL_00b7: Expected VT, but got I4
		//IL_00c6: Expected VT, but got I4
		bool flag = default;
		Color32[] array = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			RenderTexture active = RenderTexture.active;
			int frameCount = Time.frameCount;
			if (frameCount == 1)
			{
				int num3 = 0;
				if (flag)
				{
					goto IL_0052;
				}
				if (num2 == 0)
				{
				}
				if (num2 != 0)
				{
				}
			}
			int num4 = 0;
			RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0, RenderTextureFormat.ARGB32);
			if (frameCount == 0)
			{
			}
			int num5 = 0;
			int num6 = 0;
			RenderTexture.active = AFCEPKLMGPD;
			int num7 = 0;
			if (!(MKGCKNBLFMJ == this))
			{
				goto IL_0052;
			}
			goto IL_00c6;
			IL_0052:
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			if (array == null)
			{
			}
			int length = array.Length;
			int num12 = 0;
			if (length <= 1 || ((long)array <= 1 && array.Length > 1))
			{
				continue;
			}
			if (array.Length <= 1)
			{
				int num13 = 0;
			}
			int num14 = 0;
			num14++;
			int num15 = 0;
			array[47] = (Color32)num12;
			array[48] = (Color32)num12;
			if (num12 <= 1)
			{
				break;
			}
			array[48] = (Color32)1;
			goto IL_00c6;
			IL_00c6:
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			if (num18 == 0)
			{
			}
			if (num18 == 0)
			{
			}
			int num19 = 0;
			break;
		}
		int num20 = 0;
	}

	[Token(Token = "0x6003612")]
	[Address(RVA = "0x84C5D7", Offset = "0x84C5D7", VA = "0x84C5D7")]
	private void Update()
	{
	}

	[Token(Token = "0x6003613")]
	[Address(RVA = "0x84C5E3", Offset = "0x84C5E3", VA = "0x84C5E3")]
	public void HLABNHMNGKH(float CEFLMGNDPIJ)
	{
	}

	[Token(Token = "0x6003614")]
	[Address(RVA = "0x84C636", Offset = "0x84C636", VA = "0x84C636")]
	private void PNNIDOEOBFJ()
	{
		int num = 0;
		if (!Application.isEditor)
		{
		}
	}

	[Token(Token = "0x6003615")]
	[Address(RVA = "0x84C86E", Offset = "0x84C86E", VA = "0x84C86E")]
	private void BBBJPLLJNDM(Color32[] KPKEHNFOBMA, int NDPHKGMGCLB, int EHJNFCLIALA, int EJMLAIFBFIO, int MNIKLLJMLAD, int KNGGIMOLFIK)
	{
		//IL_0038: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		//IL_00ff: Expected Obj, but got I4
		//IL_00bf: Expected Obj, but got I4
		int num = 0;
		num++;
		int num2 = 0;
		uint num3 = default;
		int num14 = default;
		if (num3 != 0)
		{
			num3 += (uint)num;
			uint num4 = default;
			if (num4 == 0)
			{
			}
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			Debug.Log(0);
			num14 = 0;
			Debug.Log(0);
		}
		int num15 = 0;
		num += 8;
		num14++;
		string text = default;
		if (text == null)
		{
		}
		num15 -= num;
		int num16 = 0;
		if (text == null)
		{
		}
		int num17 = 0;
		if (text == null)
		{
		}
		int num18 = 0;
		num15++;
		if (num15 > num15)
		{
			if (num15 == 0)
			{
			}
			int num19 = 0;
			if (num15 == 0)
			{
			}
			int num20 = 0;
			if (num15 == 0)
			{
			}
			int num21 = 0;
			int num22 = 0;
			int num23 = 0;
			int num24 = 0;
			int num25 = 0;
			int num26 = 0;
			int num27 = 0;
			if (num15 == 0)
			{
			}
			int num28 = 0;
			int num29 = 0;
			int num30 = 0;
			int num31 = 0;
			int num32 = 0;
			int num33 = 0;
			Debug.Log(0);
			string text2 = default;
			if (text2 == null)
			{
			}
			if (text2.start_char <= num33)
			{
				int num34 = 0;
			}
		}
		int num35 = 0;
		int num36 = 0;
		int num37 = 0;
		int num38 = 0;
		int num39 = 0;
		int num40 = 0;
		int num41 = 0;
		int num42 = 0;
		int num43 = 0;
		int num44 = 0;
		int num45 = 0;
		int num46 = 0;
		int num47 = 0;
		Debug.Log(0);
		string text3 = default;
		if (text3 == null)
		{
		}
		int num48 = 0;
		if (text3 == null)
		{
		}
		int num49 = 0;
		if (text3 == null)
		{
		}
		int num50 = 0;
	}

	[Token(Token = "0x6003616")]
	[Address(RVA = "0x84D5D5", Offset = "0x84D5D5", VA = "0x84D5D5")]
	private void GCEHOMPLPMJ(Color32[] KPKEHNFOBMA)
	{
		ulong num = default;
		if (num == 0)
		{
		}
		ulong num2 = default;
		num -= num2;
		ulong num3 = default;
		if (num3 == 0)
		{
		}
		int num4 = 0;
		if (num3 == 0)
		{
		}
		int num5 = 0;
		num4++;
		while (num4 != 45)
		{
		}
		if (num4 == 0)
		{
		}
		uint num6 = default;
		if (num6 == 0)
		{
		}
		int num7 = 0;
		if (num6 == 0)
		{
		}
		int num8 = 0;
		if ((int)num6 > 0)
		{
			if (num6 == 0)
			{
			}
			int num9 = 0;
		}
		if (0 == 0)
		{
		}
		uint num10 = num6 + 1;
		int num11 = 0;
		uint num12 = num6 + 1;
		int num13 = 0;
		if (num12 == 0)
		{
		}
		int num14 = 0;
		num13++;
		while (num13 != 8)
		{
		}
		num12++;
		if (num11 == 0)
		{
		}
		int num15 = 0;
	}

	[Token(Token = "0x6003617")]
	[Address(RVA = "0x84EA96", Offset = "0x84EA96", VA = "0x84EA96")]
	private void NFCIKDEFENO(RenderTexture CLOBNDKKALF)
	{
		//IL_0019: Expected Obj, but got I4
		//IL_0031: Expected Obj, but got I4
		//IL_0031: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_0073: Expected Obj, but got I4
		//IL_0050: Expected Obj, but got I4
		//IL_0050: Expected Obj, but got I4
		//IL_0057: Expected Obj, but got I4
		//IL_0097: Expected Obj, but got I4
		//IL_0097: Expected Obj, but got I4
		//IL_009e: Expected Obj, but got I4
		//IL_00be: Expected Obj, but got I4
		//IL_00c5: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(num3, 0, 0, (RenderTextureFormat)num2);
		Graphics.Blit((Texture)num3, temporary);
		bool flag = default;
		if (flag)
		{
			RenderTexture.ReleaseTemporary((RenderTexture)num3);
		}
		int num4 = num3 * (flag ? 1 : 0);
		int height = default;
		int num8 = default;
		if (!((Object)0 == (Object)num3))
		{
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			int num5 = 0;
			if (num5 == 0)
			{
			}
			int num6 = 0;
			Graphics.Blit((Texture)num6, (RenderTexture)num5);
			RenderTexture.ReleaseTemporary((RenderTexture)num6);
			int num7 = 0;
			num7++;
			RenderTexture temporary2 = default;
			if (num2 == num7)
			{
				if (num2 != 1)
				{
					goto IL_0069;
				}
			}
			else
			{
				if (num8 == 0)
				{
				}
				int num9 = 0;
				RenderTextureFormat format = default;
				temporary2 = RenderTexture.GetTemporary(num9, height, num9, format);
				Graphics.Blit((Texture)num9, (RenderTexture)num7);
				RenderTexture.ReleaseTemporary((RenderTexture)num9);
				int num10 = 0;
				num10++;
				while (1 != num10)
				{
				}
				while (1L != 1L)
				{
				}
			}
			int num11 = 0;
			Graphics.Blit((Texture)num11, temporary2);
			RenderTexture.ReleaseTemporary((RenderTexture)num11);
			/*Error: End of method reached without returning.*/;
		}
		goto IL_0069;
		IL_0069:
		height = 0;
		Object.Destroy((Object)height);
		num8 = 0;
	}

	[Token(Token = "0x6003618")]
	[Address(RVA = "0x84F081", Offset = "0x84F081", VA = "0x84F081")]
	private void LMOAPOBLOGN(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6003619")]
	[Address(RVA = "0x84F161", Offset = "0x84F161", VA = "0x84F161")]
	private void KOCPOKCBOPO()
	{
		int num = 0;
		bool isEditor = Application.isEditor;
		if (isEditor)
		{
			int num2 = 0;
			if (!isEditor)
			{
			}
			if (!isEditor)
			{
			}
			int num3 = 0;
		}
	}

	[Token(Token = "0x600361A")]
	[Address(RVA = "0x84F35D", Offset = "0x84F35D", VA = "0x84F35D")]
	private void FMPJIPHEOAD()
	{
	}

	[Token(Token = "0x600361B")]
	[Address(RVA = "0x84F369", Offset = "0x84F369", VA = "0x84F369")]
	private void PIIOIOMKOFH()
	{
	}

	[Token(Token = "0x600361C")]
	[Address(RVA = "0x84F375", Offset = "0x84F375", VA = "0x84F375")]
	private void GLGGMPDLHNL(RenderTexture CLOBNDKKALF)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_0013: Expected Obj, but got I4
		//IL_001a: Expected Obj, but got I4
		//IL_001a: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0027: Expected Obj, but got I4
		//IL_008f: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_0061: Expected Obj, but got I4
		//IL_0061: Expected Obj, but got I4
		//IL_0068: Expected Obj, but got I4
		int num = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(num, 0, 0, (RenderTextureFormat)num);
		Graphics.Blit((Texture)0, (RenderTexture)num);
		int num2 = default;
		if ((Object)0 != (Object)num)
		{
			num2 = 0;
			RenderTexture.ReleaseTemporary((RenderTexture)num2);
		}
		int num3 = num2 * num;
		int num6 = default;
		if (!((Object)0 == (Object)num))
		{
			if (num == 0)
			{
			}
			if (num == 0)
			{
			}
			if (num == 0)
			{
			}
			int num4 = 0;
			if (num4 == 0)
			{
			}
			int num5 = 0;
			RenderTexture.ReleaseTemporary((RenderTexture)num5);
			num6 = 0;
			Graphics.Blit((Texture)num6, (RenderTexture)num4);
			RenderTexture.ReleaseTemporary((RenderTexture)num6);
			switch (num5)
			{
			}
			if (num6 == 0)
			{
			}
			int num7 = 0;
			RenderTextureFormat format = default;
			RenderTexture temporary2 = RenderTexture.GetTemporary(num7, num5, num7, format);
		}
		Object.Destroy((Object)0);
		if (num6 == 0)
		{
		}
		int num8 = 0;
	}

	[Token(Token = "0x600361D")]
	[Address(RVA = "0x84F912", Offset = "0x84F912", VA = "0x84F912")]
	public Effect()
	{
		int num = 0;
	}

	[Token(Token = "0x600361E")]
	[Address(RVA = "0x84FA15", Offset = "0x84FA15", VA = "0x84FA15")]
	private RenderTexture APJLJBBMPDK(RenderTexture NCPEDEEBIHD, bool HNCHIANEAOP, bool HFGJJANJJNN, int LDPFOGHAPMO)
	{
		//IL_0008: Expected Obj, but got I4
		//IL_0026: Expected Obj, but got I4
		//IL_002e: Expected Obj, but got I4
		uint num2 = default;
		ulong num3 = default;
		RenderTextureFormat format = default;
		while (true)
		{
			int num = 0;
			RenderTexture.ReleaseTemporary((RenderTexture)num);
			num2 += num2;
			if (num3 == 0)
			{
			}
			RenderTexture temporary = RenderTexture.GetTemporary(0, num, (int)num2, format);
			Graphics.Blit((Texture)0, temporary);
			if ((Object)0 != temporary)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x600361F")]
	[Address(RVA = "0x84FBDA", Offset = "0x84FBDA", VA = "0x84FBDA")]
	private void NILAKOEGHDG(Material GGFILLBNILF, string DBELFMLGKPM, Texture IDJALJKKCDO)
	{
	}

	[Token(Token = "0x6003620")]
	[Address(RVA = "0x84FC1F", Offset = "0x84FC1F", VA = "0x84FC1F")]
	private void HEAFLIFFKKB()
	{
		int num = 0;
		if (!Application.isEditor)
		{
		}
	}

	[Token(Token = "0x6003621")]
	[Address(RVA = "0x84FE36", Offset = "0x84FE36", VA = "0x84FE36")]
	private void CINPJKFJIKG(Material GGFILLBNILF, string DBELFMLGKPM, float OAJKAKDGFIF)
	{
	}

	[Token(Token = "0x6003622")]
	[Address(RVA = "0x84FE8D", Offset = "0x84FE8D", VA = "0x84FE8D")]
	private void MAOMLJFJIHP(Color32[] KPKEHNFOBMA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		num5++;
		uint num6 = default;
		if (num6 == 0)
		{
		}
		int num7 = 0;
		if (num6 == 0)
		{
		}
		int num8 = 0;
		uint num9 = default;
		if (num9 == 0)
		{
		}
		uint num11 = default;
		uint num10 = num11 + 1;
		int num12 = 0;
		while (num10 != 68)
		{
		}
		if ((int)num10 > 0)
		{
		}
		if (num10 == 0)
		{
		}
		int num13 = 0;
		if (num10 == 0)
		{
		}
		int num14 = 0;
	}

	[Token(Token = "0x6003623")]
	[Address(RVA = "0x8518E9", Offset = "0x8518E9", VA = "0x8518E9")]
	public void ILAOCBNGICP(float CEFLMGNDPIJ)
	{
	}

	[Token(Token = "0x6003624")]
	[Address(RVA = "0x85193C", Offset = "0x85193C", VA = "0x85193C")]
	public void AdjustPitch(bool CHDANEMJMNA)
	{
		int num = 0;
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		if ((object)transform == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		Vector3 zero = Vector3.zero;
		Transform transform2 = default;
		if ((object)transform2 != null)
		{
		}
	}

	[Token(Token = "0x6003625")]
	[Address(RVA = "0x851ACD", Offset = "0x851ACD", VA = "0x851ACD")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003626")]
	[Address(RVA = "0x851B52", Offset = "0x851B52", VA = "0x851B52")]
	private void ELFHGAKONAE(Color32[] KPKEHNFOBMA)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		int num = 0;
		int num2 = 0;
		ulong num3 = default;
		if (num3 == 0)
		{
		}
		int num4 = 0;
		num2++;
		while (num2 != 42)
		{
		}
		if (num2 == 0)
		{
		}
		uint num5 = (uint)(int)(num5 + KPKEHNFOBMA);
		num5 += num5;
		int num6 = 0;
		num6++;
		int num7 = 0;
		int num8 = 0;
		num8++;
		int num9 = 0;
		num9++;
		if (num3 == 0)
		{
		}
		int num10 = 0;
	}

	[Token(Token = "0x6003627")]
	[Address(RVA = "0x851D47", Offset = "0x851D47", VA = "0x851D47")]
	private void OnRenderImage(RenderTexture EMMPIIEKPBI, RenderTexture KAFFEOHKAPD)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003628")]
	[Address(RVA = "0x856826", Offset = "0x856826", VA = "0x856826")]
	private void PPGLIFECPAJ(Color32[] KPKEHNFOBMA)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected I4, but got Unknown
		int num = 0;
		int num2 = 0;
		uint num3 = (uint)(int)(num3 - KPKEHNFOBMA);
		int num4 = 0;
		num4++;
		uint num6 = default;
		uint num5 = num6 + 1;
		if (KPKEHNFOBMA == null)
		{
		}
		int num7 = 0;
		if (num4 == 0)
		{
		}
		int num8 = 0;
		if (num4 == 0)
		{
		}
		int num9 = 0;
		uint num10 = num10 + 1;
		while (num5 != 11)
		{
		}
		num10++;
		if (num5 == 0)
		{
		}
		int num11 = 0;
		int num12 = 0;
		if (num5 == 0)
		{
		}
		num12++;
		if (num5 == 0)
		{
		}
		int num13 = 0;
	}

	[Token(Token = "0x6003629")]
	[Address(RVA = "0x856BCC", Offset = "0x856BCC", VA = "0x856BCC")]
	public void CCHMHEOOECN(Texture BEPLKDLKLOO, RenderTexture KAFFEOHKAPD, bool BIIMICGKGEP = false)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		uint num4 = num4 + num4;
		int num5 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0, RenderTextureFormat.ARGB32);
		int num6 = 0;
		int num7 = 0;
		int num8 = default;
		if (num8 == 0)
		{
		}
		int num9 = 0;
		int num10 = default;
		num8 = num10;
		num8++;
		int num11 = 0;
		num9 += num9;
		uint num12 = num12 + 0;
		num12 += num12;
		int num14 = default;
		if (num12 != 0)
		{
			if (num12 != 29 && num12 != 33)
			{
				goto IL_00e6;
			}
			int num13 = 0;
			num14 = 0;
		}
		RenderTexture renderTexture = default;
		uint num15 = default;
		if ((nint)renderTexture == (int)num15 || (long)renderTexture == 5 || (long)renderTexture != 74)
		{
		}
		int num16 = 0;
		uint num17 = default;
		if (num17 == 16)
		{
		}
		if (num17 != 4294967240u && num17 != 2)
		{
			if (num14 == 0)
			{
			}
			int num18 = 0;
			Color green = Color.green;
			int num19 = 0;
			int num20 = 0;
			int num21 = 0;
			if (num9 == 0)
			{
			}
			int num22 = 0;
			int num23 = 0;
			num23++;
		}
		int num24 = 0;
		num24++;
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
		num27++;
		RenderTexture renderTexture2 = default;
		if ((long)renderTexture2 != 5 && (long)renderTexture2 != 58)
		{
			goto IL_00e6;
		}
		goto IL_014a;
		IL_00e6:
		num9 += num9;
		uint num28 = num28 + num28;
		int num29 = 0;
		int num30 = 0;
		num30++;
		int num31 = 0;
		int num32 = 0;
		uint num33 = default;
		if ((num33 == 16 && num32 == 0) || num32 != 0)
		{
			int num34 = 0;
		}
		int num35 = 0;
		if (num32 == 0)
		{
		}
		if (num32 < 2)
		{
		}
		if (num32 == 0)
		{
		}
		if (num35 == 0)
		{
		}
		int num36 = 0;
		int num37 = 0;
		if (num32 == 0)
		{
		}
		if (num32 != 0)
		{
			int num38 = 0;
		}
		int num39 = 0;
		int num40 = 0;
		goto IL_014a;
		IL_014a:
		RenderTexture renderTexture3 = default;
		if ((long)renderTexture3 == 2 || (long)renderTexture3 == 46)
		{
			int num41 = 0;
		}
		if (num32 == 0)
		{
		}
		if (num32 == 0)
		{
		}
		if (num32 == 0)
		{
		}
		int num42 = 0;
		int num43 = 0;
		if (200 != 0)
		{
		}
		if (num32 == 0)
		{
		}
		int num44 = 0;
		int num45 = 0;
		if (200 == 0)
		{
		}
		int num46 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600362A")]
	[Address(RVA = "0x85AF90", Offset = "0x85AF90", VA = "0x85AF90")]
	public void FFOPIHGGIOC(bool CHDANEMJMNA)
	{
		int num = 0;
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		if ((object)transform == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		Vector3 zero = Vector3.zero;
		Transform transform2 = default;
		if ((object)transform2 != null)
		{
		}
	}

	[Token(Token = "0x600362B")]
	[Address(RVA = "0x85A0A4", Offset = "0x85A0A4", VA = "0x85A0A4")]
	private void DMDAOGCBJEF(RenderTexture CLOBNDKKALF)
	{
		//IL_001d: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0098: Expected Obj, but got I4
		//IL_0061: Expected Obj, but got I4
		//IL_0061: Expected Obj, but got I4
		//IL_0068: Expected Obj, but got I4
		//IL_00bc: Expected Obj, but got I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00fc: Expected Obj, but got I4
		uint num = num + num;
		if (num == 0)
		{
		}
		int num2 = 0;
		RenderTextureFormat format = default;
		RenderTexture temporary = RenderTexture.GetTemporary(num2, 0, (int)num, format);
		Graphics.Blit((Texture)0, (RenderTexture)num2);
		if ((Object)0 != (Object)num2)
		{
			RenderTexture.ReleaseTemporary((RenderTexture)0);
		}
		int num6 = default;
		if (!((Object)0 == (Object)num2))
		{
			if (num2 == 0)
			{
			}
			if (num2 == 0)
			{
			}
			int num3 = 0;
			RenderTextureFormat format2 = default;
			RenderTexture temporary2 = RenderTexture.GetTemporary(num3, (int)num, num3, format2);
			if (num3 == 0)
			{
			}
			int num4 = 0;
			Graphics.Blit((Texture)num4, (RenderTexture)num3);
			RenderTexture.ReleaseTemporary((RenderTexture)num4);
			int num5 = 0;
			num5++;
			bool flag = (int)num > num5;
			bool flag2 = (flag ? 1 : 0) > num5;
			flag2 = (byte)((flag2 ? 1u : 0u) + (flag ? 1u : 0u)) != 0;
			if ((flag ? 1 : 0) == num5)
			{
				if (num != 1)
				{
					goto IL_0092;
				}
			}
			else
			{
				if (num6 == 0)
				{
				}
				int num7 = 0;
				RenderTexture temporary3 = RenderTexture.GetTemporary(num7, flag2 ? 1 : 0, num6, (RenderTextureFormat)num7);
				Graphics.Blit((Texture)num7, temporary3);
				RenderTexture.ReleaseTemporary(temporary3);
				int num8 = 0;
				num8++;
				bool flag3 = (flag2 ? 1 : 0) > num8;
				bool flag4 = (nint)temporary3 > num8;
				temporary3 = (RenderTexture)(temporary3 + flag4);
				flag = flag3;
				while ((nint)temporary3 != num8)
				{
				}
				flag = flag3;
				while (!flag2)
				{
				}
			}
			RenderTexture.ReleaseTemporary((RenderTexture)0);
			/*Error: End of method reached without returning.*/;
		}
		goto IL_0092;
		IL_0092:
		Object.Destroy((Object)0);
		num6 = 0;
	}

	[Token(Token = "0x600362C")]
	[Address(RVA = "0x85A6CA", Offset = "0x85A6CA", VA = "0x85A6CA")]
	private void ANGCENOMNIL(Material GGFILLBNILF, string DBELFMLGKPM, Vector4 MJDKKKJBKMM)
	{
	}

	[Token(Token = "0x600362D")]
	[Address(RVA = "0x85B129", Offset = "0x85B129", VA = "0x85B129")]
	private Color FLPLINNCDGL(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		num4++;
		int num5 = 0;
		num5++;
		int num6 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600362E")]
	[Address(RVA = "0x85B32F", Offset = "0x85B32F", VA = "0x85B32F")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600362F")]
	[Address(RVA = "0x85B33E", Offset = "0x85B33E", VA = "0x85B33E")]
	private void LBOEMMGDIMJ(RenderTexture MKGCKNBLFMJ, RenderTexture AFCEPKLMGPD)
	{
		//IL_011a: Expected VT, but got I4
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected I4, but got Unknown
		int num = 0;
		int num2 = 0;
		RenderTexture active = RenderTexture.active;
		if (Time.frameCount == 1)
		{
			int num3 = 0;
			bool flag = default;
			if (flag)
			{
				goto IL_0071;
			}
		}
		if (num2 == 0)
		{
		}
		int num4 = 0;
		ulong num5 = default;
		if (num5 == 536870912)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0, RenderTextureFormat.ARGB32);
			if (num5 == 0)
			{
			}
			int num6 = 0;
			int num7 = 0;
			if (num4 == 0)
			{
			}
			int num8 = 0;
			uint num9 = num9 + num9;
			if (num5 == 0)
			{
			}
			int num10 = 0;
			RenderTextureFormat format = AFCEPKLMGPD.format;
			int num11 = 0;
			RenderTexture.ReleaseTemporary(MKGCKNBLFMJ);
			goto IL_0071;
		}
		goto IL_011a;
		IL_0071:
		int num12 = 0;
		Object.Destroy(this);
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		if (164516 == 0)
		{
		}
		if (164516 == 0)
		{
		}
		if (164516 == 0)
		{
		}
		Color32[] array = default;
		if (array == null)
		{
		}
		int length = array.Length;
		int length2 = array.Length;
		Color32 color = default;
		int length4 = default;
		int num18 = default;
		if (length > 0)
		{
			int num16 = 0;
			int num17 = 0;
			num18 = 0;
			int length3 = default;
			if (length2 <= num18)
			{
				int num19 = 0;
				length3 = array.Length;
			}
			color = array[num18];
			if (length3 > num18)
			{
			}
			int num20 = 0;
			length4 = array.Length;
			num20 += color;
			num18++;
		}
		if (length4 == 0)
		{
			int num21 = 0;
		}
		array[47] = color;
		array[48] = (Color32)num18;
		goto IL_011a;
		IL_011a:
		if (num18 == 0)
		{
		}
		int num22 = 0;
		int num23 = 0;
		if (array == null)
		{
		}
		int num24 = 0;
		uint num25 = num25 + num25;
		if (num18 == 0)
		{
		}
		int num26 = 0;
		int num27 = 0;
		int num28 = 0;
		int num29 = 0;
		bool flag2 = default;
		if (!flag2)
		{
			RenderTexture renderTexture = default;
			if ((object)renderTexture == null)
			{
			}
			if ((object)renderTexture != null)
			{
			}
		}
		int num30 = 0;
		int num31 = 0;
		int num32 = 0;
		int num33 = 0;
		int num34 = 0;
	}

	[Token(Token = "0x6003630")]
	[Address(RVA = "0x85BE92", Offset = "0x85BE92", VA = "0x85BE92")]
	private void LCMKIECMBPA()
	{
		int num = 0;
		bool isEditor = Application.isEditor;
		if (isEditor)
		{
			int num2 = 0;
			if (!isEditor)
			{
			}
			if (!isEditor)
			{
			}
			int num3 = 0;
		}
	}

	[Token(Token = "0x6003631")]
	[Address(RVA = "0x84F03C", Offset = "0x84F03C", VA = "0x84F03C")]
	private void CINPJKFJIKG(Material GGFILLBNILF, string DBELFMLGKPM, Texture IDJALJKKCDO)
	{
	}

	[Token(Token = "0x6003632")]
	[Address(RVA = "0x85C08E", Offset = "0x85C08E", VA = "0x85C08E")]
	public void ApplyFoV(float CEFLMGNDPIJ)
	{
	}

	[Token(Token = "0x6003633")]
	[Address(RVA = "0x85C0E1", Offset = "0x85C0E1", VA = "0x85C0E1")]
	private void EIAGELJBHON(Texture IDJALJKKCDO)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		if ((object)temporary == null)
		{
		}
		if ((object)temporary == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		num4++;
		int num5 = 0;
		num5++;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
	}

	[Token(Token = "0x6003634")]
	[Address(RVA = "0x85CA11", Offset = "0x85CA11", VA = "0x85CA11")]
	public void PLPMOBIJEIJ(bool CHDANEMJMNA)
	{
		int num = 0;
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		if ((object)transform == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		Vector3 zero = Vector3.zero;
		Transform transform2 = default;
		if ((object)transform2 != null)
		{
		}
	}

	[Token(Token = "0x6003635")]
	[Address(RVA = "0x85C9F5", Offset = "0x85C9F5", VA = "0x85C9F5")]
	private uint ADJNBCNLCFH(int NNICBBBKIOP, int JDHJHGHMMAN)
	{
		return 250u;
	}

	[Token(Token = "0x6003636")]
	[Address(RVA = "0x85CBAA", Offset = "0x85CBAA", VA = "0x85CBAA")]
	private void IKCFNMIHMEE(Texture IDJALJKKCDO)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		if ((object)temporary == null)
		{
		}
		if ((object)temporary == null)
		{
		}
		int num3 = 0;
	}

	[Token(Token = "0x6003637")]
	[Address(RVA = "0x851129", Offset = "0x851129", VA = "0x851129")]
	private void KPDBLFPJBKH(Color32[] KPKEHNFOBMA, int NDPHKGMGCLB, int EHJNFCLIALA, int EJMLAIFBFIO, int MNIKLLJMLAD, int KNGGIMOLFIK)
	{
		//IL_000c: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I4
		//IL_00a4: Expected Obj, but got I4
		int num = 0;
		num++;
		Debug.Log(0);
		num++;
		int num2 = 0;
		int num3 = 0;
		num3++;
		int num4 = 0;
		while (num3 == 0)
		{
		}
		num2 -= num3;
		int num14 = default;
		if (num2 != 0)
		{
			if (num2 == 0)
			{
			}
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			num14 = 0;
			Debug.Log(num14);
		}
		string text = default;
		if (text == null)
		{
		}
		if (text.start_char <= num2)
		{
			int num15 = 0;
		}
		if (num2 == 0)
		{
		}
		int num16 = 0;
		if (num2 == 0)
		{
		}
		int num17 = 0;
		int num18 = 0;
		num18++;
		if (num14 != 0)
		{
			uint num19 = default;
			if (num19 == 0)
			{
			}
			int num20 = 0;
			int num21 = 0;
			int num22 = 0;
			int num23 = 0;
			int num24 = 0;
			int num25 = 0;
			int num26 = 0;
			int num27 = 0;
			int num28 = 0;
			Debug.Log(0);
		}
		uint num29 = num29 - num29;
		int num30 = 0;
	}

	[Token(Token = "0x6003638")]
	[Address(RVA = "0x85CDE4", Offset = "0x85CDE4", VA = "0x85CDE4")]
	private void HFFCNGMAKNJ(Texture IDJALJKKCDO)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		if ((object)temporary == null)
		{
		}
		if ((object)temporary == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		num4++;
		int num5 = 0;
		num5++;
		int num6 = 0;
		int num7 = 0;
	}

	[Token(Token = "0x6003639")]
	[Address(RVA = "0x85A958", Offset = "0x85A958", VA = "0x85A958")]
	private void PDGNLPACPIM(Material GGFILLBNILF, string DBELFMLGKPM, Texture IDJALJKKCDO)
	{
	}

	[Token(Token = "0x600363A")]
	[Address(RVA = "0x85D027", Offset = "0x85D027", VA = "0x85D027")]
	private void DBCELBJJIEJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x600363B")]
	[Address(RVA = "0x85D0AB", Offset = "0x85D0AB", VA = "0x85D0AB")]
	private Vector3 KLENPBNAMDA()
	{
		int num = 0;
		int width = Screen.width;
		int height = Screen.height;
		int num2 = 0;
		int height2 = Screen.height;
		int num3 = 0;
		int width2 = Screen.width;
		int num4 = 0;
		int height3 = Screen.height;
		int height4 = Screen.height;
		int num5 = 0;
		int height5 = Screen.height;
		int num6 = 0;
		int num7 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600363C")]
	[Address(RVA = "0x85D246", Offset = "0x85D246", VA = "0x85D246")]
	private unsafe Vector3 JFFPPFGCDDH()
	{
		int num = 0;
		int width = Screen.width;
		int height = Screen.height;
		int value = 0;
		int height2 = Screen.height;
		int num2 = 0;
		int width2 = Screen.width;
		int num3 = 0;
		int height3 = Screen.height;
		int height4 = Screen.height;
		int num4 = 0;
		int height5 = Screen.height;
		((int*)num)->m_value = value;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600363D")]
	[Address(RVA = "0x85D3D9", Offset = "0x85D3D9", VA = "0x85D3D9")]
	private void HJAGACHFHIM(Color32[] KPKEHNFOBMA)
	{
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (KPKEHNFOBMA == null)
			{
			}
			if (KPKEHNFOBMA == null)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x600363E")]
	[Address(RVA = "0x85D56E", Offset = "0x85D56E", VA = "0x85D56E")]
	private void BFNMPONLDFI(Color32[] KPKEHNFOBMA)
	{
		uint num = default;
		bool flag = num == 0;
		flag = (byte)((flag ? 1u : 0u) + (flag ? 1u : 0u)) != 0;
		uint num2 = num2 - (flag ? 1u : 0u);
		int num3 = 0;
		num3++;
		if (num == 0)
		{
		}
		int num4 = 0;
		flag = (byte)((flag ? 1u : 0u) + (flag ? 1u : 0u)) != 0;
		if (num == 0)
		{
		}
		int num5 = 0;
		if (!flag)
		{
		}
		bool flag2 = (byte)((flag ? 1u : 0u) + 1u) != 0;
		int num6 = 0;
		flag = flag2;
		if ((flag ? 1 : 0) < (true ? 1 : 0))
		{
			if (!flag)
			{
			}
			int num7 = 0;
		}
		if (!flag)
		{
		}
		int num8 = 0;
	}

	[Token(Token = "0x600363F")]
	[Address(RVA = "0x85D92B", Offset = "0x85D92B", VA = "0x85D92B")]
	private void LCPAFGKNDHG()
	{
	}

	[Token(Token = "0x6003640")]
	[Address(RVA = "0x85D937", Offset = "0x85D937", VA = "0x85D937")]
	private void HBEALIOMLCF(Texture IDJALJKKCDO)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		if ((object)temporary == null)
		{
		}
		if ((object)temporary == null)
		{
		}
		int num3 = 0;
		num3++;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
	}

	[Token(Token = "0x6003641")]
	[Address(RVA = "0x84DAB8", Offset = "0x84DAB8", VA = "0x84DAB8")]
	private void PLOCJGPKFOE(Color32[] KPKEHNFOBMA, int NDPHKGMGCLB, int EHJNFCLIALA, int EJMLAIFBFIO, int MNIKLLJMLAD, int KNGGIMOLFIK)
	{
		//IL_0042: Expected Obj, but got I4
		//IL_008d: Expected Obj, but got I4
		//IL_00cc: Expected Obj, but got I4
		//IL_0105: Expected Obj, but got I4
		//IL_010d: Expected Obj, but got I4
		//IL_010d: Expected Obj, but got I4
		//IL_0115: Expected Obj, but got I4
		int num = 0;
		ulong num2 = default;
		if (num2 == 0)
		{
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		if (num2 == 0)
		{
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		Debug.Log(num17);
		int num18 = 0;
		if (num17 == 0)
		{
		}
		if (num17 != 0 && num17 == 0)
		{
			int num19 = 0;
		}
		int num20 = 0;
		int num21 = 0;
		int num22 = 0;
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
		if (num17 == 0)
		{
		}
		int num26 = 0;
		int num27 = 0;
		int num28 = 0;
		int num29 = 0;
		int num30 = 0;
		int num31 = 0;
		int num32 = 0;
		int num33 = 0;
		Debug.Log(num33);
		int num34 = 0;
		int num35 = 0;
		int num50 = default;
		if (num33 != 0)
		{
			int num36 = 0;
			int num37 = 0;
			int num38 = 0;
			int num39 = 0;
			int num40 = 0;
			int num41 = 0;
			int num42 = 0;
			int num43 = 0;
			int num44 = 0;
			int num45 = 0;
			int num46 = 0;
			int num47 = 0;
			int num48 = 0;
			int num49 = 0;
			num50 = 0;
			Debug.Log(num50);
			int num51 = 0;
			int num52 = 0;
			int num53 = 0;
			num50++;
		}
		if (num50 == 0)
		{
		}
		int num54 = 0;
		int num55 = 0;
		int num56 = 0;
		int num57 = 0;
		int num58 = 0;
		int num59 = 0;
		int num60 = 0;
		int num61 = 0;
		int num62 = 0;
		int num63 = 0;
		Debug.Log(num63);
		string text = string.Concat(0, num63);
		Debug.Log(0);
		int num64 = 0;
		num64++;
		int num65 = 0;
		num65++;
	}

	[Token(Token = "0x6003642")]
	[Address(RVA = "0x85DBB7", Offset = "0x85DBB7", VA = "0x85DBB7")]
	private void CDFPHHPMCAN()
	{
	}

	[Token(Token = "0x6003643")]
	[Address(RVA = "0x85DBC3", Offset = "0x85DBC3", VA = "0x85DBC3")]
	private Color HJCCMGNBEFG(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		num2++;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		num5++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003644")]
	[Address(RVA = "0x85DDCC", Offset = "0x85DDCC", VA = "0x85DDCC")]
	private void NANDHOCEBBE()
	{
	}

	[Token(Token = "0x6003645")]
	[Address(RVA = "0x849E76", Offset = "0x849E76", VA = "0x849E76")]
	private void MFOMGOKJJGN(Material GGFILLBNILF, string DBELFMLGKPM, Texture IDJALJKKCDO)
	{
	}

	[Token(Token = "0x6003646")]
	[Address(RVA = "0x85DDD8", Offset = "0x85DDD8", VA = "0x85DDD8")]
	private void LMKADAIMHEK(Color32[] KPKEHNFOBMA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		num3++;
		int num4 = 0;
		uint num5 = default;
		if (num5 == 0)
		{
		}
		int num6 = 0;
		uint num7 = default;
		if (num7 == 0)
		{
		}
		int num8 = 0;
		uint num9 = num9 + 1;
		while (num9 != 90)
		{
		}
		int num10 = 0;
		if (num7 == 0)
		{
		}
		int num11 = 0;
		num10++;
		while (num10 != 2)
		{
		}
		if (num10 == 0)
		{
		}
		int num12 = 0;
		if (num10 == 0)
		{
		}
		int num13 = 0;
	}

	[Token(Token = "0x6003647")]
	[Address(RVA = "0x85E15C", Offset = "0x85E15C", VA = "0x85E15C")]
	public void NNPBBBLPGEA(bool CHDANEMJMNA)
	{
		int num = 0;
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		if ((object)transform == null)
		{
		}
		int num3 = 0;
		int num4 = 0;
		Vector3 zero = Vector3.zero;
		Transform transform2 = default;
		if ((object)transform2 != null)
		{
		}
	}

	[Token(Token = "0x6003648")]
	[Address(RVA = "0x85E2F5", Offset = "0x85E2F5", VA = "0x85E2F5")]
	private void LHDPOIDFLOL(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN, int AAAEJACABIA, int CHGICJAEDAK, out int AFDEDKOMBDP, out int LDPPEDJAAAI)
	{
		Color[] array = default;
		int length2 = default;
		int num8 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (array == null)
			{
			}
			int length = array.Length;
			length += length;
			int num5 = 0;
			num5++;
			if (array.Length <= num5)
			{
				int num6 = 0;
				if (array.Length <= num5)
				{
					int num7 = 0;
					length2 = array.Length;
				}
				if (length2 <= num5)
				{
					num8 = 0;
				}
				if (length2 <= num5)
				{
					num5++;
					int num9 = 0;
					num9++;
				}
				if (num8 < 16)
				{
					int num10 = 0;
					num10++;
				}
				num8 += -2;
				num8++;
				if (array == null)
				{
				}
				if (array.Length <= num8)
				{
					break;
				}
			}
		}
		int num11 = 0;
		int length3 = default;
		if (array.Length <= num8)
		{
			int num12 = 0;
			length3 = array.Length;
		}
		if (length3 <= num8)
		{
			int num13 = 0;
		}
		while (length3 <= num8)
		{
		}
	}

	[Token(Token = "0x6003649")]
	[Address(RVA = "0x85E666", Offset = "0x85E666", VA = "0x85E666")]
	private void JOINEPHMGKL()
	{
		int num = 0;
		bool isEditor = Application.isEditor;
		if (isEditor)
		{
			int num2 = 0;
			if (!isEditor)
			{
			}
			int num3 = 0;
		}
	}

	[Token(Token = "0x600364A")]
	[Address(RVA = "0x85E892", Offset = "0x85E892", VA = "0x85E892")]
	private void PJGAJPEBOCB()
	{
	}

	[Token(Token = "0x600364B")]
	[Address(RVA = "0x85E8A1", Offset = "0x85E8A1", VA = "0x85E8A1")]
	private void LICABHCGMID()
	{
	}

	[Token(Token = "0x600364C")]
	[Address(RVA = "0x84F8CD", Offset = "0x84F8CD", VA = "0x84F8CD")]
	private void MHIJCOELIKH(Material GGFILLBNILF, string DBELFMLGKPM, Texture IDJALJKKCDO)
	{
	}

	[Token(Token = "0x600364D")]
	[Address(RVA = "0x85C67B", Offset = "0x85C67B", VA = "0x85C67B")]
	private void IDPLDNHKMOA(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN, int AAAEJACABIA, int CHGICJAEDAK, out int AFDEDKOMBDP, out int LDPPEDJAAAI)
	{
		Color[] array = default;
		int num5;
		do
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (array == null)
			{
			}
			int length = array.Length;
			length += length;
			num5 = 0;
		}
		while (array.Length > num5);
		int num6 = 0;
		int length2 = default;
		if (array.Length <= num5)
		{
			int num7 = 0;
			length2 = array.Length;
		}
		if (length2 <= num5)
		{
			int num8 = 0;
		}
		if (length2 <= num5)
		{
			num5++;
		}
		int num9 = 0;
		if (array == null)
		{
		}
		int length3 = array.Length;
		if (length3 <= num5)
		{
			int num10 = 0;
		}
		Color color = array[1073741818];
		int length4 = default;
		if (length3 <= num5)
		{
			int num11 = 0;
			length4 = array.Length;
		}
		Color color2 = array[1073741819];
		if (length4 <= num5)
		{
			int num12 = 0;
		}
		if (length4 <= num5)
		{
			num9++;
		}
	}

	[Token(Token = "0x600364E")]
	[Address(RVA = "0x85E8B0", Offset = "0x85E8B0", VA = "0x85E8B0")]
	private void DFMAECNLOLI(Material GGFILLBNILF, string DBELFMLGKPM, float OAJKAKDGFIF)
	{
	}

	[Token(Token = "0x600364F")]
	[Address(RVA = "0x85E907", Offset = "0x85E907", VA = "0x85E907")]
	private void NFHIECLGIOG()
	{
	}

	[Token(Token = "0x6003650")]
	[Address(RVA = "0x85E916", Offset = "0x85E916", VA = "0x85E916")]
	public void IBFMMNIMLPP(Texture BEPLKDLKLOO, RenderTexture KAFFEOHKAPD, bool BIIMICGKGEP = false)
	{
		//IL_002f: Expected Obj, but got I4
		//IL_002f: Expected Obj, but got I4
		//IL_0197: Expected I4, but got I8
		//IL_01e9: Expected Obj, but got I4
		//IL_01e9: Expected Obj, but got I4
		//IL_01e9: Expected Obj, but got I4
		uint num5 = default;
		int b = default;
		uint num8 = default;
		int b2 = default;
		int b3 = default;
		uint num9 = default;
		RenderTexture temporary = default;
		uint num12 = default;
		FilterMode filterMode = default;
		RenderTexture renderTexture = default;
		int num19 = default;
		uint num25 = default;
		bool flag = default;
		uint num28 = default;
		ulong num30 = default;
		uint num31 = default;
		uint num35 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			num3++;
			int num4 = 0;
			num4++;
			if (num4 == 0)
			{
			}
			if (num4 == 0)
			{
			}
			num5 += num5;
			int num6 = 0;
			Graphics.Blit((Texture)0, (RenderTexture)num4);
			int num7 = Mathf.Max(0, b);
			if (num5 == 0)
			{
			}
			if ((int)num8 < 512)
			{
				num7 = Mathf.Max(0, b2);
			}
			num7 = Mathf.Max(0, b3);
			if (num9 != 568)
			{
			}
			if (num9 != 0)
			{
				if ((int)num9 <= 0)
				{
					continue;
				}
				if (num9 != 4294967245u && num9 != 60)
				{
					goto IL_0175;
				}
				int num10 = 0;
				temporary = RenderTexture.GetTemporary(num10, 0, 1342177280, (RenderTextureFormat)num10);
			}
			if ((long)temporary == -58 || (long)temporary == 1 || (long)temporary == 3 || (long)temporary != 38)
			{
			}
			int num11 = 0;
			RenderTexture temporary2 = RenderTexture.GetTemporary(num11, num11, num11, (RenderTextureFormat)num11);
			if (num12 == 32)
			{
			}
			if (num12 != 8)
			{
				if (num12 == 81)
				{
					goto IL_013f;
				}
				if ((object)temporary == null)
				{
				}
				int num13 = 0;
				temporary.filterMode = filterMode;
				Color green = Color.green;
				int num14 = 0;
				int num15 = 0;
				int filterMode2 = 0;
				if ((object)temporary == null)
				{
				}
				temporary.filterMode = (FilterMode)filterMode2;
			}
			int num16 = 0;
			RenderTexture temporary3 = RenderTexture.GetTemporary(num16, 0, num16, (RenderTextureFormat)num16);
			RenderTexture temporary4 = RenderTexture.GetTemporary(num16, 0, 1342177280, (RenderTextureFormat)num16);
			RenderTexture temporary5 = RenderTexture.GetTemporary(num16, 75497472, num16, (RenderTextureFormat)num16);
			goto IL_013f;
			IL_01f7:
			int num17 = 0;
			num17++;
			if ((long)renderTexture == -114 || (object)renderTexture == null)
			{
				int num18 = 0;
				RenderTexture temporary6 = RenderTexture.GetTemporary(num18, 0, 1342177280, (RenderTextureFormat)num18);
			}
			if (num19 == 0)
			{
			}
			if (num19 == 0)
			{
			}
			if (num19 == 0)
			{
			}
			int num20 = 0;
			int num21 = 0;
			if (200 != 0)
			{
			}
			if (num19 == 0)
			{
			}
			int num22 = 0;
			int num23 = 0;
			if (num19 == 0)
			{
			}
			int num24 = 0;
			RenderTexture temporary7 = RenderTexture.GetTemporary(num24, num24, num24, (RenderTextureFormat)num24);
			if (num25 == 3)
			{
				int num26 = 0;
				if (flag)
				{
					continue;
				}
			}
			int num27 = 0;
			if (num25 == num28)
			{
				/*Error: End of method reached without returning.*/;
			}
			continue;
			IL_0175:
			ulong num29 = num30;
			num30 += num29;
			num31 += num31;
			int num32 = 0;
			RenderTexture temporary8 = RenderTexture.GetTemporary(num32, (int)num31, (int)num30, (RenderTextureFormat)num32);
			int num33 = 0;
			int num34 = 0;
			if ((num35 == 32 && num34 == 0) || num34 != 0)
			{
				int num36 = 0;
			}
			int num37 = 0;
			if (num34 == 0)
			{
			}
			if (num34 != 0)
			{
			}
			if (num34 == 0)
			{
			}
			int num38 = 0;
			int num39 = 0;
			int num40 = 0;
			if (num34 == 0)
			{
			}
			int num41 = 0;
			if (num34 != 0)
			{
			}
			num19 = 0;
			Graphics.Blit((Texture)num19, (RenderTexture)num34, (Material)num19);
			RenderTexture temporary9 = RenderTexture.GetTemporary(num19, 0, num19, (RenderTextureFormat)num19);
			goto IL_01f7;
			IL_013f:
			int num42 = 0;
			num42++;
			int num43 = 0;
			int num44 = 0;
			RenderTexture temporary10 = RenderTexture.GetTemporary(num44, 1342177280, num44, (RenderTextureFormat)num44);
			if ((long)temporary10 != -21 && (long)temporary10 != 5)
			{
				goto IL_0175;
			}
			goto IL_01f7;
		}
	}

	[Token(Token = "0x6003651")]
	[Address(RVA = "0x85A73F", Offset = "0x85A73F", VA = "0x85A73F")]
	private RenderTexture PFFPPDPJPKK(RenderTexture NCPEDEEBIHD, bool HNCHIANEAOP, bool HFGJJANJJNN, int LDPFOGHAPMO)
	{
		//IL_0006: Expected Obj, but got I4
		RenderTexture.ReleaseTemporary((RenderTexture)0);
		uint height = height + height;
		int num = 0;
		int num2 = 0;
		RenderTextureFormat format = default;
		RenderTexture temporary = RenderTexture.GetTemporary(num2, (int)height, num2, format);
		int num3 = 0;
		bool flag = default;
		while (true)
		{
			if (flag)
			{
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	[Token(Token = "0x6003652")]
	[Address(RVA = "0x862328", Offset = "0x862328", VA = "0x862328")]
	private void HBBFJGOMPPC(RenderTexture CLOBNDKKALF)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003653")]
	[Address(RVA = "0x8628F6", Offset = "0x8628F6", VA = "0x8628F6")]
	private void MPDKHPGFGNL(Texture IDJALJKKCDO)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		if ((object)temporary == null)
		{
		}
		if ((object)temporary == null)
		{
		}
		int num3 = 0;
		num3++;
		int num4 = 0;
		int num5 = 0;
		num5++;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
	}

	[Token(Token = "0x6003654")]
	[Address(RVA = "0x84C288", Offset = "0x84C288", VA = "0x84C288")]
	private void DIMFBKMOIPN(Color32[] KPKEHNFOBMA)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		num3++;
		int num4 = 0;
		uint num6 = default;
		uint num5 = num6 + 1;
		uint num7 = default;
		if (num7 == 0)
		{
		}
		int num8 = 0;
		if (num3 == 0)
		{
		}
		int num9 = 0;
		if (num3 == 0)
		{
		}
		int num10 = 0;
		while (num5 != 92)
		{
		}
		if ((int)num5 > 0)
		{
		}
		num5++;
		if (num7 == 0)
		{
		}
		int num11 = 0;
		num5++;
		if (num7 == 0)
		{
		}
		int num12 = 0;
	}

	[Token(Token = "0x6003655")]
	[Address(RVA = "0x852C11", Offset = "0x852C11", VA = "0x852C11")]
	public void ProcessImage(Texture BEPLKDLKLOO, RenderTexture KAFFEOHKAPD, bool BIIMICGKGEP = false)
	{
		//IL_00e6: Invalid comparison between VT and I8
		ulong num7 = default;
		int num8 = default;
		uint num10 = default;
		uint num11 = default;
		int num12 = default;
		RenderTexture renderTexture = default;
		ulong num13 = default;
		RenderTexture renderTexture2 = default;
		uint num15 = default;
		uint num18 = default;
		RenderTexture renderTexture3 = default;
		int num19 = default;
		Color color = default;
		int num22 = default;
		int num26 = default;
		RenderTexture renderTexture4 = default;
		ulong num33 = default;
		uint num37 = default;
		bool flag2 = default;
		int num40 = default;
		int num41 = default;
		int num46 = default;
		ulong num47 = default;
		uint num48 = default;
		ulong num50 = default;
		RenderTexture renderTexture5 = default;
		RenderTexture renderTexture6 = default;
		bool flag3 = default;
		bool flag4 = default;
		ulong num64 = default;
		ulong num66 = default;
		RenderTexture renderTexture7 = default;
		int num75 = default;
		ulong num76 = default;
		uint num77 = default;
		ulong num78 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			num2++;
			int num3 = 0;
			num3 += num3;
			num3 += num3;
			int num4 = 0;
			RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0, RenderTextureFormat.ARGB32);
			int num5 = 0;
			num3 += num3;
			if (0 == 0)
			{
			}
			int num6 = 0;
			num7 += (ulong)num8;
			int num9 = 0;
			if (num10 == 16)
			{
			}
			num11 += num11;
			if (num11 != 0)
			{
				if ((int)num11 <= 0 || (num11 != 11 && num11 != 19))
				{
					goto IL_00e8;
				}
				num12 = 0;
			}
			if ((long)renderTexture == 1 || (long)renderTexture == 19 || (long)renderTexture == 2 || (long)renderTexture == 19)
			{
			}
			if (num13 != 268435456 && num12 != 0)
			{
				int num14 = 0;
				if ((object)renderTexture2 == null)
				{
				}
				bool flag = num15 == 16;
				flag = (byte)((flag ? 1u : 0u) + (flag ? 1u : 0u)) != 0;
				int num16 = 0;
			}
			int num17 = 0;
			if (num18 == 16)
			{
				if ((object)renderTexture3 == null)
				{
				}
				num19 = 0;
			}
			if (num19 != 3)
			{
				if (num19 != 19)
				{
					if ((object)renderTexture3 == null)
					{
					}
					int num20 = 0;
					Color green = Color.green;
					if (color != (Color)(object)240)
					{
						goto IL_00e8;
					}
					goto IL_00fc;
				}
				goto IL_011a;
			}
			goto IL_011d;
			IL_0196:
			int num21;
			if (num21 == 0)
			{
			}
			if (num21 == 0)
			{
			}
			if (num22 == 0)
			{
			}
			int num23 = 0;
			int num24 = 0;
			int num25 = 0;
			if (num21 == 0)
			{
			}
			num26 = 0;
			if (num21 != 0)
			{
			}
			int num27 = 0;
			if (num27 == 6 || num27 == 19)
			{
				goto IL_01c9;
			}
			goto IL_01cc;
			IL_01cc:
			int num28 = 0;
			num28++;
			if ((long)renderTexture4 == 7 || (long)renderTexture4 == 19)
			{
				int num29 = 0;
			}
			if (num26 == 0)
			{
			}
			if (num26 == 0)
			{
			}
			if (num26 == 0)
			{
			}
			int num30 = 0;
			int num31 = 0;
			if (200 != 0)
			{
			}
			if (num26 == 0)
			{
			}
			if (num26 == 0)
			{
			}
			ulong num32 = num33;
			int num34 = 0;
			int num35 = 0;
			if (num32 == 0)
			{
			}
			int num36 = 0;
			num36 += num36;
			num30 += num30;
			if (num37 == 1)
			{
				int num38 = 0;
				if (flag2)
				{
					goto IL_0247;
				}
			}
			if (num37 == 2)
			{
				int num39 = 0;
				goto IL_0247;
			}
			goto IL_0252;
			IL_02a9:
			num40 = 0;
			num40++;
			if (num40 != 0)
			{
			}
			num40 += num41;
			if (num41 == 0)
			{
			}
			int num42 = 0;
			int num43 = 0;
			int num44 = 0;
			if (num40 == 0)
			{
			}
			int num45 = 0;
			if (num40 < -1)
			{
				num46 = 0;
			}
			num43 += num40;
			num44++;
			while (num44 != 8)
			{
			}
			if (num40 == 0)
			{
				continue;
			}
			goto IL_02f6;
			IL_0281:
			if (num47 != 268435456 && num36 != 0)
			{
				num36 += num36;
				num48 += num48;
				int num49 = 0;
				num41 = 0;
				if (num49 != 0)
				{
				}
				goto IL_02a9;
			}
			goto IL_02f6;
			IL_00e8:
			num50 += num50;
			num50 += num50;
			int num51 = 0;
			int num52 = 0;
			goto IL_00fc;
			IL_0247:
			int num53 = 0;
			if ((object)renderTexture5 == null)
			{
			}
			int num54 = 0;
			goto IL_0252;
			IL_0193:
			num22 = 0;
			goto IL_0196;
			IL_01c9:
			int num55 = 0;
			goto IL_01cc;
			IL_02f6:
			if (num40 == 0)
			{
			}
			int num56 = 0;
			if (false || num40 == 0)
			{
			}
			if (num40 == 0)
			{
			}
			int num57 = 0;
			if (!XRSettings.enabled)
			{
				continue;
			}
			if (num40 == 0)
			{
			}
			switch (num40)
			{
			default:
			{
				if (num40 == 0)
				{
				}
				if (0 == 0)
				{
				}
				int num58 = 0;
				int num59 = 0;
				break;
			}
			case 12:
			case 19:
				break;
			}
			int num60 = 0;
			num46 += num46;
			num40 += num40;
			int num61 = 0;
			if ((long)renderTexture6 != 13 && (long)renderTexture6 != 19)
			{
				break;
			}
			continue;
			IL_0252:
			if (flag3)
			{
			}
			while (flag3)
			{
			}
			if (flag3 || flag3)
			{
				int num62 = 0;
				if (!flag4 && !flag4)
				{
					goto IL_0281;
				}
				int num63 = 0;
			}
			if ((long)num64 <= 26L)
			{
				int num65 = 0;
				goto IL_0281;
			}
			goto IL_02a9;
			IL_00fc:
			if (num66 == 5)
			{
				int num67 = 0;
			}
			int num68 = 0;
			int num69 = 0;
			int num70 = 0;
			if (num70 == 4 || num70 == 19)
			{
				goto IL_011a;
			}
			goto IL_011d;
			IL_011d:
			int num71 = 0;
			int num72 = 0;
			num72++;
			int num73 = 0;
			num21 = 0;
			int num74 = 0;
			if ((long)renderTexture7 != 5)
			{
				if ((long)renderTexture7 != 19)
				{
					if (num75 != 0)
					{
					}
					if (num75 != 0)
					{
					}
					if (num21 == 0)
					{
						continue;
					}
					if (num21 != 15)
					{
					}
					if (num76 != 0)
					{
						if (num77 != 16)
						{
							goto IL_0186;
						}
						if (num21 == 0)
						{
						}
						if (num78 != 0)
						{
							goto IL_018b;
						}
						int num79 = 0;
						if (num21 != 0)
						{
							goto IL_0196;
						}
					}
					if (num21 != 0)
					{
					}
					goto IL_0186;
				}
				goto IL_01c9;
			}
			goto IL_01cc;
			IL_0186:
			if (num21 != 0)
			{
				goto IL_018b;
			}
			goto IL_0193;
			IL_018b:
			int num80 = 0;
			if (num21 != 0)
			{
			}
			goto IL_0193;
			IL_011a:
			num75 = 0;
			goto IL_011d;
		}
		int num81 = 0;
		Vector2 up = Vector2.up;
		int num82 = 0;
		if (num40 == 0)
		{
		}
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num83 = 0;
		Vector3 left = Vector3.left;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003656")]
	[Address(RVA = "0x8501AC", Offset = "0x8501AC", VA = "0x8501AC")]
	private void OIMNLKKJDJE(Color32[] KPKEHNFOBMA, int NDPHKGMGCLB, int EHJNFCLIALA, int EJMLAIFBFIO, int MNIKLLJMLAD, int KNGGIMOLFIK)
	{
		//IL_0063: Expected Obj, but got I4
		//IL_00a6: Expected Obj, but got I4
		//IL_00f2: Expected Obj, but got I4
		//IL_012f: Expected Obj, but got I4
		//IL_015a: Expected Obj, but got I4
		//IL_015a: Expected Obj, but got I4
		//IL_0162: Expected Obj, but got I4
		int num = 0;
		num++;
		int num2 = 0;
		int num3 = 0;
		uint num4 = default;
		if (num4 != 0)
		{
			num4 += (uint)num2;
			if (num == 0)
			{
			}
			int num5 = 0;
			if (num == 0)
			{
			}
			int num6 = 0;
			if (num == 0)
			{
			}
			int num7 = 0;
			if (num == 0)
			{
			}
			int num8 = 0;
			if (num == 0)
			{
			}
			int num9 = 0;
		}
		num2++;
		if (KPKEHNFOBMA == null)
		{
		}
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		int num19 = 0;
		Debug.Log(num19);
		if (num19 == 0)
		{
		}
		if (num19 != 0 && num19 == 0)
		{
			int num20 = 0;
		}
		int num21 = 0;
		int num22 = 0;
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
		int num28 = 0;
		int num29 = 0;
		int num30 = 0;
		int num31 = 0;
		int num32 = 0;
		int num33 = 0;
		int num34 = 0;
		Debug.Log(num34);
		string text = default;
		if (text == null)
		{
		}
		if (text.start_char <= num34)
		{
			int num35 = 0;
		}
		if (num34 == 0)
		{
		}
		int num36 = 0;
		int num37 = 0;
		int num38 = 0;
		int num39 = 0;
		int num40 = 0;
		int num41 = 0;
		int num42 = 0;
		int num43 = 0;
		int num44 = 0;
		int num45 = 0;
		int num46 = 0;
		int num47 = 0;
		int num48 = 0;
		int num49 = 0;
		int num50 = 0;
		Debug.Log(num50);
		string text2 = default;
		if (text2 == null)
		{
		}
		if (text2.start_char <= num50)
		{
			int num51 = 0;
		}
		if (num50 == 0)
		{
		}
		int num52 = 0;
		int num53 = 0;
		int num54 = 0;
		int num55 = 0;
		int num56 = 0;
		int num57 = 0;
		int num58 = 0;
		int num59 = 0;
		int num60 = 0;
		int num61 = 0;
		Debug.Log(num61);
		string text3 = default;
		if (text3 == null)
		{
		}
		if (text3.start_char <= num34)
		{
			int num62 = 0;
		}
		if (text3 == null)
		{
		}
		int num63 = 0;
		if (text3 == null)
		{
		}
		int num64 = 0;
		string text4 = string.Concat(0, num61);
		Debug.Log(0);
	}

	[Token(Token = "0x6003657")]
	[Address(RVA = "0x862B12", Offset = "0x862B12", VA = "0x862B12")]
	private void BCENJDAEEPF(Texture IDJALJKKCDO)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0);
		if ((object)temporary == null)
		{
		}
		if ((object)temporary == null)
		{
		}
		int num3 = 0;
		num3++;
		int num4 = 0;
	}

	[Token(Token = "0x6003658")]
	[Address(RVA = "0x862D29", Offset = "0x862D29", VA = "0x862D29")]
	private void GFCLLFEOIPG(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6003659")]
	[Address(RVA = "0x862E09", Offset = "0x862E09", VA = "0x862E09")]
	private void OHCHAOGCCED(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x600365A")]
	[Address(RVA = "0x85C30C", Offset = "0x85C30C", VA = "0x85C30C")]
	private unsafe void PFNFCLPKEFH(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN, int AAAEJACABIA, int CHGICJAEDAK, out int AFDEDKOMBDP, out int LDPPEDJAAAI)
	{
		Color[] array = default;
		int num5 = default;
		int num11 = default;
		int length;
		do
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (array == null)
			{
			}
			length = array.Length;
			if (length < 5)
			{
				num5 = 0;
				num5++;
			}
			num5 = (((int*)num4)->m_value = num5 + 1);
			if (array.Length != 0)
			{
			}
			int num6 = 0;
			int num7 = 0;
			Color color = array[0];
			if (array.Length != num7)
			{
				while (array.Length <= num7)
				{
				}
			}
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			Color color2 = array[1];
			if (array.Length == num10)
			{
				num11 = 0;
			}
			length = (((int*)num11)->m_value = length + 1);
			if (array == null)
			{
			}
		}
		while (array.Length > length);
		int num12 = 0;
		int length2 = default;
		if (array.Length <= length)
		{
			int num13 = 0;
			length2 = array.Length;
		}
		if (length2 <= length)
		{
			int num14 = 0;
		}
		while (length2 <= length)
		{
		}
	}

	[Token(Token = "0x600365B")]
	[Address(RVA = "0x862EE9", Offset = "0x862EE9", VA = "0x862EE9")]
	private void EKAGOAECKNN(Material GGFILLBNILF, string DBELFMLGKPM, Texture IDJALJKKCDO)
	{
	}

	[Token(Token = "0x600365C")]
	[Address(RVA = "0x862F2E", Offset = "0x862F2E", VA = "0x862F2E")]
	private void AOBHGKGDFLO()
	{
	}

	[Token(Token = "0x600365D")]
	[Address(RVA = "0x85C9DC", Offset = "0x85C9DC", VA = "0x85C9DC")]
	private uint JAJJAJHCLGD(int NNICBBBKIOP, int JDHJHGHMMAN)
	{
		return 141u;
	}

	[Token(Token = "0x600365E")]
	[Address(RVA = "0x862F3A", Offset = "0x862F3A", VA = "0x862F3A")]
	private Color MNECHFJFIAJ(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		num2++;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600365F")]
	[Address(RVA = "0x8528C2", Offset = "0x8528C2", VA = "0x8528C2")]
	private Color NJHMNNFJKEC(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		num2++;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003660")]
	[Address(RVA = "0x85A673", Offset = "0x85A673", VA = "0x85A673")]
	private void EJJPPDHONOA(Material GGFILLBNILF, string DBELFMLGKPM, float OAJKAKDGFIF)
	{
	}

	[Token(Token = "0x6003661")]
	[Address(RVA = "0x86313A", Offset = "0x86313A", VA = "0x86313A")]
	private void OPNBGBHMDMH(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6003662")]
	[Address(RVA = "0x85CDCB", Offset = "0x85CDCB", VA = "0x85CDCB")]
	private uint HKFKKLEMCHO(int NNICBBBKIOP, int JDHJHGHMMAN)
	{
		return 58u;
	}

	[Token(Token = "0x6003663")]
	[Address(RVA = "0x85ADA6", Offset = "0x85ADA6", VA = "0x85ADA6")]
	private void NPINBHDFHII(Material GGFILLBNILF, string DBELFMLGKPM, float OAJKAKDGFIF)
	{
	}

	[Token(Token = "0x6003664")]
	[Address(RVA = "0x8619D8", Offset = "0x8619D8", VA = "0x8619D8")]
	private void GAPBAANNJNB(RenderTexture MKGCKNBLFMJ, RenderTexture AFCEPKLMGPD)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected I4, but got Unknown
		//IL_00ec: Expected VT, but got I4
		//IL_00f7: Expected VT, but got I4
		int num = 0;
		int num2 = 0;
		RenderTexture active = RenderTexture.active;
		if (Time.frameCount == 1)
		{
			int num3 = 0;
			bool flag = default;
			if (flag)
			{
				goto IL_006e;
			}
			if (num2 == 0)
			{
			}
			if (num2 != 0)
			{
			}
		}
		int num4 = 0;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0, RenderTextureFormat.ARGB32);
		int num5 = 0;
		int num6 = 0;
		if (num4 == 0)
		{
		}
		int num7 = 0;
		RenderTextureFormat format = AFCEPKLMGPD.format;
		int num8 = 0;
		RenderTexture.ReleaseTemporary(MKGCKNBLFMJ);
		int num9 = 0;
		RenderTexture renderTexture = default;
		if ((object)renderTexture == null)
		{
		}
		if ((object)renderTexture == null)
		{
		}
		int num10 = 0;
		bool flag2 = default;
		if (!flag2)
		{
			if ((object)renderTexture == null)
			{
			}
			if ((object)renderTexture != null)
			{
			}
			goto IL_006e;
		}
		goto IL_00bc;
		IL_006e:
		int num11 = 0;
		Object.Destroy(this);
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		Color32[] array = default;
		if (array == null)
		{
		}
		int length = array.Length;
		int length2 = array.Length;
		int num15 = 0;
		num15++;
		if (length2 <= 1)
		{
			int num16 = 0;
		}
		if (length2 > 1)
		{
		}
		int num17 = 0;
		num17 += renderTexture;
		while (num14 != 1)
		{
		}
		goto IL_00bc;
		IL_00bc:
		int num18 = 0;
		int num19 = 0;
		int num20 = 0;
		int num21 = 0;
		num21++;
		if (1 == 0)
		{
		}
		if (1 == 0)
		{
		}
		int num22 = 0;
		Color32[] array2 = default;
		if (array2 == null)
		{
			int num23 = 0;
		}
		array2[47] = (Color32)num17;
		array2[48] = (Color32)num17;
		int num24 = 0;
	}

	[Token(Token = "0x6003665")]
	[Address(RVA = "0x852ABC", Offset = "0x852ABC", VA = "0x852ABC")]
	private void AFFKBLLBPKJ(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6003666")]
	[Address(RVA = "0x86321A", Offset = "0x86321A", VA = "0x86321A")]
	private void IMPDPOMKCGB()
	{
	}

	[Token(Token = "0x6003667")]
	[Address(RVA = "0x863229", Offset = "0x863229", VA = "0x863229")]
	public void DNBIGJCKGHK(Texture BEPLKDLKLOO, RenderTexture KAFFEOHKAPD, bool BIIMICGKGEP = false)
	{
		int num = 0;
		int num2 = 0;
		num2++;
		int num3 = 0;
		num3 += num3;
		int num4 = 0;
		int num5 = 0;
		num5++;
		RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0, RenderTextureFormat.ARGB32);
		int num6 = 0;
		num5 += num5;
		if (0 == 0)
		{
		}
		uint num7 = default;
		if ((int)num7 < 32)
		{
			int num8 = 0;
			int num10 = default;
			int num9 = num10;
		}
		int num11 = 0;
		uint num12 = default;
		if (num12 != 8)
		{
		}
		int num14 = default;
		if (num12 != 0)
		{
			if ((int)num12 <= 0 || num12 != 4294967291u)
			{
				goto IL_0105;
			}
			int num13 = 0;
			num14 = 0;
			num14++;
		}
		RenderTexture renderTexture = default;
		if ((long)renderTexture == -121 || (object)renderTexture == null || (long)renderTexture == 3 || (long)renderTexture == 94)
		{
		}
		if (num14 != 0)
		{
			int num15 = 0;
			int num16 = 0;
			num16++;
			RenderTexture renderTexture2 = default;
			if ((object)renderTexture2 == null)
			{
			}
			int num17 = 0;
		}
		int num18 = 0;
		int num19 = 0;
		num19++;
		RenderTexture renderTexture3 = default;
		if ((long)renderTexture3 != -18 && (long)renderTexture3 != 1)
		{
			if (num19 == 0)
			{
			}
			int num20 = 0;
			Color green = Color.green;
			int num21 = 0;
			int num22 = 0;
			int num23 = 0;
			if (num23 == 5 || num23 == 66)
			{
				int num24 = 0;
			}
		}
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
		int num28 = 0;
		RenderTexture renderTexture4 = default;
		if ((long)renderTexture4 != -36 && (long)renderTexture4 != 5)
		{
			goto IL_0105;
		}
		goto IL_019d;
		IL_0105:
		uint num29 = num29 + num29;
		int num30 = 0;
		int num31 = 0;
		num31++;
		int num32 = 0;
		if (num29 == 568 || num29 != 46 || num29 != 46)
		{
		}
		ulong num33 = default;
		ulong num34 = default;
		if (num33 != 0)
		{
			if (num34 == 0)
			{
				goto IL_014e;
			}
			int num35 = 0;
			int num36 = 0;
		}
		if (num34 != 0)
		{
		}
		goto IL_014e;
		IL_019d:
		RenderTexture renderTexture5 = default;
		if ((long)renderTexture5 == -5 || (long)renderTexture5 == 8)
		{
			int num37 = 0;
			int num38 = 0;
			num38++;
		}
		if (num34 == 0)
		{
		}
		if (num34 == 0)
		{
		}
		if (num34 == 0)
		{
		}
		int num39 = 0;
		if (false)
		{
		}
		if (num34 == 0)
		{
		}
		int num40 = 0;
		int num41 = 0;
		/*Error: End of method reached without returning.*/;
		IL_014e:
		int num42 = 0;
		int num43 = 0;
		int num44 = 0;
		int num45 = 0;
		int num46 = 0;
		if (num34 == 0)
		{
		}
		if (num34 != 0)
		{
		}
		int num47 = 0;
		int num48 = 0;
		if (num34 == 0)
		{
		}
		int num49 = 0;
		if (num34 != 0)
		{
			int num50 = 0;
		}
		int num51 = 0;
		int num52 = 0;
		int num53 = 0;
		int num54 = 0;
		int num55 = 0;
		int num56 = 0;
		num56++;
		goto IL_019d;
	}

	[Token(Token = "0x6003668")]
	[Address(RVA = "0x866454", Offset = "0x866454", VA = "0x866454")]
	private void KKBJPHLJPNO()
	{
	}

	[Token(Token = "0x6003669")]
	[Address(RVA = "0x85A8E3", Offset = "0x85A8E3", VA = "0x85A8E3")]
	private void JOANJHIIDIC(Material GGFILLBNILF, string DBELFMLGKPM, Vector4 MJDKKKJBKMM)
	{
	}

	[Token(Token = "0x600366A")]
	[Address(RVA = "0x85A99D", Offset = "0x85A99D", VA = "0x85A99D")]
	private void JELMLCFAJJI(RenderTexture MKGCKNBLFMJ, RenderTexture AFCEPKLMGPD)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected VT, but got Unknown
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int frameCount = Time.frameCount;
		int num2 = 0;
		bool flag = default;
		if (!flag)
		{
			if (num == 0)
			{
			}
			if (num != 0)
			{
			}
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		Color32[] array = default;
		if (array == null)
		{
		}
		int length = array.Length;
		int num7 = 0;
		int length2 = array.Length;
		if (length < 2)
		{
		}
		int num8 = 0;
		num8++;
		int num9 = 0;
		num9++;
		Color32 color = array[1];
		int num10 = 0;
		Color32 color2 = array[1];
		if (array.Length > 1)
		{
		}
		int num11 = 0;
		Color32 color3 = array[1];
		length2 = num11;
		color3 = (Color32)(color3 + num11);
		if (array.Length == 0)
		{
			int num12 = 0;
		}
		int num13 = 0;
	}

	[Token(Token = "0x600366B")]
	[Address(RVA = "0x85ADFD", Offset = "0x85ADFD", VA = "0x85ADFD")]
	private Vector3 MMICNDIBNMP()
	{
		int num = 0;
		int width = Screen.width;
		int height = Screen.height;
		int num2 = 0;
		int height2 = Screen.height;
		int num3 = 0;
		int width2 = Screen.width;
		int num4 = 0;
		int height3 = Screen.height;
		int height4 = Screen.height;
		int num5 = 0;
		int height5 = Screen.height;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600366C")]
	[Address(RVA = "0x8661D9", Offset = "0x8661D9", VA = "0x8661D9")]
	private void CDKLDODNKFA(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x600366D")]
	[Address(RVA = "0x866460", Offset = "0x866460", VA = "0x866460")]
	private Color BDILPODGNKH(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		num2++;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600366E")]
	[Address(RVA = "0x866668", Offset = "0x866668", VA = "0x866668")]
	private void EADEPMGCABJ()
	{
		int num = 0;
		if (!Application.isEditor)
		{
		}
	}

	[Token(Token = "0x600366F")]
	[Address(RVA = "0x866881", Offset = "0x866881", VA = "0x866881")]
	private void BJGCAICFJMG()
	{
	}

	[Token(Token = "0x6003670")]
	[Address(RVA = "0x86688D", Offset = "0x86688D", VA = "0x86688D")]
	private void KLPJFAFBDJB()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6003671")]
	[Address(RVA = "0x86690F", Offset = "0x86690F", VA = "0x86690F")]
	private void MOHFHCFLGAP(RenderTexture CLOBNDKKALF)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		//IL_0098: Expected Obj, but got I4
		//IL_0042: Expected Obj, but got I4
		//IL_0042: Expected Obj, but got I4
		//IL_0049: Expected Obj, but got I4
		//IL_00a2: Expected Obj, but got I4
		//IL_007f: Expected Obj, but got I4
		int num = 0;
		ulong num2 = default;
		if (num2 == 0)
		{
		}
		RenderTexture temporary = RenderTexture.GetTemporary(num, 0, 0, RenderTextureFormat.ARGB32);
		bool flag = default;
		if (flag)
		{
			RenderTexture.ReleaseTemporary((RenderTexture)num);
		}
		if (!((Object)0 == temporary))
		{
			if ((object)temporary == null)
			{
			}
			if ((object)temporary == null)
			{
			}
			int num3 = 0;
			if ((object)temporary == null)
			{
			}
			int num4 = 0;
			Graphics.Blit((Texture)num4, (RenderTexture)num3);
			RenderTexture.ReleaseTemporary((RenderTexture)num4);
			bool flag3 = default;
			bool flag2 = (flag3 ? 1 : 0) > (false ? 1 : 0);
			flag2 = (byte)((flag2 ? 1u : 0u) + (flag3 ? 1u : 0u)) != 0;
			if (!flag3)
			{
				RenderTexture.ReleaseTemporary((RenderTexture)0);
				/*Error: End of method reached without returning.*/;
			}
			if (!flag2)
			{
			}
			RenderTextureFormat format = default;
			RenderTexture temporary2 = RenderTexture.GetTemporary(0, flag2 ? 1 : 0, 1342177280, format);
			int num5 = 0;
			int num6 = 0;
			RenderTexture.ReleaseTemporary((RenderTexture)num5);
			bool flag4 = (flag2 ? 1 : 0) > (false ? 1 : 0);
			flag2 = (byte)((flag2 ? 1u : 0u) + (flag4 ? 1u : 0u)) != 0;
			while (flag2)
			{
			}
		}
		Object.Destroy((Object)0);
		int num7 = 0;
	}

	[Token(Token = "0x6003672")]
	[Address(RVA = "0x866E89", Offset = "0x866E89", VA = "0x866E89")]
	public void EJINMKCBHMI(float CEFLMGNDPIJ)
	{
	}

	[Token(Token = "0x6003673")]
	[Address(RVA = "0x866EDC", Offset = "0x866EDC", VA = "0x866EDC")]
	public void IIIHAHABIAJ(Texture BEPLKDLKLOO, RenderTexture KAFFEOHKAPD, bool BIIMICGKGEP = false)
	{
		//IL_0159: Invalid comparison between VT and I4
		int num10 = default;
		int num8 = default;
		RenderTexture renderTexture = default;
		RenderTexture renderTexture2 = default;
		uint num15 = default;
		RenderTexture renderTexture3 = default;
		do
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			num3++;
			int num4 = 0;
			num4++;
			int num5 = 0;
			RenderTexture temporary = RenderTexture.GetTemporary(0, 0, 0, RenderTextureFormat.ARGB32);
			int num6 = 0;
			int num7 = 0;
			if (num8 == 0)
			{
			}
			int num9 = 0;
			num8 = num10;
			num8++;
			num8 = num10;
			int num11 = 0;
			if (num2 != 0)
			{
				if (num2 != 13 && num2 != 67)
				{
					break;
				}
				int num12 = 0;
			}
			if ((object)renderTexture == null || (long)renderTexture == 24 || (long)renderTexture == 7 || (long)renderTexture != 46)
			{
			}
			int num13 = 0;
			if ((object)renderTexture2 == null)
			{
			}
			int num14 = 0;
			if (num14 != 8 && num14 != 63)
			{
				if (num15 == 0)
				{
				}
				int num16 = 0;
				Color green = Color.green;
				int num17 = 0;
				bool flag = (long)"{il2cpp field on {'constant62' (constant value of type Cpp2IL.Core.Analysis.Il2CppClassIdentifier)}, offset 0xC}" == 4294960128L;
				if ((object)renderTexture2 == null)
				{
				}
				int num18 = 0;
				if ((object)renderTexture2 == null)
				{
				}
				int num19 = 0;
				if ((object)renderTexture2 == null)
				{
				}
				if (num19 == 6 || num19 == 109)
				{
					int num20 = 0;
					int num21 = 0;
					num21++;
				}
			}
			int num22 = 0;
			num22++;
			int num23 = 0;
			int num24 = 0;
		}
		while ((long)renderTexture3 == -119 || (long)renderTexture3 == 4);
		uint num25 = num25 + num25;
		int num26 = 0;
		int num27 = 0;
		RenderTexture renderTexture4 = default;
		if ((object)renderTexture4 == null)
		{
		}
		int num28 = 0;
		if (0 == 0)
		{
		}
		int num29 = 0;
		int num30 = 0;
		int num31 = 0;
		RenderTexture renderTexture5 = default;
		if ((long)renderTexture5 != -83 && (long)renderTexture5 != -65)
		{
			int num32 = 0;
			Vector2 up = Vector2.up;
			if (num30 == 0)
			{
			}
			Transform transform = default;
			if ((object)transform == null)
			{
			}
			int num33 = 0;
			Vector3 left = Vector3.left;
			Vector3 left2 = Vector3.left;
			int num34 = 0;
			if (up == (Vector2)(object)0)
			{
			}
			int num35 = 0;
		}
		int num36 = 0;
		int num37 = 0;
		int num38 = 0;
		uint num39 = num39 + num39;
		int num40 = 0;
		num40++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003674")]
	[Address(RVA = "0x8699E9", Offset = "0x8699E9", VA = "0x8699E9")]
	private Color NODDJEFKOBH(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		num4++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003675")]
	[Address(RVA = "0x869909", Offset = "0x869909", VA = "0x869909")]
	private void FAJOINOCPIA(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6003676")]
	[Address(RVA = "0x869BF4", Offset = "0x869BF4", VA = "0x869BF4")]
	private void PFCPGMMAPHD(RenderTexture BLJNLKJPEFB)
	{
		int num = 0;
		if (!XRSettings.enabled)
		{
			int num2 = 0;
			int num3 = 0;
		}
	}

	[Token(Token = "0x6003677")]
	[Address(RVA = "0x852B9C", Offset = "0x852B9C", VA = "0x852B9C")]
	private void CINPJKFJIKG(Material GGFILLBNILF, string DBELFMLGKPM, Vector4 MJDKKKJBKMM)
	{
	}

	[Token(Token = "0x6003678")]
	[Address(RVA = "0x8662B9", Offset = "0x8662B9", VA = "0x8662B9")]
	private Vector3 KGKJGLHHBBP()
	{
		int num = 0;
		int width = Screen.width;
		int height = Screen.height;
		int num2 = 0;
		int height2 = Screen.height;
		int num3 = 0;
		int width2 = Screen.width;
		int num4 = 0;
		int height3 = Screen.height;
		int height4 = Screen.height;
		int num5 = 0;
		int height5 = Screen.height;
		int num6 = 0;
		int num7 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6003679")]
	[Address(RVA = "0x869CD4", Offset = "0x869CD4", VA = "0x869CD4")]
	private Color IPCKAKMLOEF(RenderTexture DNNBGDGKMGN, int CAHFJAMOOKA, int DBDBIAFJHJN)
	{
		int num = 0;
		RenderTexture active = RenderTexture.active;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		num4++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600367A")]
	[Address(RVA = "0x869ED6", Offset = "0x869ED6", VA = "0x869ED6")]
	private void IDDEPMNGNEG()
	{
	}

	[Token(Token = "0x600367B")]
	[Address(RVA = "0x869EE2", Offset = "0x869EE2", VA = "0x869EE2")]
	private void OFKPGPPNLKE(RenderTexture EMMPIIEKPBI, RenderTexture KAFFEOHKAPD)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
