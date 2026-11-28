using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x2000033")]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
public class UpdateStereoMaterial : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000161")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	public Camera _camera;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000162")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x0", Offset = "0x0")]
	public MeshRenderer _renderer;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000163")]
	public Graphic _uGuiComponent;

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000164")]
	public Material _material;

	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000165")]
	private int _cameraPositionId;

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000166")]
	private int _viewMatrixId;

	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x91A00A", Offset = "0x91A00A", VA = "0x91A00A")]
	public UpdateStereoMaterial()
	{
	}

	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x91A030", Offset = "0x91A030", VA = "0x91A030")]
	private void Awake()
	{
		//IL_0008: Expected Obj, but got I4
		//IL_000f: Expected Obj, but got I4
		//IL_001a: Expected Obj, but got I4
		int num = 0;
		int num2 = Shader.PropertyToID((string)num);
		int num3 = Shader.PropertyToID((string)num);
		bool flag = default;
		if (flag)
		{
			Debug.LogWarning(0);
		}
	}

	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x91A10D", Offset = "0x91A10D", VA = "0x91A10D")]
	private void SetupMaterial(Material m, Camera camera)
	{
		int num = 0;
		Transform transform = default;
		if ((object)transform == null)
		{
		}
		int num2 = 0;
		Vector3 vector2 = default;
		Vector4 vector = vector2;
		if (num2 == 0)
		{
		}
		int num3 = 0;
		int num4 = 0;
	}

	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x91A30E", Offset = "0x91A30E", VA = "0x91A30E")]
	private void LateUpdate()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}
}
