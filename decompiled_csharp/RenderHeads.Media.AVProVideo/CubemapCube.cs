using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000018")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "RequireComponent", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class CubemapCube : MonoBehaviour
{
	[Token(Token = "0x2000019")]
	public enum Layout
	{
		[Token(Token = "0x4000095")]
		FacebookTransform32,
		[Token(Token = "0x4000096")]
		Facebook360Capture
	}

	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000086")]
	private Mesh _mesh;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000087")]
	protected MeshRenderer _renderer;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000088")]
	[SerializeField]
	protected Material _material;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000089")]
	[SerializeField]
	private MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400008A")]
	[SerializeField]
	private float expansion_coeff;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400008B")]
	[SerializeField]
	private Layout _layout;

	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400008C")]
	private Texture _texture;

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400008D")]
	private bool _verticalFlip;

	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400008E")]
	private int _textureWidth;

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400008F")]
	private int _textureHeight;

	[Token(Token = "0x4000090")]
	private static int _propApplyGamma;

	[Token(Token = "0x4000091")]
	private static int _propUseYpCbCr;

	[Token(Token = "0x4000092")]
	private const string PropChromaTexName = "_ChromaTex";

	[Token(Token = "0x4000093")]
	private static int _propChromaTex;

	[Token(Token = "0x1700000B")]
	public MediaPlayer Player
	{
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x8F57EF", Offset = "0x8F57EF", VA = "0x8F57EF")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x8F57E3", Offset = "0x8F57E3", VA = "0x8F57E3")]
		set
		{
		}
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x8F57B5", Offset = "0x8F57B5", VA = "0x8F57B5")]
	public CubemapCube()
	{
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x8F57F7", Offset = "0x8F57F7", VA = "0x8F57F7")]
	private unsafe void Awake()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_0016: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		int num = 0;
		int value = Shader.PropertyToID((string)num);
		((int*)num)->m_value = value;
		int num2 = Shader.PropertyToID((string)0);
		int num3 = Shader.PropertyToID((string)0);
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x8F58B2", Offset = "0x8F58B2", VA = "0x8F58B2")]
	private void Start()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x8F79B7", Offset = "0x8F79B7", VA = "0x8F79B7")]
	private void OnDestroy()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	[Token(Token = "0x6000103")]
	[Address(RVA = "0x8F7B34", Offset = "0x8F7B34", VA = "0x8F7B34")]
	private void LateUpdate()
	{
		int num = 0;
		if (!Application.isPlaying)
		{
			return;
		}
		int num2 = 0;
		bool flag = default;
		int num4 = default;
		if (flag)
		{
			if (!flag)
			{
				goto IL_0037;
			}
			int num3 = 0;
			if (!flag)
			{
			}
			if (flag)
			{
				num4 = 0;
				num4++;
			}
		}
		if (!flag)
		{
		}
		Material material = default;
		if ((object)material == null)
		{
		}
		int num5 = 0;
		goto IL_0037;
		IL_0037:
		if ((object)material == null)
		{
		}
		int num6 = default;
		if (num4 != 0)
		{
			num6 = 0;
			num6++;
		}
		int num7 = 0;
		bool flag2 = default;
		if (!flag2)
		{
			int num8 = 0;
			bool flag3 = default;
			if (!flag3)
			{
				goto IL_0071;
			}
			if (num6 != 0)
			{
			}
		}
		int num9 = 0;
		bool flag4 = default;
		if (flag4)
		{
			if (num6 == 0)
			{
			}
			if (num6 != 0)
			{
			}
		}
		goto IL_0071;
		IL_0071:
		if (num6 == 0)
		{
		}
		Material material2 = default;
		if ((object)material2 == null)
		{
		}
		bool flag5 = default;
		if (flag5)
		{
			if ((object)material2 == null)
			{
			}
			if ((object)material2 == null)
			{
			}
			if ((object)material2 == null)
			{
			}
			if ((object)material2 == null)
			{
			}
			if (num4 != 0)
			{
				int num10 = 0;
				num10++;
			}
		}
		Material material3 = default;
		if ((object)material3 == null)
		{
		}
		bool flag6 = default;
		if (flag6)
		{
			if ((object)material3 == null)
			{
			}
			if (num4 != 0)
			{
				int num11 = 0;
				num11++;
			}
			Material material4 = default;
			if ((object)material4 == null)
			{
			}
			if ((object)material4 == null)
			{
			}
			if ((object)material4 == null)
			{
			}
			if ((object)material4 == null)
			{
			}
			if ((object)material4 == null)
			{
			}
			if ((object)material4 == null)
			{
			}
			if ((object)material4 == null)
			{
			}
			int num12 = 0;
			int num13 = 0;
			Material material5 = default;
			if ((object)material5 == null)
			{
			}
			int num14 = 0;
			num14++;
			if (num14 != 0)
			{
			}
		}
		Material material6 = default;
		if ((object)material6 != null)
		{
		}
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x8F5A6D", Offset = "0x8F5A6D", VA = "0x8F5A6D")]
	private void BuildMesh()
	{
		int num = 0;
		int num2 = 0;
		uint num3 = default;
		if (num3 == 0)
		{
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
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
		int num20 = 0;
		int num21 = 0;
		int num22 = 0;
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
		int num28 = 0;
		Vector3 zero = Vector3.zero;
		Vector3 right = Vector3.right;
		Vector3 one = Vector3.one;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x8F854D", Offset = "0x8F854D", VA = "0x8F854D")]
	private void UpdateMeshUV(int textureWidth, int textureHeight, bool flipY)
	{
		if (0 == 0)
		{
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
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
		int num20 = 0;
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
		/*Error: End of method reached without returning.*/;
	}
}
