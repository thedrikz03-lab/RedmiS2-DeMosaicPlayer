using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200001B")]
[ExecuteInEditMode]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class DisplayIMGUI : MonoBehaviour
{
	[Token(Token = "0x400009A")]
	private const string PropChromaTexName = "_ChromaTex";

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400009B")]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009C")]
	public bool _displayInEditor;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400009D")]
	public ScaleMode _scaleMode;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400009E")]
	public Color _color;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400009F")]
	public bool _alphaBlend;

	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x40000A0")]
	[SerializeField]
	private bool _useDepth;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40000A1")]
	public int _depth;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000A2")]
	public bool _fullScreen;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000A3")]
	[Attribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	public float _x;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A4")]
	[Attribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	public float _y;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000A5")]
	[Attribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	public float _width;

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000A6")]
	[Attribute(Name = "RangeAttribute", RVA = "0x0", Offset = "0x0")]
	public float _height;

	[Token(Token = "0x40000A7")]
	private static int _propAlphaPack;

	[Token(Token = "0x40000A8")]
	private static int _propVertScale;

	[Token(Token = "0x40000A9")]
	private static int _propApplyGamma;

	[Token(Token = "0x40000AA")]
	private static int _propChromaTex;

	[Token(Token = "0x40000AB")]
	private static Shader _shaderAlphaPacking;

	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40000AC")]
	private Material _material;

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x9050DD", Offset = "0x9050DD", VA = "0x9050DD")]
	public DisplayIMGUI()
	{
		int num = 0;
		Color white = Color.white;
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x90514C", Offset = "0x90514C", VA = "0x90514C")]
	private void Awake()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_000f: Expected Obj, but got I4
		//IL_0016: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		int num = 0;
		int num2 = Shader.PropertyToID((string)num);
		int num3 = Shader.PropertyToID((string)num);
		int num4 = Shader.PropertyToID((string)num);
		int num5 = Shader.PropertyToID((string)num);
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x905208", Offset = "0x905208", VA = "0x905208")]
	private void Start()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		int num = 0;
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
			Shader shader = Shader.Find((string)num2);
			int num3 = 0;
			bool flag2 = default;
			if (flag2)
			{
				Debug.LogWarning(0);
			}
		}
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x90533E", Offset = "0x90533E", VA = "0x90533E")]
	private void OnDestroy()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			Object.Destroy((Object)0);
		}
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x9053EC", Offset = "0x9053EC", VA = "0x9053EC")]
	private Shader GetRequiredShader()
	{
		bool flag = default;
		bool flag2 = default;
		do
		{
			int num = 0;
			int num2 = 0;
			if (flag)
			{
				int num3 = 0;
				if (QualitySettings.activeColorSpace == ColorSpace.Linear)
				{
					int num4 = 0;
					num4++;
				}
			}
			int num5 = 0;
		}
		while (!flag2);
		if ((object)this == null)
		{
		}
		if ((object)this == null)
		{
		}
		int num6 = 0;
		num6++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x9056BD", Offset = "0x9056BD", VA = "0x9056BD")]
	private void Update()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = 0;
		bool flag2 = default;
		if (flag2)
		{
		}
		int num3 = 0;
		bool flag3 = default;
		if (flag3)
		{
			int num4 = 0;
			bool flag4 = default;
			if (flag4)
			{
				int num5 = 0;
			}
			int num6 = 0;
			bool flag5 = default;
			if (!flag5)
			{
			}
		}
		int num7 = 0;
		bool flag6 = default;
		if (!flag6)
		{
			return;
		}
		bool flag7 = default;
		if (flag7)
		{
		}
		bool flag8 = default;
		if (flag8)
		{
			Shader shader = default;
			if ((object)shader == null)
			{
			}
			if ((object)shader == null)
			{
			}
			if ((object)shader == null)
			{
			}
			if ((object)shader != null)
			{
				int num8 = 0;
				num8++;
			}
		}
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x905A71", Offset = "0x905A71", VA = "0x905A71")]
	private void OnGUI()
	{
		bool flag = default;
		bool flag2 = default;
		int num9 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag5 = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			if (flag)
			{
				break;
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			if ((object)this == null)
			{
			}
			int num3 = 0;
			num3++;
			if ((object)this == null)
			{
			}
			if ((object)this == null || !_alphaBlend)
			{
				if ((object)this == null)
				{
					continue;
				}
				if (!_alphaBlend)
				{
					goto IL_005b;
				}
			}
			float x = _x;
			if (x == 0f)
			{
			}
			if (x == 0f)
			{
			}
			int num4 = 0;
			goto IL_005b;
			IL_00b9:
			if ((object)this == null)
			{
			}
			int num5 = 0;
			num5++;
			int num6 = 0;
			if (flag2)
			{
				if ((object)this == null)
				{
				}
				int num7 = 0;
				if (_x != 0f)
				{
					if ((object)this == null)
					{
					}
					if (_x == 0f)
					{
					}
					if ((object)this == null)
					{
					}
					if (_x == 0f)
					{
					}
					if (num7 == 0)
					{
					}
					int num8 = 0;
				}
				if ((object)this == null)
				{
				}
				if (!_alphaBlend)
				{
					if ((object)this == null)
					{
					}
					num9 = 0;
					num9++;
				}
				if (num9 != 0)
				{
				}
			}
			int num10 = 0;
			if (flag3)
			{
				int num11 = 0;
				GUI.depth = 0;
				if (!flag4 || num11 == 0)
				{
				}
				int num12 = 0;
				int num13 = 0;
				if ((object)this == null)
				{
				}
				float height = _height;
			}
			break;
			IL_005b:
			int num14 = 0;
			num14++;
			int num15 = 0;
			if (flag5)
			{
				if ((object)this == null || !_alphaBlend)
				{
					if ((object)this == null)
					{
						continue;
					}
					if (!_alphaBlend)
					{
						goto IL_00a3;
					}
				}
				float x2 = _x;
				if (x2 == 0f)
				{
				}
				if (x2 == 0f)
				{
				}
				int num16 = 0;
				goto IL_00a3;
			}
			goto IL_00b9;
			IL_00a3:
			int num17 = 0;
			num17++;
			if ((object)this == null)
			{
			}
			int num18 = 0;
			num18++;
			goto IL_00b9;
		}
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x90651A", Offset = "0x90651A", VA = "0x90651A")]
	public Rect GetRect()
	{
		int num = 0;
		int num2 = 0;
		int width = Screen.width;
		int height = Screen.height;
		int num3 = 0;
		int num4 = 0;
		int width2 = Screen.width;
		int height2 = Screen.height;
		int num5 = 0;
		int width3 = Screen.width;
		int num6 = 0;
		int num7 = 0;
		int height3 = Screen.height;
		int num8 = 0;
		/*Error: End of method reached without returning.*/;
	}
}
