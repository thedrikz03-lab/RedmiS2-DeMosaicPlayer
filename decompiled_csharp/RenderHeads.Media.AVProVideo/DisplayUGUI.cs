using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200001C")]
[ExecuteInEditMode]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[AttributeAttribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
public class DisplayUGUI : MaskableGraphic
{
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40000AD")]
	[SerializeField]
	public MediaPlayer _mediaPlayer;

	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000AE")]
	[SerializeField]
	public Rect m_UVRect;

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000AF")]
	[SerializeField]
	public bool _setNativeSize;

	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40000B0")]
	[SerializeField]
	public ScaleMode _scaleMode;

	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000B1")]
	[SerializeField]
	public bool _noDefaultDisplay;

	[FieldOffset(Offset = "0x81")]
	[Token(Token = "0x40000B2")]
	[SerializeField]
	public bool _displayInEditor;

	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40000B3")]
	[SerializeField]
	public Texture _defaultTexture;

	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000B4")]
	private int _lastWidth;

	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40000B5")]
	private int _lastHeight;

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000B6")]
	private bool _flipY;

	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40000B7")]
	private Texture _lastTexture;

	[Token(Token = "0x40000B8")]
	private static Shader _shaderStereoPacking;

	[Token(Token = "0x40000B9")]
	private static Shader _shaderAlphaPacking;

	[Token(Token = "0x40000BA")]
	private static int _propAlphaPack;

	[Token(Token = "0x40000BB")]
	private static int _propVertScale;

	[Token(Token = "0x40000BC")]
	private static int _propStereo;

	[Token(Token = "0x40000BD")]
	private static int _propApplyGamma;

	[Token(Token = "0x40000BE")]
	private static int _propUseYpCbCr;

	[Token(Token = "0x40000BF")]
	private const string PropChromaTexName = "_ChromaTex";

	[Token(Token = "0x40000C0")]
	private static int _propChromaTex;

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000C1")]
	private bool _userMaterial;

	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40000C2")]
	private Material _material;

	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000C3")]
	private List<UIVertex> _vertices;

	[Token(Token = "0x40000C4")]
	private static List<int> QuadIndices;

	[Token(Token = "0x1700000C")]
	public override Texture mainTexture
	{
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x907494", Offset = "0x907494", VA = "0x907494", Slot = "35")]
		get
		{
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				int num = 0;
				Texture2D whiteTexture = Texture2D.whiteTexture;
				if (flag)
				{
					if ((object)whiteTexture == null)
					{
					}
					int num2 = 0;
					if ((object)whiteTexture == null)
					{
					}
					if ((object)whiteTexture == null)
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
					if ((object)whiteTexture == null)
					{
					}
					if (num2 == 0)
					{
					}
					int num4 = 0;
					num4++;
				}
				int num5 = 0;
				if (flag2)
				{
					/*Error: End of method reached without returning.*/;
				}
			}
		}
	}

	[Token(Token = "0x1700000D")]
	public MediaPlayer CurrentMediaPlayer
	{
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x908541", Offset = "0x908541", VA = "0x908541")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x902E60", Offset = "0x902E60", VA = "0x902E60")]
		set
		{
			int num = 0;
			bool flag = default;
			if (!flag)
			{
			}
		}
	}

	[Token(Token = "0x1700000E")]
	public Rect uvRect
	{
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x908549", Offset = "0x908549", VA = "0x908549")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x908567", Offset = "0x908567", VA = "0x908567")]
		set
		{
			int num = 0;
			bool flag = default;
			if (flag)
			{
			}
		}
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x906B80", Offset = "0x906B80", VA = "0x906B80")]
	public DisplayUGUI()
	{
		int num = 0;
		int num2 = 0;
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x906C5C", Offset = "0x906C5C", VA = "0x906C5C", Slot = "4")]
	protected override void Awake()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_000f: Expected Obj, but got I4
		//IL_0016: Expected Obj, but got I4
		//IL_001d: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_005d: Expected Obj, but got I4
		//IL_003e: Expected Obj, but got I4
		//IL_0048: Expected Obj, but got I4
		//IL_0067: Expected Obj, but got I4
		//IL_0051: Expected Obj, but got I4
		//IL_0077: Expected Obj, but got I4
		int num = 0;
		int num2 = Shader.PropertyToID((string)num);
		int num3 = Shader.PropertyToID((string)num);
		int num4 = Shader.PropertyToID((string)num);
		int num5 = Shader.PropertyToID((string)num);
		int num6 = Shader.PropertyToID((string)num);
		int num7 = Shader.PropertyToID((string)num);
		int num8 = 0;
		bool flag = default;
		Shader shader = default;
		if (flag)
		{
			shader = Shader.Find((string)num8);
			if ((UnityEngine.Object)0 == shader)
			{
				Debug.LogWarning(0);
			}
		}
		int num9 = 0;
		if ((UnityEngine.Object)num9 == shader)
		{
			Shader shader2 = Shader.Find((string)num9);
			int num10 = 0;
			bool flag2 = default;
			if (flag2)
			{
				Debug.LogWarning(0);
			}
		}
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x906FCA", Offset = "0x906FCA", VA = "0x906FCA", Slot = "6")]
	protected override void Start()
	{
		int num = 0;
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x907054", Offset = "0x907054", VA = "0x907054", Slot = "8")]
	protected override void OnDestroy()
	{
		//IL_000c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (flag)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
		}
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x907130", Offset = "0x907130", VA = "0x907130")]
	private Shader GetRequiredShader()
	{
		bool flag = default;
		int num4 = default;
		bool flag2 = default;
		do
		{
			int num = 0;
			int num2 = 0;
			if (flag)
			{
				if (num == 0)
				{
				}
				int num3 = 0;
				if (QualitySettings.activeColorSpace == ColorSpace.Linear)
				{
					if (num == 0)
					{
					}
					if (num == 0)
					{
					}
					num4 = 0;
					num4++;
				}
			}
			int num5 = 0;
		}
		while (!flag2);
		if (num4 == 0)
		{
		}
		if (num4 == 0)
		{
		}
		int num6 = 0;
		num6++;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x9076B4", Offset = "0x9076B4", VA = "0x9076B4")]
	public bool HasValidTexture()
	{
		//IL_0021: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		bool flag = default;
		do
		{
			int num = 0;
		}
		while (!flag);
		uint num2 = default;
		if (num2 != 0)
		{
			if (num2 == 0)
			{
			}
			int num3 = 0;
			num3++;
		}
		int num4 = 0;
		return (UnityEngine.Object)0 != (UnityEngine.Object)num4;
	}

	[Token(Token = "0x6000117")]
	[Address(RVA = "0x907847", Offset = "0x907847", VA = "0x907847")]
	private void UpdateInternalMaterial()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0023: Expected Obj, but got I4
		//IL_002c: Expected Obj, but got I4
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = 0;
		bool flag2 = default;
		if (!flag2 || num2 == 0)
		{
		}
		Shader shader = default;
		if ((UnityEngine.Object)0 != shader)
		{
			Shader shader2 = default;
			if ((UnityEngine.Object)0 != shader2)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)0);
			}
			int num3 = 0;
			bool flag3 = default;
			if (!flag3)
			{
			}
		}
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x907A83", Offset = "0x907A83", VA = "0x907A83")]
	private void LateUpdate()
	{
		int num = 0;
		bool flag = default;
		if (flag)
		{
		}
		bool flag2 = default;
		if (flag2)
		{
			int num2 = 0;
			bool flag3 = default;
			if (flag3 && flag3)
			{
			}
		}
		int num3 = 0;
		if (Application.isPlaying)
		{
		}
		int num4 = 0;
		bool flag4 = default;
		if (!flag4)
		{
			return;
		}
		int num5 = 0;
		bool flag5 = default;
		if (!flag5)
		{
			return;
		}
		bool flag6 = flag5;
		if (!flag6)
		{
		}
		bool flag7 = default;
		if (flag7)
		{
			if (!flag6)
			{
			}
			if (!flag6)
			{
			}
			int num6 = 0;
			num6++;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			if (num7 == 0)
			{
			}
			int num10 = 0;
			num10++;
		}
		bool flag8 = default;
		if (flag8)
		{
			if (!flag8)
			{
			}
			if (flag8)
			{
			}
		}
		bool flag9 = default;
		if (flag9)
		{
		}
		bool flag10 = default;
		if (flag10)
		{
			int num11 = 0;
			num11++;
		}
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x9085F0", Offset = "0x9085F0", VA = "0x9085F0", Slot = "45")]
	[AttributeAttribute(Name = "ContextMenu", RVA = "0x0", Offset = "0x0")]
	public override void SetNativeSize()
	{
		int num = 0;
		bool flag = default;
		if (!flag)
		{
			return;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = Mathf.RoundToInt(0f);
		int num5 = 0;
		int num6 = Mathf.RoundToInt(0f);
		bool flag2 = default;
		if (flag2)
		{
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 == 0)
			{
			}
			if (num3 != 0)
			{
			}
		}
		int num7 = 0;
		RectTransform rectTransform = default;
		if ((object)rectTransform == null)
		{
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		int num8 = 0;
		int num9 = 0;
		RectTransform rectTransform3 = default;
		if ((object)rectTransform3 != null)
		{
		}
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x908976", Offset = "0x908976", VA = "0x908976", Slot = "44")]
	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x9097C5", Offset = "0x9097C5", VA = "0x9097C5", Slot = "42")]
	[Obsolete]
	protected override void OnFillVBO(List<UIVertex> vbo)
	{
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x908A43", Offset = "0x908A43", VA = "0x908A43")]
	private void _OnFillVBO(List<UIVertex> vbo)
	{
		int num = 0;
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
			if (!flag)
			{
			}
			int num3 = 0;
			num3++;
		}
		int num4 = 0;
		Color color2 = default;
		Color32 color = color2;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x9097ED", Offset = "0x9097ED", VA = "0x9097ED")]
	private Vector4 GetDrawingDimensions(ScaleMode scaleMode, ref Rect uvRect)
	{
		bool flag = default;
		bool flag2 = default;
		RectTransform rectTransform = default;
		while (true)
		{
			int num = 0;
			int num2 = 0;
			Vector4 zero = Vector4.zero;
			int num3 = 0;
			if (!flag)
			{
				continue;
			}
			int num4 = 0;
			Vector4 zero2 = Vector4.zero;
			int num5 = 0;
			if (flag2)
			{
				if (num2 == 0)
				{
				}
				if (num2 == 0)
				{
				}
				if (num2 == 0)
				{
				}
				if (num2 != 0)
				{
				}
			}
			int num6 = 0;
			int num7 = Mathf.RoundToInt(0f);
			int num8 = Mathf.RoundToInt(0f);
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			if ((object)rectTransform == null)
			{
			}
			int num12 = 0;
			int num13 = 0;
			if ((nint)rectTransform > 0)
			{
				break;
			}
		}
		RectTransform rectTransform2 = default;
		if ((object)rectTransform2 == null)
		{
		}
		int num14 = 0;
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000122")]
	[Address(RVA = "0x90A10E", Offset = "0x90A10E", VA = "0x90A10E")]
	static DisplayUGUI()
	{
		//IL_0007: Expected Obj, but got I4
		RuntimeFieldHandle fldHandle = default;
		RuntimeHelpers.InitializeArray((Array)0, fldHandle);
	}
}
