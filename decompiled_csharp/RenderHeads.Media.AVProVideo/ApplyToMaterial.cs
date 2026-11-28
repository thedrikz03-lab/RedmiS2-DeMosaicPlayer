using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000014")]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class ApplyToMaterial : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400005D")]
	public Vector2 _offset;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400005E")]
	public Vector2 _scale;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400005F")]
	public Material _material;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000060")]
	public string _texturePropertyName;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000061")]
	public MediaPlayer _media;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000062")]
	public Texture2D _defaultTexture;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000063")]
	private Texture _originalTexture;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000064")]
	private Vector2 _originalScale;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000065")]
	private Vector2 _originalOffset;

	[Token(Token = "0x4000066")]
	private static int _propStereo;

	[Token(Token = "0x4000067")]
	private static int _propAlphaPack;

	[Token(Token = "0x4000068")]
	private static int _propApplyGamma;

	[Token(Token = "0x4000069")]
	private const string PropChromaTexName = "_ChromaTex";

	[Token(Token = "0x400006A")]
	private static int _propChromaTex;

	[Token(Token = "0x400006B")]
	private const string PropUseYpCbCrName = "_UseYpCbCr";

	[Token(Token = "0x400006C")]
	private static int _propUseYpCbCr;

	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x8F02F5", Offset = "0x8F02F5", VA = "0x8F02F5")]
	public ApplyToMaterial()
	{
		int num = 0;
		Vector2 zero = Vector2.zero;
		Vector2 one = Vector2.one;
		Vector2 one2 = Vector2.one;
		Vector2 zero2 = Vector2.zero;
	}

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x8F03DB", Offset = "0x8F03DB", VA = "0x8F03DB")]
	private void Awake()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_000f: Expected Obj, but got I4
		//IL_0016: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		int num = 0;
		int num2 = Shader.PropertyToID((string)num);
		int num3 = Shader.PropertyToID((string)num);
		int num4 = Shader.PropertyToID((string)num);
		int num5 = Shader.PropertyToID((string)0);
		int num6 = Shader.PropertyToID((string)0);
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x8F04D4", Offset = "0x8F04D4", VA = "0x8F04D4")]
	private void LateUpdate()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
			int num2 = 0;
			if (num2 + 1 == 0)
			{
			}
			int num3 = 0;
			num3++;
			int num4 = 0;
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num4 == 0)
			{
			}
			int num5 = 0;
			if (num4 == 0)
			{
			}
			if (num4 == 0)
			{
			}
			int num6 = 0;
			num6++;
			int num7 = 0;
			bool flag2 = default;
			if (flag2)
			{
				if (num6 == 0)
				{
				}
				int num8 = 0;
				num8++;
			}
			ulong num9 = num9 + 1;
			if (num9 != 1)
			{
				return;
			}
		}
		bool flag3 = default;
		if (flag3)
		{
		}
		int num10 = 0;
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x8F09E6", Offset = "0x8F09E6", VA = "0x8F09E6")]
	private void ApplyMapping(Texture texture, bool requiresYFlip, int plane = 0)
	{
		//IL_00bf: Invalid comparison between VT and I4
		//IL_0075: Invalid comparison between VT and I4
		//IL_00df: Invalid comparison between VT and I4
		//IL_00c9: Invalid comparison between VT and I4
		//IL_0085: Invalid comparison between VT and I4
		//IL_00ce: Invalid comparison between VT and I4
		//IL_0094: Invalid comparison between VT and I4
		//IL_0061: Invalid comparison between VT and I4
		//IL_00f2: Invalid comparison between VT and I4
		//IL_0099: Invalid comparison between VT and I4
		//IL_0070: Invalid comparison between VT and I4
		//IL_009e: Invalid comparison between VT and I4
		//IL_00fc: Invalid comparison between VT and I4
		//IL_00a3: Invalid comparison between VT and I4
		//IL_0101: Invalid comparison between VT and I4
		//IL_00a8: Invalid comparison between VT and I4
		//IL_0106: Invalid comparison between VT and I4
		//IL_00ad: Invalid comparison between VT and I4
		//IL_00b2: Invalid comparison between VT and I4
		bool flag = default;
		bool flag2 = default;
		bool flag3 = default;
		int num5 = default;
		Vector2 up = default;
		bool flag4 = default;
		Vector2 up2 = default;
		bool flag5 = default;
		bool flag6 = default;
		bool flag7 = default;
		bool flag8 = default;
		bool flag9 = default;
		bool flag10 = default;
		bool flag11 = default;
		while (true)
		{
			int num = 0;
			if (!flag)
			{
				break;
			}
			if (flag)
			{
				goto IL_0032;
			}
			if (!flag)
			{
				int num2 = 0;
				if (!flag2)
				{
					goto IL_0072;
				}
				int num3 = 0;
				if (flag3)
				{
					int num4 = 0;
					num5 = 0;
					up = Vector2.up;
					goto IL_0032;
				}
			}
			goto IL_00b4;
			IL_00b4:
			int num6 = 0;
			if (!flag4)
			{
				break;
			}
			if (up2 == (Vector2)(object)0)
			{
			}
			if (flag5 && up2 == (Vector2)(object)0 && up2 == (Vector2)(object)0)
			{
				continue;
			}
			float y = up2.y;
			if (up2 == (Vector2)(object)0)
			{
			}
			if (!flag6 || y == 0f)
			{
			}
			if (up2 == (Vector2)(object)0)
			{
			}
			if (flag7)
			{
				if (up2 == (Vector2)(object)0)
				{
				}
				if (up2 == (Vector2)(object)0)
				{
				}
				if (up2 == (Vector2)(object)0)
				{
				}
				if (flag7)
				{
					int num7 = 0;
					num7++;
				}
			}
			break;
			IL_0072:
			if (up == (Vector2)(object)0)
			{
			}
			int num8 = 0;
			if (flag8)
			{
				int num9 = 0;
				if (up == (Vector2)(object)0)
				{
				}
				int num10 = 0;
				up2 = Vector2.up;
				if (up == (Vector2)(object)0)
				{
				}
				if (up == (Vector2)(object)0)
				{
				}
				if (up == (Vector2)(object)0)
				{
				}
				if (up2 == (Vector2)(object)0)
				{
				}
				if (up2 == (Vector2)(object)0)
				{
				}
				if (up == (Vector2)(object)0)
				{
				}
				if (up != (Vector2)(object)0)
				{
				}
			}
			goto IL_00b4;
			IL_0032:
			if (num5 == 0)
			{
			}
			if (!flag9 || num5 == 0)
			{
			}
			if (num5 == 0)
			{
			}
			if (flag10)
			{
				if (num5 == 0)
				{
				}
				int num11 = 0;
				if (flag11)
				{
					int num12 = 0;
					if (up == (Vector2)(object)0)
					{
					}
					int num13 = 0;
					Vector2 up3 = Vector2.up;
					if (up != (Vector2)(object)0)
					{
					}
					goto IL_0072;
				}
			}
			goto IL_00b4;
		}
	}

	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x8F1989", Offset = "0x8F1989", VA = "0x8F1989")]
	private void Start()
	{
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x8F1B80", Offset = "0x8F1B80", VA = "0x8F1B80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x8F1BAB", Offset = "0x8F1BAB", VA = "0x8F1BAB")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x8F19B4", Offset = "0x8F19B4", VA = "0x8F19B4")]
	private void SaveProperties()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (flag && !string.IsNullOrEmpty((string)0))
		{
		}
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x8F1BCC", Offset = "0x8F1BCC", VA = "0x8F1BCC")]
	private void RestoreProperties()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
			int num2 = 0;
			bool flag2 = default;
			if (!flag2)
			{
			}
		}
	}
}
