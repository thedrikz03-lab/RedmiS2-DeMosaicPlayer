using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000015")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
public class ApplyToMesh : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400006D")]
	[SerializeField]
	[Attribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	private MediaPlayer _media;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400006E")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x0", Offset = "0x0")]
	[SerializeField]
	private Texture2D _defaultTexture;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400006F")]
	[SerializeField]
	[Space]
	[Attribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	private Renderer _mesh;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000070")]
	[SerializeField]
	private string _texturePropertyName;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000071")]
	[SerializeField]
	private Vector2 _offset;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000072")]
	[SerializeField]
	private Vector2 _scale;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000073")]
	private bool _isDirty;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000074")]
	private Texture _lastTextureApplied;

	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000075")]
	private int _propTexture;

	[Token(Token = "0x4000076")]
	private static int _propStereo;

	[Token(Token = "0x4000077")]
	private static int _propAlphaPack;

	[Token(Token = "0x4000078")]
	private static int _propApplyGamma;

	[Token(Token = "0x4000079")]
	private const string PropChromaTexName = "_ChromaTex";

	[Token(Token = "0x400007A")]
	private static int _propChromaTex;

	[Token(Token = "0x400007B")]
	private const string PropUseYpCbCrName = "_UseYpCbCr";

	[Token(Token = "0x400007C")]
	private static int _propUseYpCbCr;

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400007D")]
	public Effect effect;

	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400007E")]
	private RenderTexture dstRT;

	[Token(Token = "0x17000005")]
	public MediaPlayer Player
	{
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x8F1EC6", Offset = "0x8F1EC6", VA = "0x8F1EC6")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x8F1ECE", Offset = "0x8F1ECE", VA = "0x8F1ECE")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
			}
		}
	}

	[Token(Token = "0x17000006")]
	public Texture2D DefaultTexture
	{
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0x8F1F54", Offset = "0x8F1F54", VA = "0x8F1F54")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x8F1F5C", Offset = "0x8F1F5C", VA = "0x8F1F5C")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
			}
		}
	}

	[Token(Token = "0x17000007")]
	public Renderer MeshRenderer
	{
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x8F1FE2", Offset = "0x8F1FE2", VA = "0x8F1FE2")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x8F1FEA", Offset = "0x8F1FEA", VA = "0x8F1FEA")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
			}
		}
	}

	[Token(Token = "0x17000008")]
	public string TexturePropertyName
	{
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x8F2070", Offset = "0x8F2070", VA = "0x8F2070")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x8F2078", Offset = "0x8F2078", VA = "0x8F2078")]
		set
		{
			//IL_000c: Expected Obj, but got I4
			int num = 0;
			bool flag = default;
			if (flag)
			{
				int num2 = Shader.PropertyToID((string)num);
			}
		}
	}

	[Token(Token = "0x17000009")]
	public Vector2 Offset
	{
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x8F2115", Offset = "0x8F2115", VA = "0x8F2115")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x8F2129", Offset = "0x8F2129", VA = "0x8F2129")]
		set
		{
			int num = 0;
			Vector2 vector = default;
			Vector2 vector2 = default;
			if (!(vector != vector2))
			{
			}
		}
	}

	[Token(Token = "0x1700000A")]
	public Vector2 Scale
	{
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x8F21EA", Offset = "0x8F21EA", VA = "0x8F21EA")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x8F21FE", Offset = "0x8F21FE", VA = "0x8F21FE")]
		set
		{
			int num = 0;
			Vector2 vector = default;
			Vector2 vector2 = default;
			if (!(vector != vector2))
			{
			}
		}
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x8F1E0F", Offset = "0x8F1E0F", VA = "0x8F1E0F")]
	public ApplyToMesh()
	{
		int num = 0;
		Vector2 zero = Vector2.zero;
		Vector2 one = Vector2.one;
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x8F22BF", Offset = "0x8F22BF", VA = "0x8F22BF")]
	public void ForceUpdate()
	{
	}

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x8F2E42", Offset = "0x8F2E42", VA = "0x8F2E42")]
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

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x8F22E4", Offset = "0x8F22E4", VA = "0x8F22E4")]
	private void LateUpdate()
	{
		int num = 0;
		bool flag = default;
		if (flag && flag)
		{
			int num2 = 0;
			if ((object)this == null)
			{
			}
			if (_propTexture == 0)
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
			int num3 = 0;
			if (!flag)
			{
			}
			if (num2 == 0)
			{
			}
			int num4 = default;
			if (flag)
			{
				num4 = 0;
				num4++;
			}
			int num5 = 0;
			bool flag2 = default;
			if (flag2)
			{
				int num6 = 0;
				bool flag3 = default;
				if (!flag3 || num4 == 0)
				{
				}
				int num7 = 0;
				bool flag4 = default;
				if (flag4 || !flag4)
				{
					int num8 = 0;
					if (num8 + 1 == 0)
					{
					}
					int num9 = default;
					if (num4 != 0)
					{
						num9 = 0;
						num9++;
					}
					int num10 = 0;
					if (num9 == 0)
					{
					}
					if (num9 == 0)
					{
					}
					if (num9 == 0)
					{
					}
					if (num9 == 0)
					{
					}
					if (num9 == 0)
					{
					}
					if (num9 == 0)
					{
					}
					int num11 = 0;
					if (num9 == 0)
					{
					}
					if (num9 == 0)
					{
					}
					int num12 = 0;
					num12++;
					int num13 = 0;
					bool flag5 = default;
					if (flag5)
					{
						string text = default;
						if (flag5)
						{
							int num14 = 0;
							bool flag6 = default;
							if (!flag6)
							{
								if (num12 == 0)
								{
								}
								if (num12 != 0)
								{
								}
							}
							int num15 = 0;
							int num16 = 0;
							int num17 = 0;
							int num18 = 0;
							int num19 = 0;
							int num20 = 0;
							int num21 = 0;
							int num22 = 0;
							int num23 = 0;
							int num24 = 0;
							int num25 = 0;
							if (text != null)
							{
							}
						}
						if (text == null)
						{
						}
						int num26 = 0;
						num26++;
					}
					num12++;
					/*Error: End of method reached without returning.*/;
				}
			}
		}
		int num27 = 0;
		bool flag7 = default;
		if (flag7)
		{
		}
		int num28 = 0;
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x8F2F3B", Offset = "0x8F2F3B", VA = "0x8F2F3B")]
	private void ApplyMapping(Texture texture, bool requiresYFlip, int plane = 0)
	{
		//IL_0087: Invalid comparison between VT and I4
		//IL_008f: Invalid comparison between VT and I4
		//IL_0094: Invalid comparison between VT and I4
		//IL_0099: Invalid comparison between VT and I4
		bool flag = default;
		Material[] array = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag5 = default;
		Vector2 vector = default;
		bool flag6 = default;
		bool flag7 = default;
		bool flag8 = default;
		bool flag9 = default;
		while (true)
		{
			int num = 0;
			if (!flag || array == null)
			{
				break;
			}
			int length = array.Length;
			if (length <= 0)
			{
				break;
			}
			int num2 = 0;
			int num3 = 0;
			if (length <= num2)
			{
			}
			if (flag2)
			{
				if (flag2)
				{
					goto IL_0057;
				}
				if (!flag2)
				{
					if (num3 == 0)
					{
					}
					int num4 = 0;
					if (flag3)
					{
						Vector2 up = Vector2.up;
						goto IL_0057;
					}
				}
				goto IL_009f;
			}
			goto IL_00f4;
			IL_0057:
			if (flag4 && flag5)
			{
				if (num3 == 0)
				{
					num2 = num3;
				}
				num2 = num3;
				if (num3 == 0)
				{
				}
				if (num3 == 0)
				{
				}
				Vector2 up2 = Vector2.up;
				if (num3 == 0)
				{
				}
				if (vector == (Vector2)(object)0)
				{
					int num5 = 0;
				}
				if (vector == (Vector2)(object)0)
				{
				}
				if (up2 == (Vector2)(object)0)
				{
				}
				if (vector == (Vector2)(object)0)
				{
				}
				num2 = num3;
			}
			goto IL_009f;
			IL_009f:
			if (flag6)
			{
				if (num3 == 0)
				{
				}
				if (flag7)
				{
					length = num3;
					if (num3 == 0 && num3 == 0)
					{
						continue;
					}
				}
				if (num3 == 0)
				{
				}
				if (!flag8 || num3 == 0)
				{
				}
				if (num3 == 0)
				{
				}
				if (flag9)
				{
					if (num3 == 0)
					{
					}
					if (num3 == 0)
					{
					}
					if (num2 == 0)
					{
					}
					int num6 = 0;
					num2 = num6;
					num6++;
				}
			}
			goto IL_00f4;
			IL_00f4:
			num2++;
			break;
		}
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x8F396A", Offset = "0x8F396A", VA = "0x8F396A")]
	private void OnEnable()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x8F3ACC", Offset = "0x8F3ACC", VA = "0x8F3ACC")]
	private void OnDisable()
	{
		int num = 0;
	}
}
