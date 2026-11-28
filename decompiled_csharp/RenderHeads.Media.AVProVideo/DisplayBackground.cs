using Cpp2IlInjected;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Token(Token = "0x200001A")]
[Attribute(Name = "AddComponentMenu", RVA = "0x0", Offset = "0x0")]
[Attribute(Name = "HelpURLAttribute", RVA = "0x0", Offset = "0x0")]
[ExecuteInEditMode]
public class DisplayBackground : MonoBehaviour
{
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000097")]
	public IMediaProducer _source;

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000098")]
	public Texture2D _texture;

	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000099")]
	public Material _material;

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x904E79", Offset = "0x904E79", VA = "0x904E79")]
	public DisplayBackground()
	{
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x904E9F", Offset = "0x904E9F", VA = "0x904E9F")]
	private void OnRenderObject()
	{
		//IL_0036: Expected F4, but got I4
		//IL_0041: Expected F4, but got I4
		//IL_0041: Expected F4, but got I4
		//IL_0041: Expected F4, but got I4
		//IL_004a: Expected F4, but got I4
		//IL_004a: Expected F4, but got I4
		//IL_0055: Expected F4, but got I4
		//IL_0055: Expected F4, but got I4
		//IL_0055: Expected F4, but got I4
		//IL_005e: Expected F4, but got I4
		//IL_005e: Expected F4, but got I4
		//IL_0069: Expected F4, but got I4
		//IL_0069: Expected F4, but got I4
		//IL_0069: Expected F4, but got I4
		//IL_0072: Expected F4, but got I4
		//IL_0072: Expected F4, but got I4
		//IL_007d: Expected F4, but got I4
		//IL_007d: Expected F4, but got I4
		//IL_007d: Expected F4, but got I4
		int num = 0;
		int num2 = 0;
		bool flag = default;
		if (flag)
		{
			return;
		}
		int num3 = 0;
		bool flag2 = default;
		if (!flag2)
		{
			if (num3 == 0)
			{
			}
			int num4 = 0;
			GL.PushMatrix();
			GL.LoadOrtho();
			GL.Begin(num4);
			GL.TexCoord2(0f, num4);
			GL.Vertex3(num4, num4, num4);
			uint num5 = default;
			GL.TexCoord2((int)num5, num4);
			uint num6 = default;
			GL.Vertex3(num4, (int)num6, num4);
			GL.TexCoord2((int)num5, num4);
			GL.Vertex3(num4, (int)num6, (int)num6);
			GL.TexCoord2((int)num5, num4);
			GL.Vertex3(num4, num4, (int)num6);
			GL.End();
			GL.PopMatrix();
		}
	}
}
